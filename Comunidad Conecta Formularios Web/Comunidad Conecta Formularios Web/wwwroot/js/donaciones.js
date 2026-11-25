
const API = {
    donaciones: "/api/donaciones",
    categorias: "/api/categorias?estado=true",
    donantes: "/api/usuarios/donantes"
};

const tabla = document.getElementById("tablaDonaciones");
const buscar = document.getElementById("buscarDonacion");
const filtroEstado = document.getElementById("filtroEstado");
const modal = document.getElementById("modalDonacion");
const modalDetalles = document.getElementById("modalDetalles");
const formulario = document.getElementById("formDonacion");
const mensaje = document.getElementById("mensajeDonacion");

const selectCategoria = document.getElementById("categoriaDonacion");
const selectDonante = document.getElementById("donante");

let donaciones = [];
let categorias = [];
let donantes = [];

const obtenerFechaLocal = () => {
    const fecha = new Date();
    const zona = fecha.getTimezoneOffset() * 60000;

    return new Date(fecha.getTime() - zona)
        .toISOString().slice(0, 10);
};

// =========================================
// FUNCIONES GENERALES
// =========================================

function escapar(texto) {
    return String(texto ?? "").replace(/[&<>"']/g, caracter => ({
        "&": "&amp;",
        "<": "&lt;",
        ">": "&gt;",
        '"': "&quot;",
        "'": "&#39;"
    })[caracter]);
}

function formatoFecha(fecha) {
    if (!fecha) return "Sin fecha";

    const fechaLimpia = String(fecha).slice(0, 10);
    const partes = fechaLimpia.split("-");

    if (partes.length !== 3) return "Sin fecha";

    const [anio, mes, dia] = partes;

    return `${dia}/${mes}/${anio}`;
}

function claseEstado(estado) {
    if (estado === "Disponible") return "estado-disponible";
    if (estado === "Entregada") return "estado-entregada";

    return "estado-proceso";
}

async function solicitarAPI(url, opciones = {}) {
    const respuesta = await fetch(url, {
        ...opciones,
        headers: {
            ...(opciones.body
                ? { "Content-Type": "application/json" }
                : {}),
            ...opciones.headers
        }
    });

    const contenido = await respuesta.text();

    let datos = null;

    if (contenido) {
        try {
            datos = JSON.parse(contenido);
        } catch {
            datos = contenido;
        }
    }

    if (!respuesta.ok) {
        const error = datos?.mensaje ||
            datos?.title ||
            datos?.detail ||
            `Error HTTP ${respuesta.status}`;

        throw new Error(error);
    }

    return datos;
}

// =========================================
// CARGAR CATEGORÍAS
// =========================================

async function cargarCategorias() {
    categorias = await solicitarAPI(API.categorias);

    selectCategoria.innerHTML =
        '<option value="">Selecciona una categoría</option>';

    categorias.forEach(categoria => {
        const opcion = document.createElement("option");

        opcion.value = categoria.idCategoria;
        opcion.textContent = categoria.nombre;

        selectCategoria.appendChild(opcion);
    });
}

// =========================================
// CARGAR DONANTES
// =========================================

async function cargarDonantes() {
    donantes = await solicitarAPI(API.donantes);

    selectDonante.innerHTML =
        '<option value="">Selecciona un donante</option>';

    donantes.forEach(donante => {
        const opcion = document.createElement("option");

        opcion.value = donante.id_usuario;
        opcion.textContent = donante.nombreCompleto;

        selectDonante.appendChild(opcion);
    });
}

// =========================================
// CARGAR DONACIONES
// =========================================

async function cargarDonaciones() {
    tabla.innerHTML = `
        <tr>
            <td colspan="6" class="sin-resultados">
                Cargando donaciones...
            </td>
        </tr>
    `;

    try {
        donaciones = await solicitarAPI(API.donaciones);

        renderizarDonaciones();

    } catch (error) {
        console.error("Error al cargar donaciones:", error);

        tabla.innerHTML = `
            <tr>
                <td colspan="6" class="sin-resultados">
                    ${escapar(error.message)}
                </td>
            </tr>
        `;
    }
}

// =========================================
// RESUMEN
// =========================================

