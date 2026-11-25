"use strict";

const API_SOLICITUDES_CIUDADANO = "/api/ciudadano/solicitudes";

const listaSolicitudes = document.getElementById("listaSolicitudes");
const modalSolicitudCiudadano = document.getElementById("modalSolicitud");
const formularioSolicitudCiudadano = document.getElementById("formSolicitud");
const selectorCategoriaCiudadano = document.getElementById("categoriaSolicitud");
const mensajeSolicitudCiudadano = document.getElementById("mensajeSolicitud");
const mensajePaginaCiudadano = document.getElementById("mensajePagina");
const botonGuardarSolicitud = document.getElementById("btnGuardarSolicitud");

let misSolicitudes = [];

async function solicitarApiCiudadano(url, opciones = {}) {
    const respuesta = await fetch(url, {
        ...opciones,
        credentials: "same-origin",
        cache: "no-store",
        headers: {
            Accept: "application/json",
            ...(opciones.body ? { "Content-Type": "application/json" } : {}),
            ...opciones.headers
        }
    });

    const texto = await respuesta.text();
    let datos = null;

    if (texto) {
        try {
            datos = JSON.parse(texto);
        } catch {
            datos = { mensaje: texto };
        }
    }

    if (!respuesta.ok) {
        throw new Error(
            datos?.mensaje || datos?.title || `Error HTTP ${respuesta.status}`
        );
    }

    return datos;
}

function escaparHtmlCiudadano(valor) {
    return String(valor ?? "").replace(/[&<>"']/g, caracter => ({
        "&": "&amp;",
        "<": "&lt;",
        ">": "&gt;",
        '"': "&quot;",
        "'": "&#39;"
    })[caracter]);
}

function fechaSolicitudCiudadano(valor) {
    if (!valor) return "Fecha no disponible";
    const fecha = String(valor).slice(0, 10);
    const partes = fecha.split("-");
    if (partes.length !== 3) return fecha;
    return `${partes[2]}/${partes[1]}/${partes[0]}`;
}

function claseEstadoSolicitudCiudadano(estado) {
    if (estado === "Resuelta") return "resuelta";
    if (estado === "En proceso" || estado === "Activa") return "proceso";
    return "";
}

function mostrarMensajeSolicitudCiudadano(texto, esError = false) {
    mensajeSolicitudCiudadano.textContent = texto;
    mensajeSolicitudCiudadano.style.color = esError ? "#c0392b" : "#25834f";
}

function renderizarMisSolicitudes() {
    const termino = document.getElementById("buscarSolicitud").value
        .trim().toLocaleLowerCase("es");
    const estadoFiltro = document.getElementById("filtroEstado").value;

    const resultados = misSolicitudes.filter(solicitud => {
        const coincideTexto = [
            solicitud.titulo,
            solicitud.descripcion,
            solicitud.categoria
        ].some(valor => String(valor ?? "").toLocaleLowerCase("es").includes(termino));

        const coincideEstado = !estadoFiltro || solicitud.estado === estadoFiltro;
        return coincideTexto && coincideEstado;
    });

    document.getElementById("totalSolicitudes").textContent = misSolicitudes.length;
    document.getElementById("totalPendientes").textContent =
        misSolicitudes.filter(s => s.estado === "Pendiente").length;
    document.getElementById("totalResueltas").textContent =
        misSolicitudes.filter(s => s.estado === "Resuelta").length;

    if (resultados.length === 0) {
        listaSolicitudes.innerHTML = `
            <div class="sc-vacio">
                ${misSolicitudes.length === 0
                    ? "Todavía no has publicado solicitudes. Usa «Nueva solicitud» para comenzar."
                    : "No hay solicitudes que coincidan con tu búsqueda."}
            </div>`;
        return;
    }

    listaSolicitudes.innerHTML = resultados.map(s => `
        <article class="sc-solicitud">
            <div class="sc-solicitud-cabecera">
                <div>
                    <h3>${escaparHtmlCiudadano(s.titulo)}</h3>
                    <div class="sc-meta">
                        <span>${escaparHtmlCiudadano(s.categoria)}</span>
                        <span>Publicada: ${fechaSolicitudCiudadano(s.fechaPublicacion)}</span>
                        <span>Prioridad: ${escaparHtmlCiudadano(s.prioridad)}</span>
                    </div>
                </div>
                <span class="sc-estado ${claseEstadoSolicitudCiudadano(s.estado)}">
                    ${escaparHtmlCiudadano(s.estado)}
                </span>
            </div>
            <p class="sc-descripcion">${escaparHtmlCiudadano(s.descripcion)}</p>
            <div class="sc-acciones">
                <button type="button" class="sc-btn-accion" data-accion="editar" data-id="${s.idSolicitud}">Editar</button>
                <button type="button" class="sc-btn-accion eliminar" data-accion="eliminar" data-id="${s.idSolicitud}">Eliminar</button>
            </div>
        </article>
    `).join("");
}

async function cargarCategoriasCiudadano() {
    const datos = await solicitarApiCiudadano(`${API_SOLICITUDES_CIUDADANO}/catalogos`);
    const categorias = datos?.categorias || [];

    selectorCategoriaCiudadano.replaceChildren();
    const inicial = document.createElement("option");
    inicial.value = "";
    inicial.textContent = "Selecciona una categoría";
    selectorCategoriaCiudadano.appendChild(inicial);

    categorias.forEach(categoria => {
        const opcion = document.createElement("option");
        opcion.value = categoria.idCategoria;
        opcion.textContent = categoria.nombre;
        selectorCategoriaCiudadano.appendChild(opcion);
    });

    if (categorias.length === 0) {
        selectorCategoriaCiudadano.disabled = true;
        throw new Error("No hay categorías activas disponibles. Contacta al administrador.");
    }
}

