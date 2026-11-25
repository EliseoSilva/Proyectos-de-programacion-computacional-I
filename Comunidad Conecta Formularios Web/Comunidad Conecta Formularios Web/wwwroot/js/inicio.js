
"use strict";

// ============================================
// CONFIGURACIÓN DE INDICADORES
// ============================================

const indicadores = [
    {
        nombre: "Donaciones",
        endpoint: "/api/donaciones",
        elementoValor: "totalDonaciones",
        elementoEstado: "estadoDonaciones",
        descripcion: "Donaciones registradas"
    },
    {
        nombre: "Solicitudes",
        endpoint: "/api/solicitudes",
        elementoValor: "totalSolicitudes",
        elementoEstado: "estadoSolicitudes",
        descripcion: "Solicitudes registradas"
    },
    {
        nombre: "Reportes de mascotas",
        endpoint: "/api/mascotas",
        elementoValor: "totalMascotas",
        elementoEstado: "estadoMascotas",
        descripcion: "Reportes registrados"
    },
    {
        nombre: "Usuarios",
        endpoint: "/api/usuarios",
        elementoValor: "totalUsuarios",
        elementoEstado: "estadoUsuarios",
        descripcion: "Cuentas registradas"
    }
];

// ============================================
// CONSULTAR UNA COLECCIÓN
// ============================================

async function consultarColeccion(endpoint) {

    const respuesta = await fetch(endpoint, {
        method: "GET",
        credentials: "same-origin",
        cache: "no-store",
        headers: {
            Accept: "application/json"
        }
    });

    const contenido = await respuesta.text();

    let datos = null;

    if (contenido) {

        try {

            datos = JSON.parse(contenido);

        } catch {

            throw new Error(
                "El servidor no devolvió una respuesta JSON válida."
            );
        }
    }

    if (!respuesta.ok) {

        throw new Error(
            datos?.mensaje ||
            datos?.title ||
            `Error HTTP ${respuesta.status}`
        );
    }

    if (!Array.isArray(datos)) {

        throw new Error(
            "La API no devolvió una colección de registros."
        );
    }

    return datos.length;
}

// ============================================
// ACTUALIZAR UN INDICADOR
// ============================================

async function cargarIndicador(indicador) {

    const elementoValor = document.getElementById(
        indicador.elementoValor
    );

    const elementoEstado = document.getElementById(
        indicador.elementoEstado
    );

    if (!elementoValor || !elementoEstado) {

        console.error(
            `No se encontraron los elementos HTML de ${indicador.nombre}.`
        );

        return;
    }

    elementoEstado.textContent = "Consultando registros...";

    try {

        const total = await consultarColeccion(
            indicador.endpoint
        );

        elementoValor.textContent =
            new Intl.NumberFormat("es-SV").format(total);

        elementoEstado.textContent =
            indicador.descripcion;

        elementoValor.removeAttribute("title");

    } catch (error) {

        elementoValor.textContent = "—";

        elementoEstado.textContent = "No disponible";

        elementoValor.title = error.message;

        console.error(
            `Error al cargar ${indicador.nombre}:`,
            error
        );
    }
}

// ============================================
// CARGAR RESUMEN GENERAL
// ============================================

async function cargarResumenGeneral() {

    const resultados = await Promise.allSettled(
        indicadores.map(indicador =>
            cargarIndicador(indicador)
        )
    );

    const errores = resultados.filter(
        resultado => resultado.status === "rejected"
    );

    if (errores.length > 0) {

        console.error(
            "Se produjeron errores al cargar el resumen general:",
            errores
        );
    }
}

// ============================================
// INICIALIZACIÓN
// ============================================

function inicializarDashboard() {

    if (!document.querySelector(".estadisticas")) {
        return;
    }

    cargarResumenGeneral();
}

if (document.readyState === "loading") {

    document.addEventListener(
        "DOMContentLoaded",
        inicializarDashboard
    );

} else {

    inicializarDashboard();
}
