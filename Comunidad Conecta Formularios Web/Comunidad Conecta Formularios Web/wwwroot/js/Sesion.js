"use strict";

// ============================================
// CONFIGURACIÓN DEL TEMA
// ============================================

const CLAVE_TEMA = "comunidad-conecta-tema";

function obtenerTemaGuardado() {

    try {

        return localStorage.getItem(CLAVE_TEMA) === "dark"
            ? "dark"
            : "light";

    } catch (error) {

        console.warn(
            "No fue posible recuperar la preferencia del tema:",
            error
        );

        return "light";
    }
}

function guardarTema(tema) {

    try {

        localStorage.setItem(CLAVE_TEMA, tema);

    } catch (error) {

        console.warn(
            "No fue posible guardar la preferencia del tema:",
            error
        );
    }
}

// ============================================
// APLICAR TEMA
// ============================================

function aplicarTema(tema, guardar = false) {

    const temaValido = tema === "dark"
        ? "dark"
        : "light";

    document.documentElement.dataset.theme = temaValido;

    if (guardar) {
        guardarTema(temaValido);
    }

    actualizarBotonTema();
}

// ============================================
// CARGAR ESTILOS DEL TEMA
// ============================================

function cargarEstilosTema() {

    if (document.getElementById("estilosTemaGlobal")) {
        return;
    }

    const enlace = document.createElement("link");

    enlace.id = "estilosTemaGlobal";
    enlace.rel = "stylesheet";
    enlace.href = "/css/tema.css";

    document.head.appendChild(enlace);
}

// ============================================
// BOTÓN DE CAMBIO DE TEMA
// ============================================

const ICONO_LUNA = `
    <svg viewBox="0 0 24 24"
         fill="none"
         stroke="currentColor"
         stroke-width="1.8"
         stroke-linecap="round"
         stroke-linejoin="round"
         aria-hidden="true"
         focusable="false">
        <path d="M20.2 15.2A8.7 8.7 0 0 1 8.8 3.8
                 8.8 8.8 0 1 0 20.2 15.2Z"/>
    </svg>
`;

const ICONO_SOL = `
    <svg viewBox="0 0 24 24"
         fill="none"
         stroke="currentColor"
         stroke-width="1.8"
         stroke-linecap="round"
         stroke-linejoin="round"
         aria-hidden="true"
         focusable="false">
        <circle cx="12" cy="12" r="4"/>
        <path d="M12 2v2"/>
        <path d="M12 20v2"/>
        <path d="m4.93 4.93 1.42 1.42"/>
        <path d="m17.65 17.65 1.42 1.42"/>
        <path d="M2 12h2"/>
        <path d="M20 12h2"/>
        <path d="m4.93 19.07 1.42-1.42"/>
        <path d="m17.65 6.35 1.42-1.42"/>
    </svg>
`;

function actualizarBotonTema() {

    const boton = document.getElementById("btnTema");

    if (!boton) return;

    const estaOscuro =
        document.documentElement.dataset.theme === "dark";

    boton.innerHTML = estaOscuro
        ? ICONO_SOL
        : ICONO_LUNA;

    boton.title = estaOscuro
        ? "Cambiar a modo claro"
        : "Cambiar a modo oscuro";

    boton.setAttribute(
        "aria-label",
        estaOscuro
            ? "Activar modo claro"
            : "Activar modo oscuro"
    );

    boton.setAttribute(
        "aria-pressed",
        estaOscuro ? "true" : "false"
    );
}

function crearBotonTema() {

    const encabezado = document.querySelector(".barra-superior");

    if (!encabezado) return;

    if (document.getElementById("btnTema")) return;

    const boton = document.createElement("button");

    boton.type = "button";
    boton.id = "btnTema";
    boton.className = "btn-tema";

    boton.addEventListener("click", () => {

        const temaActual =
            document.documentElement.dataset.theme;

        aplicarTema(
            temaActual === "dark" ? "light" : "dark",
            true
        );
    });

    const perfil = encabezado.querySelector(".perfil");

    if (perfil) {

        encabezado.insertBefore(boton, perfil);

    } else {

        encabezado.appendChild(boton);
    }

    actualizarBotonTema();
}

// ============================================
// INICIALIZACIÓN DEL TEMA
// ============================================

aplicarTema(obtenerTemaGuardado());

cargarEstilosTema();

crearBotonTema();

// ============================================
// CIERRE DE SESIÓN
// ============================================

const btnCerrarSesion =
    document.getElementById("btnCerrarSesion");

if (btnCerrarSesion) {

    btnCerrarSesion.addEventListener("click", async evento => {

        // Evita navegar antes de cerrar la sesión.
        evento.preventDefault();

        try {

            btnCerrarSesion.style.pointerEvents = "none";
            btnCerrarSesion.style.opacity = "0.7";

            const respuesta = await fetch("/api/auth/logout", {
                method: "POST",
                credentials: "same-origin"
            });

            if (!respuesta.ok) {
                throw new Error("No se pudo cerrar la sesión.");
            }

            // Regresa al inicio de sesión después de cerrar la cookie.
            window.location.replace("/");

        } catch (error) {

            btnCerrarSesion.style.pointerEvents = "";
            btnCerrarSesion.style.opacity = "";

            alert(
                error.message ||
                "Ocurrió un error al cerrar la sesión."
            );
        }
    });
}

