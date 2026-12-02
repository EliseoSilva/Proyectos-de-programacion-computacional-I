var formActivo = "";
var zIndexVentana = 1000;

if (document.readyState === "loading") {
    document.addEventListener("DOMContentLoaded", inicializarWebApp);
} else {
    inicializarWebApp();
}

function inicializarWebApp() {
    const menu = document.getElementById("mnxAcademica");

    if (menu) {
        menu.addEventListener("click", event => {
            const opcion = event.target.closest("a[data-form]");
            if (!opcion || !menu.contains(opcion)) return;
            event.preventDefault();
            abrirVentana(opcion.dataset.form);
        });
    }

    document.addEventListener("click", event => {
        const botonCerrar = event.target.closest(".btn-close[data-form]");
        if (!botonCerrar) return;
        event.preventDefault();
        cerrarVentana(botonCerrar.dataset.form);
    });
}

function mostrarVentana(ventana) {
    zIndexVentana += 1;
    ventana.css("z-index", zIndexVentana).show();
}

async function abrirVentana(form) {
    if (!form) return;

    const contenedor = document.getElementById(form);
    if (!contenedor) {
        mostrarError(`No existe el contenedor de la vista ${form}.`);
        return;
    }

    if (typeof window.jQuery === "undefined") {
        mostrarError("No se pudo cargar jQuery.");
        return;
    }

    const ventana = $(contenedor);
    if (ventana.find("form").length > 0) {
        mostrarVentana(ventana);
        return;
    }

    try {
        const respuesta = await fetch(`/views/${encodeURIComponent(form)}.html`, {
            method: "GET",
            cache: "no-cache"
        });

        if (!respuesta.ok) {
            throw new Error(`No se pudo cargar ${form}.html. Estado HTTP: ${respuesta.status}.`);
        }

        const vista = await respuesta.text();
        if (!vista.trim()) {
            throw new Error(`La vista ${form}.html está vacía.`);
        }

        ventana.html(vista);
        mostrarVentana(ventana);

        if (typeof ventana.draggable === "function") {
            if (ventana.hasClass("ui-draggable")) {
                ventana.draggable("destroy");
            }
            ventana.draggable({ handle: ".card-header", containment: "window" });
        }
    } catch (error) {
        mostrarError(error.message || "No fue posible abrir la vista.");
    }
}

function cerrarVentana(form) {
    if (!form) return;
    const contenedor = document.getElementById(form);
    if (contenedor) $(contenedor).hide();
    if (form === "busqueda_alumno") formActivo = "";
}

async function obtenerDatos(buscar = "", recurso = "Alumnos") {
    const parametros = new URLSearchParams({ buscar: buscar ?? "" });
    const respuesta = await fetch(`/api/${encodeURIComponent(recurso)}/buscar?${parametros}`, {
        method: "GET",
        headers: { Accept: "application/json" }
    });

    if (!respuesta.ok) {
        const detalle = await respuesta.text();
        throw new Error(detalle || `Error al consultar ${recurso}. Estado HTTP: ${respuesta.status}.`);
    }

    const datos = await respuesta.json();
    if (!Array.isArray(datos)) {
        throw new Error(`La API de ${recurso} no devolvió una lista válida.`);
    }

    return datos;
}

function escaparHtml(valor) {
    return String(valor ?? "")
        .replaceAll("&", "&amp;")
        .replaceAll("<", "&lt;")
        .replaceAll(">", "&gt;")
        .replaceAll('"', "&quot;")
        .replaceAll("'", "&#39;");
}

function mostrarError(mensaje) {
    if (window.alertify && typeof alertify.error === "function") {
        alertify.error(mensaje);
    } else {
        window.alert(mensaje);
    }
}

function mostrarExito(mensaje) {
    if (window.alertify && typeof alertify.success === "function") {
        alertify.success(mensaje);
    } else {
        window.alert(mensaje);
    }
}
