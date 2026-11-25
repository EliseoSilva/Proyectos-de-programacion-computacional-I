
"use strict";

// ============================================
// ELEMENTOS DEL DOCUMENTO
// ============================================

const tabla = document.getElementById("tablaSolicitudes");
const buscar = document.getElementById("buscarSolicitud");

const filtroEstado = document.getElementById("filtroEstado");
const filtroPrioridad = document.getElementById("filtroPrioridad");

const modal = document.getElementById("modalSolicitud");
const modalDetalles = document.getElementById("modalDetalles");
const formulario = document.getElementById("formSolicitud");

const mensajeFormulario = document.getElementById("mensajeSolicitud");

const selectUsuario = document.getElementById("solicitante");
const selectCategoria = document.getElementById("categoriaSolicitud");
const selectUbicacion = document.getElementById("ubicacionSolicitud");

const selectPrioridad = document.getElementById("prioridadSolicitud");
const selectEstado = document.getElementById("estadoSolicitud");

const API = "/api/solicitudes";

let solicitudes = [];

let catalogos = {
    usuarios: [],
    categorias: [],
    ubicaciones: []
};

// ============================================
// COMUNICACIÓN CON LA API
// ============================================

async function solicitarAPI(url, opciones = {}) {

    const configuracion = {
        ...opciones,
        credentials: "same-origin",
        headers: {
            Accept: "application/json",
            ...(opciones.body
                ? { "Content-Type": "application/json" }
                : {}),
            ...opciones.headers
        }
    };

    const respuesta = await fetch(url, configuracion);

    const contenido = await respuesta.text();

    let datos = null;

    if (contenido) {
        try {
            datos = JSON.parse(contenido);
        } catch {
            datos = { mensaje: contenido };
        }
    }

    if (!respuesta.ok) {
        const mensaje =
            datos?.mensaje ||
            datos?.title ||
            `Error HTTP ${respuesta.status}`;

        throw new Error(mensaje);
    }

    return datos;
}

// ============================================
// FUNCIONES AUXILIARES
// ============================================

function escapar(texto) {
    return String(texto ?? "").replace(/[&<>"']/g, caracter => ({
        "&": "&amp;",
        "<": "&lt;",
        ">": "&gt;",
        '"': "&quot;",
        "'": "&#39;"
    })[caracter]);
}

function obtenerFechaLocal() {

    const fecha = new Date();

    return new Date(
        fecha.getTime() -
        fecha.getTimezoneOffset() * 60000
    ).toISOString().slice(0, 10);
}

function fechaParaInput(fecha) {

    if (!fecha) return "";

    return String(fecha).slice(0, 10);
}

function formatoFecha(fecha) {

    const valor = fechaParaInput(fecha);

    if (!valor) return "Sin fecha";

    const [anio, mes, dia] = valor.split("-");

    return `${dia}/${mes}/${anio}`;
}

function mostrarMensaje(texto, esError = true) {

    mensajeFormulario.style.color =
        esError ? "#c0392b" : "#25834f";

    mensajeFormulario.textContent = texto;
}

function clasePrioridad(prioridad) {

    return {
        Alta: "prioridad-alta",
        Media: "prioridad-media",
        Baja: "prioridad-baja"
    }[prioridad] || "prioridad-media";
}

function claseEstado(estado) {

    return {
        Activa: "estado-proceso",
        Pendiente: "estado-proceso",
        "En proceso": "estado-entregada",
        Resuelta: "estado-disponible"
    }[estado] || "estado-proceso";
}

// ============================================
// CARGAR CATÁLOGOS DESDE SQL SERVER
// ============================================

function llenarSelector(selector, elementos, obtenerId, obtenerTexto, textoInicial) {

    selector.replaceChildren();

    const opcionInicial = document.createElement("option");

    opcionInicial.value = "";
    opcionInicial.textContent = textoInicial;

    selector.appendChild(opcionInicial);

    elementos.forEach(elemento => {

        const opcion = document.createElement("option");

        opcion.value = obtenerId(elemento);
        opcion.textContent = obtenerTexto(elemento);

        selector.appendChild(opcion);
    });
}