// ============================================
// SINCRONIZAR AVATAR EN TODA LA APLICACIÓN
// ============================================

function actualizarAvatarComunidad(
    foto,
    nombres,
    apellidos
) {

    const iniciales = (
        `${(nombres || "").trim().charAt(0)}${(apellidos || "").trim().charAt(0)}`
    ).toUpperCase() || "CC";

    const ruta = String(foto || "").trim();

    const fotoPermitida =
        /^https?:\/\//i.test(ruta) ||
        /^\/uploads\/perfiles\/[^/\\]+$/i.test(ruta);

    document.querySelectorAll(
        ".barra-superior .avatar"
    ).forEach(avatar => {

        if (!fotoPermitida) {

            avatar.replaceChildren(
                document.createTextNode(iniciales)
            );

            avatar.removeAttribute("aria-label");

            return;
        }

        const imagen = document.createElement("img");

        imagen.src = ruta;
        imagen.alt = `Fotografía de ${nombres || "usuario"}`;
        imagen.loading = "lazy";

        imagen.addEventListener("error", () => {

            avatar.replaceChildren(
                document.createTextNode(iniciales)
            );

            avatar.removeAttribute("aria-label");
        });

        avatar.replaceChildren(imagen);

        avatar.setAttribute(
            "aria-label",
            `Fotografía de ${nombres || "usuario"} ${apellidos || ""}`.trim()
        );
    });
}

// Permite que perfil.js actualice el avatar inmediatamente.
window.actualizarAvatarComunidad =
    actualizarAvatarComunidad;

// ============================================
// NAVEGACIÓN SEGÚN EL ROL DEL USUARIO
// ============================================

function configurarNavegacionPorRol(rol) {

    // El administrador conserva su menú original.
    if (String(rol || "").trim().toLowerCase() !== "ciudadano") {
        return;
    }

    const navegacion = document.querySelector(
        ".barra-lateral .navegacion"
    );

    if (!navegacion) return;

    const enlacesCiudadano = [
        {
            icono: "⌂",
            nombre: "Inicio",
            ruta: "/paginas/inicio-ciudadano.html"
        },
        {
            icono: "▤",
            nombre: "Solicitar ayuda",
            ruta: "/paginas/solicitar-ayuda.html"
        },
        {
            icono: "✚",
            nombre: "Ofrecer ayuda",
            ruta: "/paginas/ofrecer-ayuda-ciudadano.html"
        },
        {
            icono: "♡",
            nombre: "Donaciones",
            ruta: "/paginas/donaciones-ciudadano.html"
        },
        {
            icono: "♧",
            nombre: "Mascotas",
            ruta: "/paginas/mascotas-ciudadano.html"
        },
        {
            icono: "▦",
            nombre: "Actividades",
            ruta: "/paginas/actividades-ciudadano.html"
        },
        {
            icono: "♙",
            nombre: "Mi perfil",
            ruta: "/paginas/perfil.html"
        }
    ];

    // Actualizar el enlace del logotipo.
    const marca = document.querySelector(
        ".barra-lateral .marca"
    );

    if (marca) {
        marca.href = "/paginas/inicio-ciudadano.html";
    }

    // Cambiar el título del menú.
    const tituloMenu = document.querySelector(
        ".barra-lateral .menu-titulo"
    );

    if (tituloMenu) {
        tituloMenu.textContent = "MI ESPACIO";
    }

    // Reconstruir la navegación ciudadana.
    navegacion.replaceChildren();

    const rutaActual = window.location.pathname
        .toLowerCase();

    enlacesCiudadano.forEach(enlace => {

        const elemento = document.createElement("a");

        elemento.href = enlace.ruta;
        elemento.className = "enlace-menu";

        const icono = document.createElement("span");
        icono.textContent = enlace.icono;

        elemento.appendChild(icono);
        elemento.appendChild(
            document.createTextNode(" " + enlace.nombre)
        );

        if (rutaActual === enlace.ruta.toLowerCase()) {

            elemento.classList.add("activo");

            elemento.setAttribute(
                "aria-current",
                "page"
            );
        }

        navegacion.appendChild(elemento);
    });
}
// Recuperar la fotografía guardada en SQL Server.
async function sincronizarAvatarGlobal() {

    const avatares = document.querySelectorAll(
        ".barra-superior .avatar"
    );

    if (avatares.length === 0) return;

    try {

        const respuesta = await fetch("/api/perfil", {
            method: "GET",
            credentials: "same-origin",
            cache: "no-store",
            headers: {
                Accept: "application/json"
            }
        });

        if (!respuesta.ok) {
            return;
        }

        const resultado = await respuesta.json();

        if (!resultado.perfil) return;

        // Configurar navegación según el rol.
        configurarNavegacionPorRol(
            resultado.perfil.rol ?? resultado.perfil.Rol
        );

        // Sincronizar fotografía e iniciales.
        actualizarAvatarComunidad(
            resultado.perfil.foto,
            resultado.perfil.nombres,
            resultado.perfil.apellidos
        );

    } catch (error) {

        console.error(
            "No fue posible sincronizar el avatar:",
            error
        );
    }
}

sincronizarAvatarGlobal();