function actualizarResumen() {
    document.getElementById("totalDonaciones").textContent =
        donaciones.length;

    document.getElementById("totalDisponibles").textContent =
        donaciones.filter(d => d.estado === "Disponible").length;

    document.getElementById("totalEntregadas").textContent =
        donaciones.filter(d => d.estado === "Entregada").length;
}

// =========================================
// RENDERIZAR TABLA
// =========================================

function renderizarDonaciones() {
    const termino = buscar.value.trim().toLocaleLowerCase("es");

    const resultados = donaciones.filter(d => {
        const coincideTexto = [
            d.titulo,
            d.nombreCategoria,
            d.nombreDonante
        ].some(valor =>
            String(valor ?? "")
                .toLocaleLowerCase("es")
                .includes(termino)
        );

        const coincideEstado =
            !filtroEstado.value ||
            d.estado === filtroEstado.value;

        return coincideTexto && coincideEstado;
    });

    tabla.innerHTML = resultados.length
        ? resultados.map(d => `
            <tr>
                <td>
                    <div class="nombre-registro">
                        <div class="registro-icono" aria-hidden="true">♡</div>
                        <div>
                            <strong>${escapar(d.titulo)}</strong>
                            <small>ID: ${d.idDonacion}</small>
                        </div>
                    </div>
                </td>

                <td>${escapar(d.nombreCategoria || "Sin categoría")}</td>

                <td>${escapar(d.nombreDonante || "Sin donante")}</td>

                <td>${formatoFecha(d.fechaPublicacion)}</td>

                <td>
                    <span class="estado ${claseEstado(d.estado)}">
                        ${escapar(d.estado)}
                    </span>
                </td>

                <td>
                    <div class="acciones">
                        <button class="btn-accion"
                            data-accion="ver"
                            data-id="${d.idDonacion}"
                            aria-label="Ver detalles"
                            title="Ver detalles">◉</button>

                        <button class="btn-accion"
                            data-accion="editar"
                            data-id="${d.idDonacion}"
                            aria-label="Editar"
                            title="Editar">✎</button>

                        <button class="btn-accion eliminar"
                            data-accion="eliminar"
                            data-id="${d.idDonacion}"
                            aria-label="Eliminar"
                            title="Eliminar">×</button>
                    </div>
                </td>
            </tr>
        `).join("")
        : `
            <tr>
                <td colspan="6" class="sin-resultados">
                    No se encontraron donaciones.
                </td>
            </tr>
        `;

    document.getElementById("textoResultados").textContent =
        `Mostrando ${resultados.length} de ${donaciones.length} registros`;

    actualizarResumen();
}

// =========================================
// LIMPIAR FORMULARIO
// =========================================

function limpiarFormulario() {
    formulario.reset();

    document.getElementById("donacionId").value = "";
    document.getElementById("fechaDonacion").value = obtenerFechaLocal();
    document.getElementById("tituloModal").textContent = "Nueva donación";

    mensaje.textContent = "";
    mensaje.style.color = "";
}

// =========================================
// NUEVA DONACIÓN
// =========================================

function abrirNueva() {
    limpiarFormulario();

    modal.showModal();
}

// =========================================
// EDITAR DONACIÓN
// =========================================

function editarDonacion(id) {
    const d = donaciones.find(item => item.idDonacion === id);

    if (!d) return;

    limpiarFormulario();

    document.getElementById("tituloModal").textContent =
        "Editar donación";

    document.getElementById("donacionId").value =
        d.idDonacion;

    document.getElementById("nombreDonacion").value =
        d.titulo;

    selectCategoria.value =
        d.idCategoria ?? "";

    selectDonante.value =
        d.idUsuario ?? "";

    document.getElementById("fechaDonacion").value =
        d.fechaPublicacion
            ? String(d.fechaPublicacion).slice(0, 10)
            : "";

    document.getElementById("descripcionDonacion").value =
        d.descripcion ?? "";

    document.getElementById("estadoDonacion").value =
        d.estado ?? "Disponible";

    modal.showModal();
}

// =========================================
// VER DETALLES
// =========================================

