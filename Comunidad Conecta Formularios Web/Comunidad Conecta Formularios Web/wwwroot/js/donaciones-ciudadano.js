"use strict";
(() => {
    const api = window.CiudadanoApi;
    const base = "/api/ciudadano/donaciones";
    const $ = id => document.getElementById(id);
    const lista = $("lista"), modal = $("modal"), form = $("form");
    let donaciones = [];

    async function cargarCatalogos() {
        const data = await api.request(`${base}/catalogos`);
        $("categoria").innerHTML = `<option value="">Selecciona una categoría</option>` +
            (data.categorias || []).map(c => `<option value="${c.idCategoria}">${api.escape(c.nombre)}</option>`).join("");
    }

    async function cargar() {
        donaciones = await api.request(base);
        $("total").textContent = donaciones.length;
        $("disponibles").textContent = donaciones.filter(d => d.estado === "Disponible").length;
        $("otras").textContent = donaciones.filter(d => d.estado !== "Disponible").length;
        renderizar();
    }

    function renderizar() {
        const term = $("buscar").value.trim().toLocaleLowerCase("es");
        const datos = donaciones.filter(d => `${d.titulo} ${d.descripcion} ${d.categoria}`.toLocaleLowerCase("es").includes(term));
        if (!datos.length) {
            lista.innerHTML = `<p class="cm-vacio">${donaciones.length ? "No hay donaciones que coincidan con la búsqueda." : "Todavía no has publicado donaciones."}</p>`;
            return;
        }
        lista.innerHTML = datos.map(d => {
            const editable = d.estado === "Disponible";
            return `<article class="cm-card"><h3>${api.escape(d.titulo)}</h3>
                <div class="cm-meta"><span>${api.escape(d.categoria)}</span><span>${api.date(d.fechaPublicacion)}</span><span class="cm-etiqueta-estado">${api.escape(d.estado)}</span></div>
                <p>${api.escape(d.descripcion)}</p>
                <div class="cm-acciones"><button type="button" data-action="edit" data-id="${d.idDonacion}" ${editable ? "" : "disabled"}>Editar</button><button type="button" class="danger" data-action="delete" data-id="${d.idDonacion}" ${editable ? "" : "disabled"}>Retirar</button></div>
            </article>`;
        }).join("");
    }

    function abrir(d = null) {
        form.reset(); $("id").value = d?.idDonacion || "";
        $("tituloModal").textContent = d ? "Editar donación" : "Nueva donación";
        $("titulo").value = d?.titulo || ""; $("descripcion").value = d?.descripcion || ""; $("categoria").value = d?.idCategoria || "";
        $("guardar").textContent = d ? "Guardar cambios" : "Publicar donación";
        api.message($("mensajeForm"), "", false); modal.showModal();
    }

    form.addEventListener("submit", async event => {
        event.preventDefault(); if (!form.reportValidity()) return;
        const id = $("id").value;
        const body = { idCategoria: Number($("categoria").value), titulo: $("titulo").value.trim(), descripcion: $("descripcion").value.trim() };
        const btn = $("guardar"); btn.disabled = true; btn.textContent = "Guardando...";
        try {
            const result = await api.request(id ? `${base}/${id}` : base, { method: id ? "PUT" : "POST", body: JSON.stringify(body) });
            modal.close(); await cargar(); api.message($("mensajePagina"), result?.mensaje || "Donación guardada.", false);
        } catch (error) { api.message($("mensajeForm"), error.message); }
        finally { btn.disabled = false; btn.textContent = id ? "Guardar cambios" : "Publicar donación"; }
    });

    lista.addEventListener("click", async event => {
        const button = event.target.closest("button[data-action]"); if (!button) return;
        const d = donaciones.find(x => x.idDonacion === Number(button.dataset.id)); if (!d) return;
        if (button.dataset.action === "edit") { abrir(d); return; }
        if (button.dataset.action === "delete" && confirm(`¿Retirar la donación "${d.titulo}"?`)) {
            try { const result = await api.request(`${base}/${d.idDonacion}`, { method: "DELETE" }); await cargar(); api.message($("mensajePagina"), result?.mensaje || "Donación retirada.", false); }
            catch (error) { api.message($("mensajePagina"), error.message); }
        }
    });

    $("btnNueva").addEventListener("click", () => abrir()); $("cerrar").addEventListener("click", () => modal.close()); $("cancelar").addEventListener("click", () => modal.close()); $("buscar").addEventListener("input", renderizar);
    Promise.all([cargarCatalogos(), cargar()]).catch(error => { lista.innerHTML = `<p class="cm-vacio">No fue posible cargar tus donaciones: ${api.escape(error.message)}</p>`; api.message($("mensajePagina"), error.message); });
})();
