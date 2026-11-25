using Comunidad_Conecta_Formularios_Web.Data;
using Comunidad_Conecta_Formularios_Web.Models.EntidadesBD;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Comunidad_Conecta_Formularios_Web.Controllers
{
    [ApiController]
    [Route("api/solicitudes")]
    [Authorize(Roles = "Administrador")]
    public class SolicitudesController : ControllerBase
    {
        private readonly ComunidadConectaScaffoldContext _context;

        private static readonly HashSet<string> PrioridadesPermitidas =
            new(StringComparer.Ordinal)
            {
                "Alta",
                "Media",
                "Baja"
            };

        // Activa y Pendiente ya existen en SQL.
        // En proceso y Resuelta aparecen en el código anterior del proyecto.
        private static readonly HashSet<string> EstadosPermitidos =
            new(StringComparer.Ordinal)
            {
                "Activa",
                "Pendiente",
                "En proceso",
                "Resuelta"
            };

        public SolicitudesController(
            ComunidadConectaScaffoldContext context)
        {
            _context = context;
        }

        // GET: api/solicitudes
        [HttpGet]
        public async Task<IActionResult> ObtenerSolicitudes()
        {
            var solicitudes = await _context.SolicitudesAyuda
                .AsNoTracking()
                .Include(s => s.IdUsuarioNavigation)
                .Include(s => s.IdCategoriaNavigation)
                .Include(s => s.IdUbicacionNavigation)
                .OrderByDescending(s => s.FechaPublicacion)
                .Select(s => new SolicitudRespuestaDto
                {
                    IdSolicitud = s.IdSolicitud,
                    IdUsuario = s.IdUsuario,
                    IdCategoria = s.IdCategoria,
                    IdUbicacion = s.IdUbicacion,
                    Titulo = s.Titulo,
                    Descripcion = s.Descripcion,
                    FechaPublicacion = s.FechaPublicacion,
                    Prioridad = s.Prioridad,
                    Estado = s.Estado,

                    Solicitante = s.IdUsuarioNavigation != null
                        ? s.IdUsuarioNavigation.Nombres + " " +
                          s.IdUsuarioNavigation.Apellidos
                        : "Usuario no disponible",

                    Categoria = s.IdCategoriaNavigation != null
                        ? s.IdCategoriaNavigation.Nombre
                        : "Sin categoría",

                    Ubicacion = s.IdUbicacionNavigation != null
                        ? s.IdUbicacionNavigation.Direccion + ", " +
                          (s.IdUbicacionNavigation.Departamento ?? "")
                        : "Sin ubicación"
                })
                .ToListAsync();

            return Ok(solicitudes);
        }

        // GET: api/solicitudes/catalogos
        [HttpGet("catalogos")]
        public async Task<IActionResult> ObtenerCatalogos()
        {
            var usuarios = await _context.Usuarios
                .AsNoTracking()
                .OrderBy(u => u.Nombres)
                .ThenBy(u => u.Apellidos)
                .Select(u => new
                {
                    idUsuario = u.IdUsuario,
                    nombreCompleto = u.Nombres + " " + u.Apellidos,
                    correo = u.Correo
                })
                .ToListAsync();

            var categorias = await _context.Categorias
                .AsNoTracking()
                .Where(c => c.Estado == true)
                .OrderBy(c => c.Nombre)
                .Select(c => new
                {
                    idCategoria = c.IdCategoria,
                    nombre = c.Nombre
                })
                .ToListAsync();

            var ubicaciones = await _context.Ubicaciones
                .AsNoTracking()
                .OrderBy(u => u.Departamento)
                .ThenBy(u => u.Direccion)
                .Select(u => new
                {
                    idUbicacion = u.IdUbicacion,
                    direccion = u.Direccion,
                    departamento = u.Departamento,
                    nombre = u.Departamento == null
                        ? u.Direccion
                        : u.Direccion + ", " + u.Departamento
                })
                .ToListAsync();

            return Ok(new
            {
                usuarios,
                categorias,
                ubicaciones
            });
        }

        // GET: api/solicitudes/1
        [HttpGet("{id:int}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var solicitud = await _context.SolicitudesAyuda
                .AsNoTracking()
                .Include(s => s.IdUsuarioNavigation)
                .Include(s => s.IdCategoriaNavigation)
                .Include(s => s.IdUbicacionNavigation)
                .FirstOrDefaultAsync(s => s.IdSolicitud == id);

            if (solicitud == null)
            {
                return NotFound(new
                {
                    mensaje = "No se encontró la solicitud."
                });
            }

            return Ok(MapearRespuesta(solicitud));
        }

        // POST: api/solicitudes
        [HttpPost]
        public async Task<IActionResult> CrearSolicitud(
            [FromBody] SolicitudGuardarDto datos)
        {
            var errorReferencias =
                await ValidarReferencias(datos);

            if (errorReferencias != null)
                return BadRequest(new { mensaje = errorReferencias });

            var prioridad = datos.Prioridad.Trim();
            var estado = datos.Estado.Trim();

            var solicitud = new SolicitudesAyudum
            {
                IdUsuario = datos.IdUsuario,
                IdCategoria = datos.IdCategoria,
                IdUbicacion = datos.IdUbicacion,
                Titulo = datos.Titulo.Trim(),
                Descripcion = datos.Descripcion.Trim(),
                FechaPublicacion =
                    datos.FechaPublicacion ?? DateTime.Now,
                Prioridad = prioridad,
                Estado = estado
            };

            _context.SolicitudesAyuda.Add(solicitud);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return Conflict(new
                {
                    mensaje = "No se pudo guardar la solicitud. Verifica las relaciones y los datos enviados."
                });
            }

            await _context.Entry(solicitud)
                .Reference(s => s.IdUsuarioNavigation)
                .LoadAsync();

            await _context.Entry(solicitud)
                .Reference(s => s.IdCategoriaNavigation)
                .LoadAsync();

            await _context.Entry(solicitud)
                .Reference(s => s.IdUbicacionNavigation)
                .LoadAsync();

            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = solicitud.IdSolicitud },
                MapearRespuesta(solicitud));
        }

        // PUT: api/solicitudes/1
        [HttpPut("{id:int}")]
        public async Task<IActionResult> ActualizarSolicitud(
            int id,
            [FromBody] SolicitudGuardarDto datos)
        {
            var solicitud = await _context.SolicitudesAyuda
                .FirstOrDefaultAsync(s => s.IdSolicitud == id);

            if (solicitud == null)
            {
                return NotFound(new
                {
                    mensaje = "No se encontró la solicitud."
                });
            }

            var errorReferencias =
                await ValidarReferencias(datos);

            if (errorReferencias != null)
                return BadRequest(new { mensaje = errorReferencias });

            solicitud.IdUsuario = datos.IdUsuario;
            solicitud.IdCategoria = datos.IdCategoria;
            solicitud.IdUbicacion = datos.IdUbicacion;
            solicitud.Titulo = datos.Titulo.Trim();
            solicitud.Descripcion = datos.Descripcion.Trim();
            solicitud.FechaPublicacion =
                datos.FechaPublicacion ?? solicitud.FechaPublicacion;
            solicitud.Prioridad = datos.Prioridad.Trim();
            solicitud.Estado = datos.Estado.Trim();

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return Conflict(new
                {
                    mensaje = "No se pudieron guardar los cambios."
                });
            }

            return Ok(new
            {
                mensaje = "Solicitud actualizada correctamente."
            });
        }

        // DELETE: api/solicitudes/1
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> EliminarSolicitud(int id)
        {
            var solicitud = await _context.SolicitudesAyuda
                .FirstOrDefaultAsync(s => s.IdSolicitud == id);

            if (solicitud == null)
            {
                return NotFound(new
                {
                    mensaje = "No se encontró la solicitud."
                });
            }

            _context.SolicitudesAyuda.Remove(solicitud);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return Conflict(new
                {
                    mensaje = "No se puede eliminar esta solicitud porque tiene registros relacionados."
                });
            }

            return Ok(new
            {
                mensaje = "Solicitud eliminada correctamente."
            });
        }

        // Validaciones de relaciones y valores permitidos
        private async Task<string?> ValidarReferencias(
            SolicitudGuardarDto datos)
        {
            if (string.IsNullOrWhiteSpace(datos.Titulo))
                return "El título es obligatorio.";

            if (string.IsNullOrWhiteSpace(datos.Descripcion))
                return "La descripción es obligatoria.";

            if (datos.IdUsuario <= 0 ||
                !await _context.Usuarios.AnyAsync(
                    u => u.IdUsuario == datos.IdUsuario))
            {
                return "Selecciona un usuario válido.";
            }

            if (datos.IdCategoria <= 0 ||
                !await _context.Categorias.AnyAsync(
                    c => c.IdCategoria == datos.IdCategoria &&
                         c.Estado == true))
            {
                return "Selecciona una categoría activa.";
            }

            if (datos.IdUbicacion <= 0 ||
                !await _context.Ubicaciones.AnyAsync(
                    u => u.IdUbicacion == datos.IdUbicacion))
            {
                return "Selecciona una ubicación válida.";
            }

            if (!PrioridadesPermitidas.Contains(datos.Prioridad.Trim()))
                return "La prioridad seleccionada no es válida.";

            if (!EstadosPermitidos.Contains(datos.Estado.Trim()))
                return "El estado seleccionado no es válido.";

            return null;
        }

        private static SolicitudRespuestaDto MapearRespuesta(
            SolicitudesAyudum s)
        {
            return new SolicitudRespuestaDto
            {
                IdSolicitud = s.IdSolicitud,
                IdUsuario = s.IdUsuario,
                IdCategoria = s.IdCategoria,
                IdUbicacion = s.IdUbicacion,
                Titulo = s.Titulo,
                Descripcion = s.Descripcion,
                FechaPublicacion = s.FechaPublicacion,
                Prioridad = s.Prioridad,
                Estado = s.Estado,

                Solicitante = s.IdUsuarioNavigation != null
                    ? s.IdUsuarioNavigation.Nombres + " " +
                      s.IdUsuarioNavigation.Apellidos
                    : "Usuario no disponible",

                Categoria = s.IdCategoriaNavigation?.Nombre
                    ?? "Sin categoría",

                Ubicacion = s.IdUbicacionNavigation != null
                    ? s.IdUbicacionNavigation.Direccion + ", " +
                      (s.IdUbicacionNavigation.Departamento ?? "")
                    : "Sin ubicación"
            };
        }
    }

    public class SolicitudGuardarDto
    {
        public int IdUsuario { get; set; }

        public int IdCategoria { get; set; }

        public int IdUbicacion { get; set; }

        [System.ComponentModel.DataAnnotations.Required]
        [System.ComponentModel.DataAnnotations.StringLength(100)]
        public string Titulo { get; set; } = string.Empty;

        [System.ComponentModel.DataAnnotations.Required]
        [System.ComponentModel.DataAnnotations.StringLength(500)]
        public string Descripcion { get; set; } = string.Empty;

        public DateTime? FechaPublicacion { get; set; }

        [System.ComponentModel.DataAnnotations.Required]
        [System.ComponentModel.DataAnnotations.StringLength(20)]
        public string Prioridad { get; set; } = string.Empty;

        [System.ComponentModel.DataAnnotations.Required]
        [System.ComponentModel.DataAnnotations.StringLength(20)]
        public string Estado { get; set; } = string.Empty;
    }

    public class SolicitudRespuestaDto
    {
        public int IdSolicitud { get; set; }

        public int? IdUsuario { get; set; }

        public int? IdCategoria { get; set; }

        public int? IdUbicacion { get; set; }

        public string Titulo { get; set; } = string.Empty;

        public string Descripcion { get; set; } = string.Empty;

        public DateTime? FechaPublicacion { get; set; }

        public string? Prioridad { get; set; }

        public string? Estado { get; set; }

        public string Solicitante { get; set; } = string.Empty;

        public string Categoria { get; set; } = string.Empty;

        public string Ubicacion { get; set; } = string.Empty;
    }
}