function verDetalles(id) {
    const d = donaciones.find(item => item.idDonacion === id);

    if (!d) return;

    document.getElementById("detalleNombre").textContent =
        d.titulo;

    const campos = [
        ["ID", d.idDonacion],
        ["Categoría", d.nombreCategoria],
        ["Donante", d.nombreDonante],
        ["Fecha", formatoFecha(d.fechaPublicacion)],
        ["Estado", d.estado],
        ["Descripción", d.descripcion || "Sin descripción"]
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

// =========================================
// ELIMINAR DONACIÓN
// =========================================

async function eliminarDonacion(id) {
    const donacion = donaciones.find(d => d.idDonacion === id);

    if (!donacion) return;

    if (!confirm(`¿Deseas eliminar "${donacion.titulo}"?`))
        return;

    try {
        await solicitarAPI(`${API.donaciones}/${id}`, {
            method: "DELETE"
        });

        await cargarDonaciones();

    } catch (error) {
        console.error("Error al eliminar:", error);

        alert(`No se pudo eliminar la donación:\n${error.message}`);
    }
}

// =========================================
// GUARDAR NUEVA DONACIÓN O ACTUALIZAR
// =========================================

formulario.addEventListener("submit", async evento => {
    evento.preventDefault();

    if (!formulario.reportValidity()) return;

    const id = document.getElementById("donacionId").value;

    const registro = {
        titulo: document.getElementById("nombreDonacion").value.trim(),

        idCategoria: Number(selectCategoria.value),

        idUsuario: Number(selectDonante.value),

        fechaPublicacion:
            document.getElementById("fechaDonacion").value,

        descripcion:
            document.getElementById("descripcionDonacion").value.trim(),

        estado:
            document.getElementById("estadoDonacion").value
    };

    if (!registro.titulo ||
        !registro.idCategoria ||
        !registro.idUsuario) {

        mensaje.style.color = "#c0392b";
        mensaje.textContent =
            "Completa todos los campos obligatorios.";

        return;
    }

    const botonGuardar = formulario.querySelector(
        'button[type="submit"]'
    );

    botonGuardar.disabled = true;
    botonGuardar.textContent = "Guardando...";

    try {
        if (id) {
            await solicitarAPI(`${API.donaciones}/${id}`, {
                method: "PUT",
                body: JSON.stringify(registro)
            });
        } else {
            await solicitarAPI(API.donaciones, {
                method: "POST",
                body: JSON.stringify(registro)
            });
        }

        modal.close();

        limpiarFormulario();

        await cargarDonaciones();

    } catch (error) {
        console.error("Error al guardar:", error);

        mensaje.style.color = "#c0392b";
        mensaje.textContent = error.message;

    } finally {
        botonGuardar.disabled = false;
        botonGuardar.textContent = "Guardar donación";
    }
});

// =========================================
// EVENTOS DE INTERFAZ
// =========================================

document.getElementById("btnNueva")
    .addEventListener("click", abrirNueva);

document.getElementById("btnCerrar")
    .addEventListener("click", () => modal.close());

document.getElementById("btnCancelar")
    .addEventListener("click", () => modal.close());

document.getElementById("btnCerrarDetalle")
    .addEventListener("click", () => modalDetalles.close());

buscar.addEventListener("input", renderizarDonaciones);

filtroEstado.addEventListener("change", renderizarDonaciones);

document.getElementById("btnLimpiarFiltros")
    .addEventListener("click", () => {
        buscar.value = "";
        filtroEstado.value = "";

        renderizarDonaciones();
    });

tabla.addEventListener("click", evento => {
    const boton = evento.target.closest("button[data-accion]");

    if (!boton) return;

    const id = Number(boton.dataset.id);
    const accion = boton.dataset.accion;

    if (accion === "ver") verDetalles(id);

    if (accion === "editar") editarDonacion(id);

    if (accion === "eliminar") eliminarDonacion(id);
});

// =========================================
// INICIALIZAR APLICACIÓN
// =========================================

async function inicializar() {
    try {
        await Promise.all([
            cargarCategorias(),
            cargarDonantes()
        ]);

        await cargarDonaciones();

    } catch (error) {
        console.error("Error al inicializar:", error);

        tabla.innerHTML = `
            <tr>
                <td colspan="6" class="sin-resultados">
                    No se pudieron cargar los datos:
                    ${escapar(error.message)}
                </td>
            </tr>
        `;
    }
}

inicializar();
