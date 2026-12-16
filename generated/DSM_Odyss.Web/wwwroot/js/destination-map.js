(function () {
    let countryDataPromise;

    // Colores de la guía de estilo de Odyss
    const COLORS = {
        border: "#1a2526",    // texto principal
        empty: "#ffffff",     // país sin viajes
        hover: "#fff4ea",     // fondo base
        planned: "#61c4db",   // énfasis 2: solo planificado
        visited1: "#fdb99d",  // coral claro (primario suavizado): 1 viaje realizado
        visited2: "#fa855a",  // primario: 2 viajes (o país elegido en el formulario)
        visited3: "#ca3537",  // énfasis 1: 3 o más viajes
        cityDone: "#fa855a"
    };

    function textPopup(text) {
        const span = document.createElement("span");
        span.textContent = text;
        return span;
    }

    // Popup con el lugar y la lista de viajes (enlace al detalle de cada viaje)
    function buildPopup(title, subtitle, trips) {
        const box = document.createElement("div");
        box.className = "map-popup";
        const h = document.createElement("strong");
        h.textContent = title;
        box.appendChild(h);
        if (subtitle) {
            const sub = document.createElement("span");
            sub.className = "map-popup-sub";
            sub.textContent = ` · ${subtitle}`;
            box.appendChild(sub);
        }
        if (trips && trips.length) {
            const ul = document.createElement("ul");
            trips.forEach(function (trip) {
                const li = document.createElement("li");
                const a = document.createElement("a");
                a.href = trip.url;
                a.textContent = trip.title;
                li.appendChild(a);
                const meta = document.createElement("small");
                meta.textContent = `${trip.dates}${trip.done ? "" : " · planificado"}`;
                li.appendChild(meta);
                ul.appendChild(li);
            });
            box.appendChild(ul);
        }
        return box;
    }

    function normalizeCountryName(value) {
        return String(value || "")
            .normalize("NFD")
            .replace(/[\u0300-\u036f]/g, "")
            .toLowerCase()
            .replace(/[^a-z0-9]+/g, " ")
            .trim();
    }

    function addCountryAlias(index, alias, feature) {
        const normalized = normalizeCountryName(alias);
        if (normalized) index.set(normalized, feature);
    }

    function createCountryIndex(features) {
        const index = new Map();
        const spanishNames = typeof Intl.DisplayNames === "function"
            ? new Intl.DisplayNames(["es"], { type: "region" })
            : null;
        const englishNames = typeof Intl.DisplayNames === "function"
            ? new Intl.DisplayNames(["en"], { type: "region" })
            : null;

        features.forEach(function (feature) {
            const properties = feature.properties || {};
            [
                properties.NAME_ES,
                properties.ADMIN,
                properties.NAME,
                properties.NAME_LONG,
                properties.FORMAL_EN
            ].forEach(name => addCountryAlias(index, name, feature));

            [properties.ISO_A2, properties.ISO_A2_EH].forEach(function (code) {
                if (!/^[A-Z]{2}$/.test(code || "")) return;
                addCountryAlias(index, code, feature);
                if (spanishNames) addCountryAlias(index, spanishNames.of(code), feature);
                if (englishNames) addCountryAlias(index, englishNames.of(code), feature);
            });

            [properties.ISO_N3, properties.ISO_N3_EH].forEach(function (code) {
                if (!/^\d{3}$/.test(code || "")) return;
                if (spanishNames) addCountryAlias(index, spanishNames.of(code), feature);
                if (englishNames) addCountryAlias(index, englishNames.of(code), feature);
            });
        });

        const aliasesByIso = {
            USA: ["USA", "EEUU", "EE. UU.", "Estados Unidos", "Estados Unidos de América"],
            GBR: ["UK", "Gran Bretaña", "Reino Unido"],
            RUS: ["Rusia"],
            NLD: ["Holanda"],
            CIV: ["Costa de Marfil"]
        };
        Object.keys(aliasesByIso).forEach(function (iso) {
            const feature = features.find(item => item.properties?.ISO_A3 === iso);
            if (feature) aliasesByIso[iso].forEach(alias => addCountryAlias(index, alias, feature));
        });

        return index;
    }

    function loadCountryData(url) {
        if (!countryDataPromise) {
            countryDataPromise = fetch(url)
                .then(function (response) {
                    if (!response.ok) throw new Error(`Country map request failed: ${response.status}`);
                    return response.json();
                })
                .then(function (data) {
                    if (!Array.isArray(data.features)) throw new Error("Country map data is invalid.");
                    return data;
                });
        }
        return countryDataPromise;
    }

    function createMap(widget) {
        const canvas = widget.querySelector(".destination-map-canvas");
        const status = widget.querySelector(".destination-map-status");
        if (!canvas || !status || !window.L) {
            if (status) status.textContent = "No se pudo cargar el mapa. Comprueba tu conexión e inténtalo de nuevo.";
            return null;
        }

        const map = L.map(canvas, { scrollWheelZoom: false });

        const emptyMessage = widget.dataset.destinationMap === "profile"
            ? "Aún no tienes países de viaje para mostrar."
            : "Selecciona un país para marcarlo en el mapa.";
        return {
            map: map,
            status: status,
            url: widget.dataset.countryMapUrl,
            layer: null,
            version: 0,
            emptyMessage: emptyMessage
        };
    }

    function countryName(feature) {
        const properties = feature.properties || {};
        return properties.NAME_ES || properties.ADMIN || properties.NAME || "País";
    }

    async function renderCountries(state, locations) {
        if (!state) return;

        const version = ++state.version;
        if (state.layer) {
            state.layer.remove();
            state.layer = null;
        }

        let countryData;
        try {
            countryData = await loadCountryData(state.url);
        } catch (error) {
            console.error("No se pudo cargar el mapa de países.", error);
            state.status.textContent = "No se pudo cargar el mapa de países. Comprueba tu conexión e inténtalo de nuevo.";
            return;
        }
        if (version !== state.version) return;

        const countryIndex = createCountryIndex(countryData.features);
        const selectedNames = new Set(
            locations.map(location => location.country.trim()).filter(Boolean)
        );
        const selectedFeatures = new Set();
        const notRecognized = [];
        selectedNames.forEach(function (name) {
            const feature = countryIndex.get(normalizeCountryName(name));
            if (feature) selectedFeatures.add(feature);
            else notRecognized.push(name);
        });

        // ---- Coloreado progresivo (perfil): cuántos viajes ha hecho el usuario a cada país ----
        // Cada "location" puede traer el viaje (trip) al que pertenece. Agrupamos por país del mapa.
        const tripsByFeature = new Map();
        locations.forEach(function (location) {
            if (!location.trip) return;
            const feature = countryIndex.get(normalizeCountryName(location.country));
            if (!feature) return;
            const list = tripsByFeature.get(feature) || [];
            if (!list.some(t => t.id === location.trip.id)) list.push(location.trip);
            tripsByFeature.set(feature, list);
        });

        function colorFor(feature, selected) {
            if (!selected) return COLORS.empty;
            const trips = tripsByFeature.get(feature);
            if (!trips) return COLORS.visited2;                      // formulario de viaje: país elegido
            const done = trips.filter(t => t.done).length;
            if (done === 0) return COLORS.planned;                  // solo viajes planificados
            if (done === 1) return COLORS.visited1;                 // 1 viaje realizado
            if (done === 2) return COLORS.visited2;                 // 2 viajes
            return COLORS.visited3;                                 // 3 o más
        }

        if (state.markers) { state.markers.remove(); state.markers = null; }

        state.layer = L.geoJSON(countryData, {
            style: function (feature) {
                const selected = selectedFeatures.has(feature);
                return {
                    color: COLORS.border,
                    weight: 0.6,
                    fillColor: colorFor(feature, selected),
                    fillOpacity: 1
                };
            },
            onEachFeature: function (feature, layer) {
                const selected = selectedFeatures.has(feature);
                const label = countryName(feature);
                layer.bindTooltip(label);
                // En el perfil, el popup del país enseña los viajes relacionados (CU-18).
                const trips = tripsByFeature.get(feature);
                layer.bindPopup(trips && trips.length
                    ? buildPopup(label, null, trips)
                    : textPopup(selected ? `${label}: destino de tu viaje` : label));

                layer.on({
                    mouseover: function (event) {
                        event.target.setStyle({
                            color: COLORS.border,
                            weight: 1.6,
                            fillColor: selected ? colorFor(feature, true) : COLORS.hover
                        });
                    },
                    mouseout: function (event) {
                        state.layer.resetStyle(event.target);
                    }
                });
            }
        }).addTo(state.map);

        // ---- Ciudades / ubicaciones exactas: un círculo por cada lugar con coordenadas ----
        const cities = new Map();
        locations.forEach(function (location) {
            if (typeof location.lat !== "number" || typeof location.lon !== "number") return;
            const key = `${location.lat.toFixed(3)},${location.lon.toFixed(3)}`;
            const city = cities.get(key) || { lat: location.lat, lon: location.lon, name: location.city || location.country, country: location.country, trips: [] };
            if (location.trip && !city.trips.some(t => t.id === location.trip.id)) city.trips.push(location.trip);
            cities.set(key, city);
        });
        if (cities.size) {
            state.markers = L.layerGroup().addTo(state.map);
            cities.forEach(function (city) {
                const done = city.trips.some(t => t.done);
                L.circleMarker([city.lat, city.lon], {
                    radius: 6,
                    color: COLORS.border,
                    weight: 1.5,
                    fillColor: done ? COLORS.cityDone : COLORS.planned,
                    fillOpacity: 1
                })
                    .bindTooltip(city.name)
                    .bindPopup(buildPopup(city.name, city.country, city.trips))
                    .addTo(state.markers);
            });
        }

        const bounds = state.layer.getBounds();
        // En el perfil, encuadra los países visitados (si hay); si no, el mundo entero.
        const visited = L.featureGroup();
        if (tripsByFeature.size) {
            state.layer.eachLayer(function (layer) {
                if (tripsByFeature.has(layer.feature)) visited.addLayer(L.rectangle(layer.getBounds()));
            });
        }
        if (visited.getLayers().length && visited.getBounds().isValid()) {
            state.map.fitBounds(visited.getBounds(), { padding: [24, 24], maxZoom: 4 });
        } else if (bounds.isValid()) {
            state.map.fitBounds(bounds, { padding: [8, 8], maxZoom: 2 });
        }

        if (!selectedNames.size) {
            state.status.textContent = state.emptyMessage;
            return;
        }

        const parts = [`${selectedFeatures.size} ${selectedFeatures.size === 1 ? "país marcado" : "países marcados"}`];
        if (notRecognized.length) parts.push(`No se reconocieron: ${notRecognized.join(", ")}`);
        state.status.textContent = parts.join(". ") + ".";
    }

    function initProfileMap(widget) {
        const state = createMap(widget);
        if (!state) return;

        // Si la vista trae los puntos del mapa (país, ciudad, coordenadas y viaje), se usan;
        // si no, solo se colorean los países de la lista oculta.
        const json = document.getElementById("mapa-puntos");
        let locations;
        if (json) {
            const base = widget.dataset.tripUrl || "/Viaje/Details/";
            locations = JSON.parse(json.textContent || "[]").map(p => ({
                country: p.pais,
                city: p.ciudad,
                lat: p.lat,
                lon: p.lon,
                trip: { id: p.viajeId, title: p.viaje, dates: p.fechas, done: p.realizado, url: base + p.viajeId }
            }));
        } else {
            locations = Array.from(document.querySelectorAll("[data-map-countries] [data-country]"))
                .map(item => ({ country: item.dataset.country }));
        }
        renderCountries(state, locations);
    }

    function getCardLocation(card) {
        const selector = card.querySelector(".select-destino-catalogo");
        if (selector && selector.value) {
            // El catálogo guarda el país de cada opción en data-pais.
            const opcion = selector.options[selector.selectedIndex];
            if (opcion?.dataset.pais) return { country: opcion.dataset.pais };
            const label = opcion.textContent.trim();
            if (label.startsWith("(") && label.endsWith(")"))
                return { country: label.slice(1, -1).trim() };

            const separator = label.lastIndexOf(" (");
            if (separator >= 0 && label.endsWith(")")) {
                return { country: label.slice(separator + 2, -1).trim() };
            }
            return { country: label };
        }

        return { country: card.querySelector(".input-destino-pais")?.value.trim() || "" };
    }

    function initTripForm(widget) {
        if (!widget) return;
        const state = createMap(widget);
        const container = widget.closest(".card, #collapseDestinos")?.querySelector("#destinos-container")
            || document.getElementById("destinos-container");
        if (!state || !container) return;

        let updateTimeout;
        const refresh = function () {
            clearTimeout(updateTimeout);
            updateTimeout = setTimeout(function () {
                const locations = Array.from(container.querySelectorAll(".destino-card")).map(getCardLocation);
                renderCountries(state, locations);
            }, 650);
        };

        container.addEventListener("change", refresh);
        container.addEventListener("input", refresh);
        new MutationObserver(refresh).observe(container, { childList: true });

        document.addEventListener("shown.bs.collapse", function (event) {
            if (event.target.contains(widget)) state.map.invalidateSize();
        });

        refresh();
    }

    document.addEventListener("DOMContentLoaded", function () {
        document.querySelectorAll('[data-destination-map="profile"]').forEach(initProfileMap);
    });

    window.DSMDestinationMap = { initTripForm: initTripForm };
})();