async function cargarMisSolicitudes() {
    misSolicitudes = await solicitarApiCiudadano(API_SOLICITUDES_CIUDADANO);
    renderizarMisSolicitudes();
}

function limpiarFormularioSolicitudCiudadano() {
    formularioSolicitudCiudadano.reset();
    document.getElementById("solicitudId").value = "";
    document.getElementById("tituloModal").textContent = "Nueva solicitud";
    botonGuardarSolicitud.textContent = "Publicar solicitud";
    mostrarMensajeSolicitudCiudadano("");
}

function abrirNuevaSolicitudCiudadano() {
    limpiarFormularioSolicitudCiudadano();
    modalSolicitudCiudadano.showModal();
}

function editarMiSolicitudCiudadano(id) {
    const solicitud = misSolicitudes.find(s => s.idSolicitud === id);
    if (!solicitud) return;

    limpiarFormularioSolicitudCiudadano();
    document.getElementById("solicitudId").value = solicitud.idSolicitud;
    document.getElementById("tituloModal").textContent = "Editar mi solicitud";
    document.getElementById("tituloSolicitud").value = solicitud.titulo;
    document.getElementById("descripcionSolicitud").value = solicitud.descripcion;
    selectorCategoriaCiudadano.value = String(solicitud.idCategoria ?? "");
    botonGuardarSolicitud.textContent = "Guardar cambios";
    modalSolicitudCiudadano.showModal();
}

async function eliminarMiSolicitudCiudadano(id) {
    const solicitud = misSolicitudes.find(s => s.idSolicitud === id);
    if (!solicitud) return;

    const confirmar = confirm(`¿Deseas eliminar tu solicitud «${solicitud.titulo}»?`);
    if (!confirmar) return;

    try {
        await solicitarApiCiudadano(`${API_SOLICITUDES_CIUDADANO}/${id}`, {
            method: "DELETE"
        });
        await cargarMisSolicitudes();
        mensajePaginaCiudadano.textContent = "La solicitud se eliminó correctamente.";
        mensajePaginaCiudadano.style.color = "#25834f";
    } catch (error) {
        mensajePaginaCiudadano.textContent = error.message;
        mensajePaginaCiudadano.style.color = "#c0392b";
    }
}

formularioSolicitudCiudadano.addEventListener("submit", async evento => {
    evento.preventDefault();

    if (!formularioSolicitudCiudadano.reportValidity()) return;

    const id = document.getElementById("solicitudId").value;
    const datos = {
        idCategoria: Number(selectorCategoriaCiudadano.value),
        titulo: document.getElementById("tituloSolicitud").value.trim(),
        descripcion: document.getElementById("descripcionSolicitud").value.trim()
    };

    if (!datos.idCategoria || !datos.titulo || !datos.descripcion) {
        mostrarMensajeSolicitudCiudadano("Completa todos los campos obligatorios.", true);
        return;
    }

    botonGuardarSolicitud.disabled = true;
    botonGuardarSolicitud.textContent = "Guardando...";

    try {
        await solicitarApiCiudadano(
            id ? `${API_SOLICITUDES_CIUDADANO}/${id}` : API_SOLICITUDES_CIUDADANO,
            {
                method: id ? "PUT" : "POST",
                body: JSON.stringify(datos)
            }
        );

        modalSolicitudCiudadano.close();
        limpiarFormularioSolicitudCiudadano();
        await cargarMisSolicitudes();

        mensajePaginaCiudadano.textContent = id
            ? "Tu solicitud se actualizó correctamente."
            : "Tu solicitud se publicó correctamente.";
        mensajePaginaCiudadano.style.color = "#25834f";
    } catch (error) {
        mostrarMensajeSolicitudCiudadano(error.message, true);
    } finally {
        botonGuardarSolicitud.disabled = false;
        botonGuardarSolicitud.textContent =
            document.getElementById("solicitudId").value
                ? "Guardar cambios"
                : "Publicar solicitud";
    }
});

document.getElementById("btnNuevaSolicitud").addEventListener("click", abrirNuevaSolicitudCiudadano);
document.getElementById("btnCerrarModal").addEventListener("click", () => modalSolicitudCiudadano.close());
document.getElementById("btnCancelar").addEventListener("click", () => modalSolicitudCiudadano.close());
document.getElementById("buscarSolicitud").addEventListener("input", renderizarMisSolicitudes);
document.getElementById("filtroEstado").addEventListener("change", renderizarMisSolicitudes);

listaSolicitudes.addEventListener("click", evento => {
    const boton = evento.target.closest("button[data-accion]");
    if (!boton) return;

    const id = Number(boton.dataset.id);
    if (!Number.isInteger(id) || id <= 0) return;

    if (boton.dataset.accion === "editar") editarMiSolicitudCiudadano(id);
    if (boton.dataset.accion === "eliminar") eliminarMiSolicitudCiudadano(id);
});

async function inicializarSolicitudesCiudadano() {
    try {
        await cargarCategoriasCiudadano();
        await cargarMisSolicitudes();
    } catch (error) {
        console.error("Error al cargar el módulo ciudadano de solicitudes:", error);
        listaSolicitudes.innerHTML = `<p class="sc-vacio">No fue posible cargar el módulo. ${escaparHtmlCiudadano(error.message)}</p>`;
        mensajePaginaCiudadano.textContent = error.message;
        mensajePaginaCiudadano.style.color = "#c0392b";
    }
}

inicializarSolicitudesCiudadano();