function renderizarCatalogos() {

    llenarSelector(
        selectUsuario,
        catalogos.usuarios,
        u => u.idUsuario,
        u => `${u.nombreCompleto} (${u.correo})`,
        "Selecciona un usuario"
    );

    llenarSelector(
        selectCategoria,
        catalogos.categorias,
        c => c.idCategoria,
        c => c.nombre,
        "Selecciona una categoría"
    );

    llenarSelector(
        selectUbicacion,
        catalogos.ubicaciones,
        u => u.idUbicacion,
        u => u.nombre,
        "Selecciona una ubicación"
    );
}

async function cargarCatalogos() {

    catalogos = await solicitarAPI(`${API}/catalogos`);

    renderizarCatalogos();
}

// ============================================
// CONSULTAR SOLICITUDES
// ============================================

async function cargarSolicitudes() {

    solicitudes = await solicitarAPI(API);

    renderizarSolicitudes();
}

// ============================================
// ESTADÍSTICAS
// ============================================

function actualizarResumen() {

    document.getElementById("totalSolicitudes").textContent =
        solicitudes.length;

    document.getElementById("totalPendientes").textContent =
        solicitudes.filter(s => s.estado === "Pendiente").length;

    document.getElementById("totalAtendidas").textContent =
        solicitudes.filter(s => s.estado === "Resuelta").length;
}

// ============================================
// RENDERIZAR TABLA
// ============================================

function renderizarSolicitudes() {

    const termino = buscar.value.trim().toLocaleLowerCase("es");

    const resultados = solicitudes.filter(s => {

        const coincideTexto = [
            s.titulo,
            s.solicitante,
            s.categoria,
            s.ubicacion,
            s.idSolicitud
        ].some(valor =>
            String(valor ?? "")
                .toLocaleLowerCase("es")
                .includes(termino)
        );

        const coincideEstado =
            !filtroEstado.value ||
            s.estado === filtroEstado.value;

        const coincidePrioridad =
            !filtroPrioridad.value ||
            s.prioridad === filtroPrioridad.value;

        return coincideTexto &&
            coincideEstado &&
            coincidePrioridad;
    });

    if (resultados.length === 0) {

        tabla.innerHTML = `
            <tr>
                <td colspan="7" class="sin-resultados">
                    No se encontraron solicitudes.
                </td>
            </tr>
        `;

    } else {

        tabla.innerHTML = resultados.map(s => `

            <tr>
                <td>
                    <div class="nombre-registro">

                        <div class="registro-icono">▤</div>

                        <div>
                            <strong>${escapar(s.titulo)}</strong>
                            <small>ID: ${s.idSolicitud}</small>
                        </div>

                    </div>
                </td>

                <td>${escapar(s.solicitante)}</td>

                <td>${escapar(s.categoria)}</td>

                <td>
                    <span class="prioridad ${clasePrioridad(s.prioridad)}">
                        ${escapar(s.prioridad)}
                    </span>
                </td>

                <td>${formatoFecha(s.fechaPublicacion)}</td>

                <td>
                    <span class="estado ${claseEstado(s.estado)}">
                        ${escapar(s.estado)}
                    </span>
                </td>

                <td>
                    <div class="acciones">

                        <button
                            type="button"
                            class="btn-accion"
                            data-accion="ver"
                            data-id="${s.idSolicitud}"
                            title="Ver detalles"
                            aria-label="Ver detalles">
                            ◉
                        </button>

                        <button
                            type="button"
                            class="btn-accion"
                            data-accion="editar"
                            data-id="${s.idSolicitud}"
                            title="Editar"
                            aria-label="Editar">
                            ✎
                        </button>

                        <button
                            type="button"
                            class="btn-accion eliminar"
                            data-accion="eliminar"
                            data-id="${s.idSolicitud}"
                            title="Eliminar"
                            aria-label="Eliminar">
                            ×
                        </button>

                    </div>
                </td>
            </tr>

        `).join("");
    }

    document.getElementById("textoResultados").textContent =
        `Mostrando ${resultados.length} de ${solicitudes.length} registros`;

    actualizarResumen();
}

