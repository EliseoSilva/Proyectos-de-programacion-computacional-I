using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Comunidad_Conecta_Formularios_Web.Data;
using Comunidad_Conecta_Formularios_Web.Models.EntidadesBD;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Comunidad_Conecta_Formularios_Web.Controllers
{
    [ApiController]
    [Route("api/ciudadano/solicitudes")]
    [Authorize(Roles = "Ciudadano")]
    public class CiudadanoSolicitudesController : ControllerBase
    {
        private readonly ComunidadConectaScaffoldContext _context;

        public CiudadanoSolicitudesController(
            ComunidadConectaScaffoldContext context)
        {
            _context = context;
        }

        // GET: api/ciudadano/solicitudes
        // Devuelve únicamente las solicitudes del ciudadano autenticado.
        [HttpGet]
        public async Task<IActionResult> ObtenerMisSolicitudes()
        {
            if (!IntentarObtenerIdUsuario(out int idUsuario))
                return Unauthorized(new { mensaje = "No se pudo identificar tu cuenta." });

            var solicitudes = await _context.SolicitudesAyuda
                .AsNoTracking()
                .Where(s => s.IdUsuario == idUsuario)
                .OrderByDescending(s => s.FechaPublicacion)
                .Select(s => new SolicitudCiudadanaRespuestaDto
                {
                    IdSolicitud = s.IdSolicitud,
                    IdCategoria = s.IdCategoria,
                    Titulo = s.Titulo,
                    Descripcion = s.Descripcion,
                    FechaPublicacion = s.FechaPublicacion,
                    Prioridad = s.Prioridad ?? "Media",
                    Estado = s.Estado ?? "Pendiente",
                    Categoria = s.IdCategoriaNavigation != null
                        ? s.IdCategoriaNavigation.Nombre
                        : "Sin categoría"
                })
                .ToListAsync();

            return Ok(solicitudes);
        }

        // GET: api/ciudadano/solicitudes/catalogos
        // Solo expone categorías activas; no entrega usuarios ni direcciones.
        [HttpGet("catalogos")]
        public async Task<IActionResult> ObtenerCatalogos()
        {
            var categorias = await _context.Categorias
                .AsNoTracking()
                .Where(c => c.Estado == true)
                .OrderBy(c => c.Nombre)
                .Select(c => new CategoriaSolicitudDto
                {
                    IdCategoria = c.IdCategoria,
                    Nombre = c.Nombre
                })
                .ToListAsync();

            return Ok(new { categorias });
        }

        // POST: api/ciudadano/solicitudes
        [HttpPost]
        public async Task<IActionResult> CrearSolicitud(
            [FromBody] SolicitudCiudadanaGuardarDto datos)
        {
            if (!IntentarObtenerIdUsuario(out int idUsuario))
                return Unauthorized(new { mensaje = "No se pudo identificar tu cuenta." });

            var error = await ValidarDatos(datos);
            if (error != null)
                return BadRequest(new { mensaje = error });

            var usuarioExiste = await _context.Usuarios
                .AnyAsync(u => u.IdUsuario == idUsuario);

            if (!usuarioExiste)
                return Unauthorized(new { mensaje = "La cuenta autenticada ya no existe." });

            var solicitud = new SolicitudesAyudum
            {
                IdUsuario = idUsuario,
                IdCategoria = datos.IdCategoria,
                // La ubicación queda sin asignar hasta definir el uso de UBICACIONES.
                IdUbicacion = null,
                Titulo = datos.Titulo.Trim(),
                Descripcion = datos.Descripcion.Trim(),
                FechaPublicacion = DateTime.Now,
                Prioridad = "Media",
                Estado = "Pendiente"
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
                    mensaje = "No se pudo guardar la solicitud. Verifica los datos e inténtalo nuevamente."
                });
            }

            var respuesta = await ObtenerRespuestaAsync(
                solicitud.IdSolicitud,
                idUsuario);

            return StatusCode(StatusCodes.Status201Created, new
            {
                mensaje = "Tu solicitud se publicó correctamente.",
                solicitud = respuesta
            });
        }

        // PUT: api/ciudadano/solicitudes/1
        // Solo permite editar solicitudes pertenecientes al usuario autenticado.
        [HttpPut("{id:int}")]
        public async Task<IActionResult> ActualizarSolicitud(
            int id,
            [FromBody] SolicitudCiudadanaGuardarDto datos)
        {
            if (!IntentarObtenerIdUsuario(out int idUsuario))
                return Unauthorized(new { mensaje = "No se pudo identificar tu cuenta." });

            var solicitud = await _context.SolicitudesAyuda
                .FirstOrDefaultAsync(s =>
                    s.IdSolicitud == id && s.IdUsuario == idUsuario);

            if (solicitud == null)
                return NotFound(new { mensaje = "No se encontró tu solicitud." });

            var error = await ValidarDatos(datos);
            if (error != null)
                return BadRequest(new { mensaje = error });

            solicitud.IdCategoria = datos.IdCategoria;
            solicitud.Titulo = datos.Titulo.Trim();
            solicitud.Descripcion = datos.Descripcion.Trim();
            // El ciudadano no puede cambiar usuario, ubicación, fecha,
            // prioridad ni estado mediante esta operación.

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return Conflict(new { mensaje = "No se pudieron guardar los cambios." });
            }

            var respuesta = await ObtenerRespuestaAsync(id, idUsuario);

            return Ok(new
            {
                mensaje = "Tu solicitud se actualizó correctamente.",
                solicitud = respuesta
            });
        }

        // DELETE: api/ciudadano/solicitudes/1
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> EliminarSolicitud(int id)
        {
            if (!IntentarObtenerIdUsuario(out int idUsuario))
                return Unauthorized(new { mensaje = "No se pudo identificar tu cuenta." });

            var solicitud = await _context.SolicitudesAyuda
                .FirstOrDefaultAsync(s =>
                    s.IdSolicitud == id && s.IdUsuario == idUsuario);

            if (solicitud == null)
                return NotFound(new { mensaje = "No se encontró tu solicitud." });

            _context.SolicitudesAyuda.Remove(solicitud);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return Conflict(new
                {
                    mensaje = "No se puede eliminar esta solicitud porque ya tiene registros relacionados."
                });
            }

            return Ok(new { mensaje = "Tu solicitud se eliminó correctamente." });
        }

        private bool IntentarObtenerIdUsuario(out int idUsuario)
        {
            var identificador = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(identificador, out idUsuario) && idUsuario > 0;
        }

        private async Task<string?> ValidarDatos(
            SolicitudCiudadanaGuardarDto datos)
        {
            if (string.IsNullOrWhiteSpace(datos.Titulo))
                return "Escribe un título para tu solicitud.";

            if (string.IsNullOrWhiteSpace(datos.Descripcion))
                return "Describe la ayuda que necesitas.";

            if (datos.Titulo.Trim().Length > 100)
                return "El título no puede superar los 100 caracteres.";

            if (datos.Descripcion.Trim().Length > 500)
                return "La descripción no puede superar los 500 caracteres.";

            var categoriaValida = await _context.Categorias
                .AnyAsync(c =>
                    c.IdCategoria == datos.IdCategoria && c.Estado == true);

            if (!categoriaValida)
                return "Selecciona una categoría activa válida.";

            return null;
        }

        private Task<SolicitudCiudadanaRespuestaDto?> ObtenerRespuestaAsync(
            int idSolicitud,
            int idUsuario)
        {
            return _context.SolicitudesAyuda
                .AsNoTracking()
                .Where(s => s.IdSolicitud == idSolicitud && s.IdUsuario == idUsuario)
                .Select(s => new SolicitudCiudadanaRespuestaDto
                {
                    IdSolicitud = s.IdSolicitud,
                    IdCategoria = s.IdCategoria,
                    Titulo = s.Titulo,
                    Descripcion = s.Descripcion,
                    FechaPublicacion = s.FechaPublicacion,
                    Prioridad = s.Prioridad ?? "Media",
                    Estado = s.Estado ?? "Pendiente",
                    Categoria = s.IdCategoriaNavigation != null
                        ? s.IdCategoriaNavigation.Nombre
                        : "Sin categoría"
                })
                .SingleOrDefaultAsync();
        }
    }

    public class SolicitudCiudadanaGuardarDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Selecciona una categoría.")]
        public int IdCategoria { get; set; }

        [Required(ErrorMessage = "El título es obligatorio.")]
        [StringLength(100)]
        public string Titulo { get; set; } = string.Empty;

        [Required(ErrorMessage = "La descripción es obligatoria.")]
        [StringLength(500)]
        public string Descripcion { get; set; } = string.Empty;
    }

    public class SolicitudCiudadanaRespuestaDto
    {
        public int IdSolicitud { get; set; }
        public int? IdCategoria { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public DateTime? FechaPublicacion { get; set; }
        public string Prioridad { get; set; } = "Media";
        public string Estado { get; set; } = "Pendiente";
        public string Categoria { get; set; } = string.Empty;
    }

    public class CategoriaSolicitudDto
    {
        public int IdCategoria { get; set; }
        public string Nombre { get; set; } = string.Empty;
    }
}
