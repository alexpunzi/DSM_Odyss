/*
 * DSMTripCalendar
 * Calendario interactivo para seleccionar el rango de fechas de un viaje.
 *
 *  - Selección directa de rango: 1er clic = inicio, 2º clic = fin (con previsualización al pasar el ratón).
 *  - Navegación entre meses y botón "Hoy".
 *  - Sincronización bidireccional:
 *        FechaInicio  <->  Llegada del destino #1
 *        FechaFin     <->  Salida del último destino
 *    y el resto de destinos se ajustan para no salirse del rango del viaje.
 *  - Muestra las estancias de cada destino como franjas de color bajo los días.
 */
(function () {
    "use strict";

    const MESES = ["Enero", "Febrero", "Marzo", "Abril", "Mayo", "Junio", "Julio", "Agosto", "Septiembre", "Octubre", "Noviembre", "Diciembre"];
    const DIAS = ["L", "M", "X", "J", "V", "S", "D"];
    const COLORES_DESTINO = ["#fa855a", "#61c4db", "#ffde97", "#ca3537", "#a5dcea", "#fdb99d"]; // paleta de la guía de estilo (y tonos claros)
    const MS_DIA = 24 * 60 * 60 * 1000;

    // ---------- utilidades de fecha (siempre en hora local, sin desfases UTC) ----------
    const parse = (s) => {
        if (!s) return null;
        const [y, m, d] = s.split("-").map(Number);
        if (!y || y < 1900) return null;
        return new Date(y, m - 1, d);
    };
    const iso = (d) => d
        ? `${d.getFullYear()}-${String(d.getMonth() + 1).padStart(2, "0")}-${String(d.getDate()).padStart(2, "0")}`
        : "";
    const sameDay = (a, b) => a && b && a.getTime() === b.getTime();
    const hoy = () => { const t = new Date(); return new Date(t.getFullYear(), t.getMonth(), t.getDate()); };
    const diffDias = (a, b) => Math.round((b - a) / MS_DIA);
    const fmtLargo = (d) => d.toLocaleDateString("es-ES", { day: "numeric", month: "short", year: "numeric" });

    function init(opts) {
        const root = opts.root;
        const fInicio = opts.inicio;
        const fFin = opts.fin;
        const destinos = opts.destinosContainer;
        const onChange = typeof opts.onChange === "function" ? opts.onChange : () => { };
        if (!root || !fInicio || !fFin) return null;

        const state = {
            start: parse(fInicio.value),
            end: parse(fFin.value),
            selectingEnd: false,
            hover: null,
            view: null
        };
        const base = state.start || hoy();
        state.view = new Date(base.getFullYear(), base.getMonth(), 1);

        let syncing = false; // evita bucles al escribir valores de forma programática

        // ---------- estructura base ----------
        root.classList.add("trip-cal");
        root.innerHTML = `
            <div class="trip-cal-head">
                <button type="button" class="trip-cal-nav" data-nav="-1" aria-label="Mes anterior"><i class="bi bi-chevron-left"></i></button>
                <div class="trip-cal-title" aria-live="polite"></div>
                <button type="button" class="trip-cal-nav" data-nav="1" aria-label="Mes siguiente"><i class="bi bi-chevron-right"></i></button>
            </div>
            <div class="trip-cal-weekdays">${DIAS.map(d => `<span>${d}</span>`).join("")}</div>
            <div class="trip-cal-grid" role="grid"></div>
            <div class="trip-cal-hint small"></div>
            <div class="trip-cal-legend"></div>
            <div class="trip-cal-foot">
                <span class="trip-cal-summary"></span>
                <div class="d-flex gap-1">
                    <button type="button" class="trip-cal-link" data-action="today">Hoy</button>
                    <button type="button" class="trip-cal-link" data-action="clear">Limpiar</button>
                </div>
            </div>`;

        const elTitle = root.querySelector(".trip-cal-title");
        const elGrid = root.querySelector(".trip-cal-grid");
        const elHint = root.querySelector(".trip-cal-hint");
        const elLegend = root.querySelector(".trip-cal-legend");
        const elSummary = root.querySelector(".trip-cal-summary");

        // ---------- destinos ----------
        const cards = () => destinos ? Array.from(destinos.querySelectorAll(".destino-card")) : [];

        function nombreDestino(card, idx) {
            const sel = card.querySelector(".select-destino-catalogo");
            if (sel && sel.value) return sel.options[sel.selectedIndex].text;
            const ciudad = card.querySelector(".input-destino-ciudad")?.value.trim();
            return ciudad || `Destino #${idx + 1}`;
        }

        function estancias() {
            return cards().map((card, idx) => ({
                idx,
                nombre: nombreDestino(card, idx),
                color: COLORES_DESTINO[idx % COLORES_DESTINO.length],
                desde: parse(card.querySelector(".input-destino-llegada")?.value),
                hasta: parse(card.querySelector(".input-destino-salida")?.value)
            }));
        }

        function setVal(input, value) {
            if (input && input.value !== value) {
                input.value = value;
                input.dispatchEvent(new Event("change", { bubbles: true }));
            }
        }

        /** Lleva las fechas del viaje a los destinos (destino 1 / último destino) y acota el resto. */
        function syncDestinosDesdeViaje() {
            const list = cards();
            if (!list.length) return;
            const { start, end } = state;

            list.forEach((card, i) => {
                const inL = card.querySelector(".input-destino-llegada");
                const inS = card.querySelector(".input-destino-salida");
                if (!inL || !inS) return;

                // límites del calendario nativo de cada input
                inL.min = inS.min = iso(start);
                inL.max = inS.max = iso(end);

                let l = parse(inL.value);
                let s = parse(inS.value);

                if (i === 0 && start) l = start;
                if (i === list.length - 1 && end) s = end;

                if (start && l && l < start) l = start;
                if (end && l && l > end) l = end;
                if (start && s && s < start) s = start;
                if (end && s && s > end) s = end;
                if (l && s && s < l) s = l;

                setVal(inL, iso(l));
                setVal(inS, iso(s));
            });
        }

        // ---------- escritura del rango ----------
        function commit() {
            syncing = true;
            setVal(fInicio, iso(state.start));
            setVal(fFin, iso(state.end || state.start));
            syncDestinosDesdeViaje(); // destino 1 / último + acota los intermedios
            syncing = false;
            render();
            onChange({ start: state.start, end: state.end || state.start });
        }

        function setRange(start, end) {
            if (start && end && end < start) [start, end] = [end, start];
            state.start = start;
            state.end = end;
            commit();
        }

        // ---------- render ----------
        function render() {
            const { view, start, selectingEnd, hover } = state;
            const end = state.end || (selectingEnd ? null : start);
            const previewEnd = selectingEnd && hover && start && hover >= start ? hover : null;
            const rangeEnd = end || previewEnd;
            const today = hoy();
            const est = estancias();

            elTitle.textContent = `${MESES[view.getMonth()]} ${view.getFullYear()}`;
            elGrid.innerHTML = "";

            const y = view.getFullYear(), m = view.getMonth();
            const first = new Date(y, m, 1).getDay();
            const offset = first === 0 ? 6 : first - 1;
            const daysInMonth = new Date(y, m + 1, 0).getDate();

            for (let i = 0; i < offset; i++) {
                const pad = document.createElement("span");
                pad.className = "trip-cal-pad";
                elGrid.appendChild(pad);
            }

            for (let day = 1; day <= daysInMonth; day++) {
                const d = new Date(y, m, day);
                const btn = document.createElement("button");
                btn.type = "button";
                btn.className = "trip-cal-day";
                btn.dataset.date = iso(d);
                btn.setAttribute("aria-label", d.toLocaleDateString("es-ES", { weekday: "long", day: "numeric", month: "long", year: "numeric" }));

                const inRange = start && rangeEnd && d >= start && d <= rangeEnd;
                const isStart = sameDay(d, start);
                const isEnd = sameDay(d, rangeEnd);
                if (inRange) btn.classList.add("in-range");
                if (previewEnd && inRange) btn.classList.add("preview");
                if (isStart) btn.classList.add("is-start");
                if (isEnd) btn.classList.add("is-end");
                if (sameDay(d, today)) btn.classList.add("is-today");
                if (d < today) btn.classList.add("is-past");
                btn.setAttribute("aria-pressed", isStart || isEnd ? "true" : "false");

                const num = document.createElement("span");
                num.className = "trip-cal-num";
                num.textContent = day;
                btn.appendChild(num);

                // franjas de destinos
                const marks = est.filter(e => e.desde && e.hasta && d >= e.desde && d <= e.hasta);
                if (marks.length) {
                    const bar = document.createElement("span");
                    bar.className = "trip-cal-marks";
                    marks.slice(0, 3).forEach(e => {
                        const dot = document.createElement("i");
                        dot.style.background = e.color;
                        dot.title = e.nombre;
                        bar.appendChild(dot);
                    });
                    btn.appendChild(bar);
                    btn.title = marks.map(e => e.nombre).join(" · ");
                }

                elGrid.appendChild(btn);
            }

            // pista de interacción
            elHint.innerHTML = selectingEnd
                ? `<i class="bi bi-hand-index"></i> Ahora elige el <strong>día de vuelta</strong>`
                : `<i class="bi bi-hand-index"></i> Pulsa un día para elegir la <strong>ida</strong>`;
            elHint.classList.toggle("is-active", selectingEnd);

            // resumen
            if (start) {
                const fin = state.end || start;
                const dias = diffDias(start, fin) + 1;
                const noches = dias - 1;
                elSummary.innerHTML = `<strong>${dias} ${dias === 1 ? "día" : "días"}</strong> · ${noches} ${noches === 1 ? "noche" : "noches"}`;
            } else {
                elSummary.textContent = "Sin fechas";
            }

            // leyenda de destinos
            const conFechas = est.filter(e => e.desde && e.hasta);
            elLegend.innerHTML = conFechas.length > 1 || (conFechas.length === 1 && !conFechas[0].nombre.startsWith("Destino #"))
                ? conFechas.map(e => `
                    <span class="trip-cal-legend-item">
                        <i style="background:${e.color}"></i>${escapeHtml(e.nombre)}
                        <span class="text-muted">${e.desde.getDate()}/${e.desde.getMonth() + 1}–${e.hasta.getDate()}/${e.hasta.getMonth() + 1}</span>
                    </span>`).join("")
                : "";

            // pinta el borde izquierdo de cada tarjeta de destino con su color
            cards().forEach((card, i) => card.style.setProperty("--destino-color", COLORES_DESTINO[i % COLORES_DESTINO.length]));
        }

        function escapeHtml(s) {
            return s.replace(/[&<>"']/g, c => ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;" }[c]));
        }

        // ---------- eventos del calendario ----------
        elGrid.addEventListener("click", (e) => {
            const btn = e.target.closest(".trip-cal-day");
            if (!btn) return;
            const d = parse(btn.dataset.date);

            if (!state.selectingEnd || !state.start) {
                state.selectingEnd = true;
                state.hover = null;
                setRange(d, null);
            } else {
                state.selectingEnd = false;
                state.hover = null;
                if (d < state.start) setRange(d, state.start);
                else setRange(state.start, d);
            }
        });

        elGrid.addEventListener("mouseover", (e) => {
            if (!state.selectingEnd) return;
            const btn = e.target.closest(".trip-cal-day");
            const d = btn ? parse(btn.dataset.date) : null;
            if (!sameDay(d, state.hover)) { state.hover = d; render(); }
        });
        elGrid.addEventListener("mouseleave", () => {
            if (state.selectingEnd && state.hover) { state.hover = null; render(); }
        });

        root.addEventListener("click", (e) => {
            const nav = e.target.closest("[data-nav]");
            if (nav) {
                const step = Number(nav.dataset.nav);
                state.view = new Date(state.view.getFullYear(), state.view.getMonth() + step, 1);
                render();
                return;
            }
            const action = e.target.closest("[data-action]")?.dataset.action;
            if (action === "today") {
                const t = hoy();
                state.view = new Date(t.getFullYear(), t.getMonth(), 1);
                render();
            } else if (action === "clear") {
                state.selectingEnd = false;
                state.start = state.end = null;
                syncing = true;
                setVal(fInicio, "");
                setVal(fFin, "");
                syncing = false;
                render();
                onChange({ start: null, end: null });
            }
        });

        // Escape cancela la selección en curso
        root.addEventListener("keydown", (e) => {
            if (e.key === "Escape" && state.selectingEnd) {
                state.selectingEnd = false;
                state.hover = null;
                render();
            }
        });

        // ---------- inputs De / Hasta ----------
        function fromInputs() {
            if (syncing) return;
            state.selectingEnd = false;
            let s = parse(fInicio.value);
            let f = parse(fFin.value);
            if (s && f && f < s) f = s;
            if (s) state.view = new Date(s.getFullYear(), s.getMonth(), 1);
            setRange(s, f);
        }
        fInicio.addEventListener("change", fromInputs);
        fFin.addEventListener("change", fromInputs);

        // ---------- destinos -> viaje ----------
        if (destinos) {
            destinos.addEventListener("change", (e) => {
                if (syncing) return;
                const list = cards();
                const card = e.target.closest(".destino-card");
                const idx = list.indexOf(card);

                if (e.target.classList.contains("input-destino-llegada") && idx === 0) {
                    const d = parse(e.target.value);
                    if (d) {
                        state.view = new Date(d.getFullYear(), d.getMonth(), 1);
                        setRange(d, state.end && state.end >= d ? state.end : d);
                        return;
                    }
                }
                if (e.target.classList.contains("input-destino-salida") && idx === list.length - 1) {
                    const d = parse(e.target.value);
                    if (d) {
                        setRange(state.start && state.start <= d ? state.start : d, d);
                        return;
                    }
                }
                if (e.target.matches(".input-destino-llegada, .input-destino-salida")) {
                    syncing = true;
                    syncDestinosDesdeViaje();
                    syncing = false;
                }
                render();
            });
            destinos.addEventListener("input", (e) => {
                if (e.target.classList.contains("input-destino-ciudad")) render();
            });

            // Añadir / quitar destinos: el nuevo "último" hereda la fecha de fin del viaje
            new MutationObserver(() => {
                syncing = true;
                syncDestinosDesdeViaje();
                syncing = false;
                render();
            }).observe(destinos, { childList: true });
        }

        // estado inicial
        syncing = true;
        syncDestinosDesdeViaje();
        syncing = false;
        render();
        onChange({ start: state.start, end: state.end || state.start });

        return { render, setRange };
    }

    window.DSMTripCalendar = { init };
})();