// ============================================
// FORMULARIO: NUEVA SOLICITUD
// ============================================

function limpiarFormulario() {

    formulario.reset();

    document.getElementById("solicitudId").value = "";

    document.getElementById("tituloModal").textContent =
        "Nueva solicitud";

    document.getElementById("fechaSolicitud").value =
        obtenerFechaLocal();

    selectEstado.value = "Pendiente";

    mostrarMensaje("", false);
}

// ============================================
// FORMULARIO: EDITAR SOLICITUD
// ============================================

function editarSolicitud(id) {

    const solicitud = solicitudes.find(
        s => s.idSolicitud === id
    );

    if (!solicitud) return;

    limpiarFormulario();

    document.getElementById("tituloModal").textContent =
        "Editar solicitud";

    document.getElementById("solicitudId").value =
        solicitud.idSolicitud;

    document.getElementById("tituloSolicitud").value =
        solicitud.titulo;

    selectUsuario.value =
        solicitud.idUsuario ?? "";

    selectCategoria.value =
        solicitud.idCategoria ?? "";

    selectUbicacion.value =
        solicitud.idUbicacion ?? "";

    selectPrioridad.value =
        solicitud.prioridad ?? "Media";

    selectEstado.value =
        solicitud.estado ?? "Pendiente";

    document.getElementById("fechaSolicitud").value =
        fechaParaInput(solicitud.fechaPublicacion);

    document.getElementById("descripcionSolicitud").value =
        solicitud.descripcion;

    modal.showModal();
}

// ============================================
// CONSULTAR DETALLES
// ============================================

function verDetalles(id) {

    const solicitud = solicitudes.find(
        s => s.idSolicitud === id
    );

    if (!solicitud) return;

    document.getElementById("detalleTitulo").textContent =
        solicitud.titulo;

    const campos = [
        ["Identificador", solicitud.idSolicitud],
        ["Solicitante", solicitud.solicitante],
        ["Categoría", solicitud.categoria],
        ["Ubicación", solicitud.ubicacion],
        ["Prioridad", solicitud.prioridad],
        ["Fecha de publicación", formatoFecha(solicitud.fechaPublicacion)],
        ["Estado", solicitud.estado],
        ["Descripción", solicitud.descripcion]
    ];

    document.getElementById("contenidoDetalles").innerHTML =
        campos.map(([titulo, valor]) => `
            <div class="detalle-item">
                <span>${escapar(titulo)}</span>
                <p>${escapar(valor)}</p>
            </div>
        `).join("");

    modalDetalles.showModal();
}

// ============================================
// ELIMINAR SOLICITUD
// ============================================

async function eliminarSolicitud(id) {

    const solicitud = solicitudes.find(
        s => s.idSolicitud === id
    );

    if (!solicitud) return;

    const confirmar = confirm(
        `¿Deseas eliminar la solicitud "${solicitud.titulo}"?`
    );

    if (!confirmar) return;

    try {

        await solicitarAPI(`${API}/${id}`, {
            method: "DELETE"
        });

        await cargarSolicitudes();

        alert("Solicitud eliminada correctamente.");

    } catch (error) {

        alert(error.message);
    }
}

// ============================================
// GUARDAR: CREAR O ACTUALIZAR
// ============================================

