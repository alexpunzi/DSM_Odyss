/*
 * DSMViajeForm
 * Lógica compartida de los formularios de crear y editar viaje.
 *
 *  - Presupuesto: sin "0" de fondo al borrarlo.
 *  - Actividades: el desplegable de día muestra la fecha (dd/mm/aaaa) en lugar de "1º día".
 *  - Destinos: catálogo filtrable por país y por ciudad, texto en gris si no se elige del catálogo,
 *    y varias estancias por destino (se puede volver a un sitio más tarde).
 *  - Al enviar, cada estancia se convierte en una fila Destinos[k] ordenada por fecha de llegada,
 *    que es lo que espera el controlador.
 *  - Fotos (solo al crear): vista previa de las fotos elegidas.
 */
(function () {
    "use strict";

    const MS_DIA = 24 * 60 * 60 * 1000;
    const MAX_FOTOS = 20;
    const MAX_BYTES = 25 * 1024 * 1024;

    const pad = (n) => String(n).padStart(2, "0");
    const parse = (s) => {
        if (!s) return null;
        const [y, m, d] = s.split("-").map(Number);
        return y ? new Date(y, m - 1, d) : null;
    };
    const fmtFecha = (d) => `${pad(d.getDate())}/${pad(d.getMonth() + 1)}/${d.getFullYear()}`;
    const normalizar = (s) => (s || "").normalize("NFD").replace(/[\u0300-\u036f]/g, "").toLowerCase().trim();

    function init() {
        const form = document.getElementById("form-viaje");
        if (!form) return;

        const fInicio = document.getElementById("input-fecha-inicio");
        const fFin = document.getElementById("input-fecha-fin");
        const labelFechas = document.getElementById("label-fechas");

        const destinosContainer = document.getElementById("destinos-container");
        const btnAddDestino = document.getElementById("btn-add-destino");
        const labelDestinosResumen = document.getElementById("label-destinos-resumen");
        const plantillaDestino = document.getElementById("destino-card-template");
        const destinosEnvio = document.getElementById("destinos-envio");

        const paradasContainer = document.getElementById("paradas-container");
        const btnAddParada = document.getElementById("btn-add-parada");
        const plantillaParada = document.getElementById("parada-template");
        let paradaSeq = paradasContainer ? paradasContainer.querySelectorAll(".parada-card").length : 0;

        window.DSMDestinationMap?.initTripForm(document.querySelector('[data-destination-map="trip-form"]'));

        // ---------- Presupuesto ----------
        const inputPresupuesto = document.getElementById("input-presupuesto");
        const labelPresupuesto = document.getElementById("label-presupuesto");

        function actualizarPresupuesto() {
            if (!inputPresupuesto || !labelPresupuesto) return;
            const val = parseFloat(inputPresupuesto.value.replace(",", "."));
            labelPresupuesto.textContent = !isNaN(val) && val > 0
                ? `Presupuesto: ${val.toFixed(2)} €`
                : "Presupuesto total";
        }
        // Un presupuesto 0 se muestra vacío para no tener que borrarlo; al enviar vuelve a ser 0.
        if (inputPresupuesto && Number(inputPresupuesto.value.replace(",", ".")) === 0) inputPresupuesto.value = "";
        inputPresupuesto?.addEventListener("input", actualizarPresupuesto);
        actualizarPresupuesto();

        // ---------- Días de las actividades (con su fecha) ----------
        function actualizarSelectoresDias() {
            const d1 = parse(fInicio?.value);
            const d2 = parse(fFin?.value);
            let totalDias = 5;
            if (d1 && d2) {
                const diff = Math.round((d2 - d1) / MS_DIA) + 1;
                if (diff >= 1) totalDias = diff;
            }

            document.querySelectorAll(".select-actividad-dia").forEach(select => {
                const valorPrevio = select.dataset.selected || select.value || "1";
                delete select.dataset.selected;
                select.innerHTML = "";
                for (let d = 1; d <= totalDias; d++) {
                    const opt = document.createElement("option");
                    opt.value = d;
                    opt.textContent = d1
                        ? fmtFecha(new Date(d1.getFullYear(), d1.getMonth(), d1.getDate() + d - 1))
                        : `Día ${d}`;
                    if (String(d) === String(valorPrevio)) opt.selected = true;
                    select.appendChild(opt);
                }
            });
        }

        function renderCalendario() {
            const d1 = parse(fInicio?.value);
            const d2 = parse(fFin?.value);
            const fmt = (d) => d.toLocaleDateString("es-ES", { day: "numeric", month: "short" });
            if (labelFechas) {
                labelFechas.textContent = d1 && d2 && d2 > d1
                    ? `${fmt(d1)} → ${fmt(d2)}`
                    : d1 ? fmt(d1) : "Elige las fechas";
            }
            actualizarSelectoresDias();
        }

        // ---------- Destinos ----------
        const tarjetas = () => destinosContainer ? Array.from(destinosContainer.querySelectorAll(".destino-card")) : [];

        function nombreDestino(card, idx) {
            const sel = card.querySelector(".select-destino-catalogo");
            if (sel && sel.value) return sel.selectedOptions[0].textContent.trim();
            const ciudad = card.querySelector(".input-destino-ciudad")?.value.trim();
            return ciudad || `Destino #${idx + 1}`;
        }

        function ultimaSalida() {
            return Array.from(destinosContainer?.querySelectorAll(".input-destino-salida") || [])
                .map(i => i.value).filter(Boolean).sort().pop() || "";
        }

        function sincronizarDestinos() {
            const lista = tarjetas();
            const nombres = [];

            lista.forEach((card, idx) => {
                card.querySelector(".destino-orden-badge").textContent = `Destino #${idx + 1}`;
                card.querySelector(".btn-del-destino")?.classList.toggle("d-none", lista.length === 1);

                const estancias = card.querySelectorAll(".estancia");
                estancias.forEach(e => e.querySelector(".btn-del-estancia")?.classList.toggle("invisible", estancias.length === 1));

                // Si no se elige del catálogo, el desplegable queda en gris y se muestran ciudad y país.
                const sel = card.querySelector(".select-destino-catalogo");
                if (sel) {
                    sel.classList.toggle("sin-eleccion", !sel.value);
                    card.querySelector(".campos-nuevo-destino")?.classList.toggle("d-none", !!sel.value);
                }
                nombres.push(nombreDestino(card, idx));
            });

            if (labelDestinosResumen) {
                const validos = nombres.filter(n => !n.startsWith("Destino #"));
                labelDestinosResumen.textContent = validos.length > 0
                    ? validos.join(" → ")
                    : `Elige los destinos (${lista.length})`;
            }

            document.querySelectorAll(".select-actividad-destino").forEach(select => {
                const prev = select.value !== "" ? select.value : (select.dataset.selected ?? "");
                select.innerHTML = `<option value="">General</option>`;
                nombres.forEach((nombre, idx) => {
                    const opt = document.createElement("option");
                    opt.value = idx;
                    opt.textContent = nombre;
                    if (String(idx) === String(prev)) opt.selected = true;
                    select.appendChild(opt);
                });
            });
        }

        // Filtra las opciones del catálogo de una tarjeta por país y/o por texto de la ciudad.
        function filtrarCatalogo(card) {
            const sel = card.querySelector(".select-destino-catalogo");
            if (!sel) return;
            const pais = card.querySelector(".filtro-pais")?.value || "";
            const texto = normalizar(card.querySelector(".filtro-ciudad")?.value);

            sel.querySelectorAll("optgroup").forEach(grupo => {
                let visibles = 0;
                grupo.querySelectorAll("option").forEach(opt => {
                    const coincide = (!pais || opt.dataset.pais === pais)
                        && (!texto || normalizar(opt.dataset.ciudad).includes(texto));
                    const mostrar = coincide || opt.selected;
                    opt.hidden = !mostrar;
                    opt.disabled = !mostrar;
                    if (mostrar) visibles++;
                });
                grupo.hidden = visibles === 0;
            });
        }

        destinosContainer?.addEventListener("input", function (e) {
            if (e.target.matches(".filtro-ciudad")) { filtrarCatalogo(e.target.closest(".destino-card")); return; }
            sincronizarDestinos();
        });
        destinosContainer?.addEventListener("change", function (e) {
            if (e.target.matches(".filtro-pais, .filtro-ciudad")) { filtrarCatalogo(e.target.closest(".destino-card")); return; }
            sincronizarDestinos();
        });

        destinosContainer?.addEventListener("click", function (e) {
            const addEstancia = e.target.closest(".btn-add-estancia");
            if (addEstancia) {
                const contenedor = addEstancia.closest(".destino-card").querySelector(".estancias");
                const nueva = contenedor.querySelector(".estancia").cloneNode(true);
                const desde = ultimaSalida() || fInicio?.value || "";
                nueva.querySelector(".input-destino-llegada").value = desde;
                nueva.querySelector(".input-destino-salida").value = fFin?.value || desde;
                contenedor.appendChild(nueva);
                sincronizarDestinos();
                nueva.querySelector(".input-destino-llegada").focus();
                return;
            }

            const delEstancia = e.target.closest(".btn-del-estancia");
            if (delEstancia) {
                const contenedor = delEstancia.closest(".estancias");
                if (contenedor.querySelectorAll(".estancia").length > 1) {
                    delEstancia.closest(".estancia").remove();
                    sincronizarDestinos();
                }
                return;
            }

            const delDestino = e.target.closest(".btn-del-destino");
            if (delDestino && tarjetas().length > 1) {
                delDestino.closest(".destino-card").remove();
                sincronizarDestinos();
            }
        });

        btnAddDestino?.addEventListener("click", function () {
            if (!plantillaDestino) return;
            const card = plantillaDestino.content.firstElementChild.cloneNode(true);
            const desde = ultimaSalida() || fInicio?.value || "";
            card.querySelector(".input-destino-llegada").value = desde;
            card.querySelector(".input-destino-salida").value = fFin?.value || desde;
            destinosContainer.appendChild(card);
            sincronizarDestinos();
            (card.querySelector(".select-destino-catalogo") || card.querySelector(".input-destino-ciudad"))?.focus();
        });

        // Al enviar: una fila Destinos[k] por estancia, en orden cronológico.
        function prepararEnvioDestinos() {
            if (!destinosEnvio) return;
            destinosEnvio.innerHTML = "";
            // Si ya se intentó enviar antes (p. ej. falló la validación), se deshace la conversión de actividades.
            paradasContainer?.querySelectorAll(".destino-index-envio").forEach(oculto => {
                const sel = oculto.closest(".parada-card")?.querySelector(".select-actividad-destino");
                if (sel) sel.name = oculto.name;   // el oculto tiene el nombre al día (se renumera)
                oculto.remove();
            });
            const filas = [];

            tarjetas().forEach((card, ci) => {
                const destinoId = card.querySelector(".select-destino-catalogo")?.value || "";
                const ciudad = destinoId ? "" : (card.querySelector(".input-destino-ciudad")?.value.trim() || "");
                const pais = destinoId ? "" : (card.querySelector(".input-destino-pais")?.value.trim() || "");
                if (!destinoId && !ciudad && !pais) return; // tarjeta vacía

                card.querySelectorAll(".estancia").forEach((estancia, ei) => filas.push({
                    destinoId, ciudad, pais, ci, ei,
                    llegada: estancia.querySelector(".input-destino-llegada").value,
                    salida: estancia.querySelector(".input-destino-salida").value
                }));
            });

            filas.sort((a, b) => (a.llegada || "9999").localeCompare(b.llegada || "9999") || a.ci - b.ci || a.ei - b.ei);

            const campo = (nombre, valor) => {
                const input = document.createElement("input");
                input.type = "hidden";
                input.name = nombre;
                input.value = valor;
                destinosEnvio.appendChild(input);
            };
            // Cada actividad elige un destino de la lista (índice de tarjeta), pero el servidor recibe
            // las estancias ordenadas: se traduce al índice k de la estancia de ese destino que cubre
            // el día de la actividad (o la primera estancia de ese destino).
            const inicio = parse(fInicio?.value);
            paradasContainer?.querySelectorAll(".parada-card").forEach(card => {
                const sel = card.querySelector(".select-actividad-destino");
                if (!sel || !sel.name) return;
                let k = "";
                if (sel.value !== "") {
                    const ci = Number(sel.value);
                    const dia = Number(card.querySelector(".select-actividad-dia")?.value || 1);
                    let fecha = "";
                    if (inicio) {
                        const d = new Date(inicio.getFullYear(), inicio.getMonth(), inicio.getDate() + dia - 1);
                        fecha = `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}`;
                    }
                    let elegido = filas.findIndex(f => f.ci === ci && fecha && f.llegada <= fecha && fecha <= f.salida);
                    if (elegido < 0) elegido = filas.findIndex(f => f.ci === ci);
                    k = elegido >= 0 ? String(elegido) : "";
                }
                const oculto = document.createElement("input");
                oculto.type = "hidden";
                oculto.className = "destino-index-envio";
                oculto.name = sel.name;
                oculto.value = k;
                sel.removeAttribute("name");
                card.appendChild(oculto);
            });

            filas.forEach((f, k) => {
                campo(`Destinos[${k}].Orden`, k + 1);
                if (f.destinoId) campo(`Destinos[${k}].DestinoId`, f.destinoId);
                campo(`Destinos[${k}].Ciudad`, f.ciudad);
                campo(`Destinos[${k}].Pais`, f.pais);
                campo(`Destinos[${k}].FechaLlegada`, f.llegada);
                campo(`Destinos[${k}].FechaSalida`, f.salida);
            });
        }

        // ---------- Actividades ----------
        function renumerarParadas() {
            paradasContainer.querySelectorAll(".parada-card").forEach((card, idx) => {
                card.querySelectorAll("[name^='Paradas[']").forEach(campo => {
                    campo.name = campo.name.replace(/^Paradas\[\d+\]/, `Paradas[${idx}]`);
                });
            });
        }

        paradasContainer?.addEventListener("click", function (e) {
            const toggleBtn = e.target.closest(".btn-toggle-extra");
            if (toggleBtn) document.getElementById(toggleBtn.dataset.target)?.classList.toggle("d-none");

            const delBtn = e.target.closest(".btn-del-parada");
            if (delBtn) {
                delBtn.closest(".parada-card").remove();
                renumerarParadas();
            }
        });

        btnAddParada?.addEventListener("click", function () {
            if (!plantillaParada) return;
            const idx = paradasContainer.querySelectorAll(".parada-card").length;
            const seq = `n${paradaSeq++}`;
            const envoltorio = document.createElement("div");
            envoltorio.innerHTML = plantillaParada.innerHTML.replaceAll("__i__", idx).replaceAll("__seq__", seq);
            const card = envoltorio.firstElementChild;
            paradasContainer.appendChild(card);
            actualizarSelectoresDias();
            sincronizarDestinos();
            card.querySelector("input[name$='.Nombre']")?.focus();
        });

        // ---------- Fotos del viaje (solo al crear) ----------
        const inputFotos = document.getElementById("input-fotos");
        const previewFotos = document.getElementById("fotos-preview");
        const avisoFotos = document.getElementById("fotos-aviso");
        const btnQuitarFotos = document.getElementById("btn-quitar-fotos");

        function mostrarFotos() {
            if (!inputFotos || !previewFotos) return;
            previewFotos.querySelectorAll("img").forEach(img => URL.revokeObjectURL(img.src));
            previewFotos.innerHTML = "";
            const archivos = Array.from(inputFotos.files || []);
            archivos.slice(0, MAX_FOTOS).forEach(archivo => {
                const celda = document.createElement("div");
                celda.className = "foto-preview";
                if (archivo.type.startsWith("image/")) {
                    const img = document.createElement("img");
                    img.src = URL.createObjectURL(archivo);
                    img.alt = archivo.name;
                    celda.appendChild(img);
                } else {
                    celda.innerHTML = `<i class="bi bi-camera-video fs-3"></i>`;
                    celda.title = archivo.name;
                }
                previewFotos.appendChild(celda);
            });

            const grandes = archivos.filter(a => a.size > MAX_BYTES).length;
            const avisos = [];
            if (archivos.length) avisos.push(`${archivos.length} ${archivos.length === 1 ? "archivo elegido" : "archivos elegidos"}.`);
            if (archivos.length > MAX_FOTOS) avisos.push(`Solo se subirán los ${MAX_FOTOS} primeros.`);
            if (grandes) avisos.push(`${grandes} ${grandes === 1 ? "supera" : "superan"} los 25 MB y no se subirá${grandes === 1 ? "" : "n"}.`);
            if (avisoFotos) avisoFotos.textContent = avisos.join(" ");
            btnQuitarFotos?.classList.toggle("d-none", archivos.length === 0);
        }
        inputFotos?.addEventListener("change", mostrarFotos);
        btnQuitarFotos?.addEventListener("click", function () {
            inputFotos.value = "";
            mostrarFotos();
        });

        // ---------- Envío ----------
        // Fase de captura: se ejecuta antes que la validación de jQuery.
        document.addEventListener("submit", function (e) {
            if (e.target !== form) return;
            prepararEnvioDestinos();
            if (inputPresupuesto && inputPresupuesto.value.trim() === "") inputPresupuesto.value = "0";
        }, true);

        // ---------- Estado inicial ----------
        tarjetas().forEach(filtrarCatalogo);
        sincronizarDestinos();
        window.DSMTripCalendar?.init({
            root: document.getElementById("trip-calendar"),
            inicio: fInicio,
            fin: fFin,
            destinosContainer: destinosContainer,
            onChange: renderCalendario
        });
        renderCalendario();
    }

    document.addEventListener("DOMContentLoaded", init);
    window.DSMViajeForm = { init };
})();
