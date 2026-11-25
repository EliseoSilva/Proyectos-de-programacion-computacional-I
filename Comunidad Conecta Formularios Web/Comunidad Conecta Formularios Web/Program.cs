using System.IO;
using Microsoft.AspNetCore.Authentication.Cookies;
using Comunidad_Conecta_Formularios_Web.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Controladores de la API
builder.Services.AddControllers();
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "ComunidadConecta.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.ExpireTimeSpan = TimeSpan.FromHours(2);
        options.SlidingExpiration = true;

        options.Events.OnRedirectToLogin = context =>
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        };

        options.Events.OnRedirectToAccessDenied = context =>
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        };
    });

// OpenAPI
builder.Services.AddOpenApi();

// Conexión con SQL Server
var connectionString = builder.Configuration
    .GetConnectionString("ComunidadConecta");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "No se encontró la cadena de conexión 'ComunidadConecta' en appsettings.json.");
}

builder.Services.AddDbContext<ComunidadConectaContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDbContext<ComunidadConectaScaffoldContext>(options =>
    options.UseSqlServer(connectionString));


var app = builder.Build();

// Configuración de solicitudes HTTP
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Evitar que el navegador almacene páginas protegidas.
app.Use(async (context, next) =>
{
    if (context.Request.Path.StartsWithSegments("/paginas"))
    {
        context.Response.OnStarting(() =>
        {
            context.Response.Headers["Cache-Control"] =
                "no-store, no-cache, must-revalidate, max-age=0";

            context.Response.Headers["Pragma"] = "no-cache";
            context.Response.Headers["Expires"] = "0";

            return Task.CompletedTask;
        });
    }

    await next();
});

app.UseAuthentication();
app.UseAuthorization();

// Servir únicamente recursos estáticos.
// Los archivos HTML deben pasar por las rutas controladas.
app.UseWhen(
    context =>
        !context.Request.Path.Value!.EndsWith(
            ".html",
            StringComparison.OrdinalIgnoreCase
        ),
    appBuilder =>
    {
        appBuilder.UseStaticFiles();
    });

// Controladores
app.MapControllers();

// Páginas HTML con autorización según el rol del usuario.
var paginasAdministrador = new HashSet<string>(
    StringComparer.OrdinalIgnoreCase)
{
"inicio.html",
"donaciones.html",
"solicitudes.html",
"ofrecer-ayuda.html",
"mascotas.html",
"usuarios.html",
"reportes.html",
"actividades.html"
};

var paginasCiudadano = new HashSet<string>(
    StringComparer.OrdinalIgnoreCase)
{
    "inicio-ciudadano.html",
    "solicitar-ayuda.html",
    "ofrecer-ayuda-ciudadano.html",
    "donaciones-ciudadano.html",
    "mascotas-ciudadano.html",
    "actividades-ciudadano.html"
};

var paginasCompartidas = new HashSet<string>(
    StringComparer.OrdinalIgnoreCase)
{
    "perfil.html"
};

app.MapGet("/paginas/{nombre}", (
    string nombre,
    IWebHostEnvironment environment,
    HttpContext context) =>
{
    // Validar que solamente se soliciten archivos HTML.
    if (Path.GetFileName(nombre) != nombre ||
        !string.Equals(
            Path.GetExtension(nombre),
            ".html",
            StringComparison.OrdinalIgnoreCase))
    {
        return Results.NotFound();
    }

    // El registro es público.
    bool esRegistro = nombre.Equals(
        "registro.html",
        StringComparison.OrdinalIgnoreCase
    );

    bool esPaginaAdministrador =
        paginasAdministrador.Contains(nombre);

    bool esPaginaCiudadano =
        paginasCiudadano.Contains(nombre);

    bool esPaginaCompartida =
        paginasCompartidas.Contains(nombre);

    // Denegar por defecto las páginas que no estén autorizadas.
    if (!esRegistro)
    {
        // Comprobar que el usuario haya iniciado sesión.
        if (context.User.Identity?.IsAuthenticated != true)
        {
            return Results.Unauthorized();
        }

        // Comprobar que la página esté en la lista permitida.
        if (!esPaginaAdministrador &&
            !esPaginaCiudadano &&
            !esPaginaCompartida)
        {
            return Results.NotFound();
        }

        // Restringir páginas administrativas.
        if (esPaginaAdministrador &&
            !context.User.IsInRole("Administrador"))
        {
            return Results.Forbid();
        }

        // Restringir el inicio del ciudadano.
        if (esPaginaCiudadano &&
            !context.User.IsInRole("Ciudadano"))
        {
            return Results.Forbid();
        }
    }

    // Obtener las rutas completas.
    var directorioPaginas = Path.GetFullPath(
        Path.Combine(environment.WebRootPath, "paginas")
    );

    var rutaArchivo = Path.GetFullPath(
        Path.Combine(directorioPaginas, nombre)
    );

    var prefijoDirectorio =
        directorioPaginas + Path.DirectorySeparatorChar;

    // Evitar salir del directorio de páginas.
    if (!rutaArchivo.StartsWith(
            prefijoDirectorio,
            StringComparison.OrdinalIgnoreCase) ||
        !File.Exists(rutaArchivo))
    {
        return Results.NotFound();
    }

    return Results.File(
        rutaArchivo,
        "text/html; charset=utf-8"
    );
});

// Página pública de inicio de sesión
app.MapGet("/", (IWebHostEnvironment environment) =>
{
    var ruta = Path.Combine(environment.WebRootPath, "index.html");
    return Results.File(ruta, "text/html");
});

app.Run();