formulario.addEventListener("submit", async evento => {

    evento.preventDefault();

    if (!formulario.reportValidity()) return;

    const id = document.getElementById("solicitudId").value;

    const registro = {

        idUsuario: Number(selectUsuario.value),

        idCategoria: Number(selectCategoria.value),

        idUbicacion: Number(selectUbicacion.value),

        titulo: document.getElementById("tituloSolicitud")
            .value.trim(),

        descripcion: document.getElementById("descripcionSolicitud")
            .value.trim(),

        fechaPublicacion:
            document.getElementById("fechaSolicitud").value +
            "T00:00:00",

        prioridad: selectPrioridad.value,

        estado: selectEstado.value
    };

    if (
        !registro.idUsuario ||
        !registro.idCategoria ||
        !registro.idUbicacion
    ) {

        mostrarMensaje(
            "Selecciona un usuario, categoría y ubicación válidos."
        );

        return;
    }

    if (!registro.titulo || !registro.descripcion) {

        mostrarMensaje(
            "Completa todos los campos obligatorios."
        );

        return;
    }

    const botonGuardar =
        formulario.querySelector('button[type="submit"]');

    botonGuardar.disabled = true;

    botonGuardar.textContent = "Guardando...";

    try {

        const url = id
            ? `${API}/${id}`
            : API;

        const metodo = id
            ? "PUT"
            : "POST";

        const respuesta = await solicitarAPI(url, {
            method: metodo,
            body: JSON.stringify(registro)
        });

        await cargarSolicitudes();

        modal.close();

        alert(
            respuesta?.mensaje ||
            (id
                ? "Solicitud actualizada correctamente."
                : "Solicitud creada correctamente.")
        );

    } catch (error) {

        mostrarMensaje(error.message);

    } finally {

        botonGuardar.disabled = false;

        botonGuardar.textContent = "Guardar solicitud";
    }
});

// ============================================
// EVENTOS DE LOS BOTONES
// ============================================

document.getElementById("btnNuevaSolicitud")
    .addEventListener("click", () => {

        limpiarFormulario();

        modal.showModal();
    });

document.getElementById("btnCerrar")
    .addEventListener("click", () => modal.close());

document.getElementById("btnCancelar")
    .addEventListener("click", () => modal.close());

document.getElementById("btnCerrarDetalle")
    .addEventListener("click", () => modalDetalles.close());

// ============================================
// BÚSQUEDA Y FILTROS
// ============================================

buscar.addEventListener("input", renderizarSolicitudes);

filtroEstado.addEventListener(
    "change",
    renderizarSolicitudes
);

filtroPrioridad.addEventListener(
    "change",
    renderizarSolicitudes
);

document.getElementById("btnLimpiarFiltros")
    .addEventListener("click", () => {

        buscar.value = "";
        filtroEstado.value = "";
        filtroPrioridad.value = "";

        renderizarSolicitudes();
    });

// ============================================
// ACCIONES DE LA TABLA
// ============================================

tabla.addEventListener("click", evento => {

    const boton = evento.target.closest(
        "button[data-accion]"
    );

    if (!boton) return;

    const id = Number(boton.dataset.id);

    if (boton.dataset.accion === "ver") {
        verDetalles(id);
    }

    if (boton.dataset.accion === "editar") {
        editarSolicitud(id);
    }

    if (boton.dataset.accion === "eliminar") {
        eliminarSolicitud(id);
    }
});

// ============================================
// INICIALIZACIÓN
// ============================================

async function inicializar() {

    try {

        await Promise.all([
            cargarCatalogos(),
            cargarSolicitudes()
        ]);

    } catch (error) {

        console.error("Error al inicializar solicitudes:", error);

        tabla.innerHTML = `
            <tr>
                <td colspan="7" class="sin-resultados">
                    No fue posible cargar las solicitudes.
                    Verifica tu sesión y la conexión con el servidor.
                </td>
            </tr>
        `;

        document.getElementById("textoResultados").textContent =
            error.message;
    }
}

inicializar();
