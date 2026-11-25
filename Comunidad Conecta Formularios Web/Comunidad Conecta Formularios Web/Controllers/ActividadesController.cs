using Comunidad_Conecta_Formularios_Web.Data;
using Comunidad_Conecta_Formularios_Web.Models.EntidadesBD;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Comunidad_Conecta_Formularios_Web.Controllers
{
    [ApiController]
    [Route("api/actividades")]
    [Authorize(Roles = "Administrador")]
    public class ActividadesController : ControllerBase
    {
        private readonly ComunidadConectaScaffoldContext _context;

        private static readonly HashSet<string> EstadosPermitidos =
            new(StringComparer.Ordinal)
            {
                "Programada",
                "En curso",
                "Finalizada",
                "Cancelada"
            };

        public ActividadesController(
            ComunidadConectaScaffoldContext context)
        {
            _context = context;
        }

        // GET: api/actividades
        [HttpGet]
        public async Task<IActionResult> ObtenerActividades()
        {
            var actividades = await _context.Actividades
                .AsNoTracking()
                .OrderByDescending(a => a.Fecha)
                .ThenBy(a => a.Hora)
                .Select(a => new ActividadRespuestaDto
                {
                    IdActividad = a.IdActividad,
                    IdUsuario = a.IdUsuario,
                    IdUbicacion = a.IdUbicacion,
                    Titulo = a.Titulo,
                    Descripcion = a.Descripcion,
                    Fecha = a.Fecha,
                    Hora = a.Hora,
                    Cupos = a.Cupos,
                    Estado = a.Estado ?? "Programada",

                    Organizador = a.IdUsuarioNavigation != null
                        ? a.IdUsuarioNavigation.Nombres + " " +
                          a.IdUsuarioNavigation.Apellidos
                        : "Usuario no disponible",

                    Ubicacion = a.IdUbicacionNavigation != null
                        ? a.IdUbicacionNavigation.Direccion + ", " +
                          (a.IdUbicacionNavigation.Departamento ?? "")
                        : "Ubicación no disponible",

                    ParticipantesRegistrados =
                        a.ParticipantesActividads.Count(),

                    CuposDisponibles =
                        a.Cupos - a.ParticipantesActividads.Count()
                })
                .ToListAsync();

            return Ok(actividades);
        }

        // GET: api/actividades/catalogos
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

            var ubicaciones = await _context.Ubicaciones
                .AsNoTracking()
                .OrderBy(u => u.Departamento)
                .ThenBy(u => u.Direccion)
                .Select(u => new
                {
                    idUbicacion = u.IdUbicacion,
                    nombre = u.Departamento == null
                        ? u.Direccion
                        : u.Direccion + ", " + u.Departamento
                })
                .ToListAsync();

            return Ok(new
            {
                usuarios,
                ubicaciones
            });
        }

        // GET: api/actividades/1
        [HttpGet("{id:int}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var actividad = await _context.Actividades
                .AsNoTracking()
                .Include(a => a.IdUsuarioNavigation)
                .Include(a => a.IdUbicacionNavigation)
                .FirstOrDefaultAsync(a => a.IdActividad == id);

            if (actividad == null)
            {
                return NotFound(new
                {
                    mensaje = "No se encontró la actividad."
                });
            }

            var participantes = await _context.ParticipantesActividads
                .CountAsync(p => p.IdActividad == id);

            return Ok(MapearRespuesta(actividad, participantes));
        }

        // POST: api/actividades
        [HttpPost]
        public async Task<IActionResult> CrearActividad(
            [FromBody] ActividadGuardarDto datos)
        {
            var error = await ValidarDatos(datos);

            if (error != null)
                return BadRequest(new { mensaje = error });

            var actividad = new Actividade
            {
                IdUsuario = datos.IdUsuario,
                IdUbicacion = datos.IdUbicacion,
                Titulo = datos.Titulo.Trim(),
                Descripcion = datos.Descripcion.Trim(),
                Fecha = datos.Fecha!.Value,
                Hora = datos.Hora!.Value,
                Cupos = datos.Cupos,
                Estado = datos.Estado.Trim()
            };

            _context.Actividades.Add(actividad);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return Conflict(new
                {
                    mensaje = "No se pudo guardar la actividad. Verifica sus datos y relaciones."
                });
            }

            await _context.Entry(actividad)
                .Reference(a => a.IdUsuarioNavigation)
                .LoadAsync();

            await _context.Entry(actividad)
                .Reference(a => a.IdUbicacionNavigation)
                .LoadAsync();

            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = actividad.IdActividad },
                MapearRespuesta(actividad, 0));
        }

        // PUT: api/actividades/1
        [HttpPut("{id:int}")]
        public async Task<IActionResult> ActualizarActividad(
            int id,
            [FromBody] ActividadGuardarDto datos)
        {
            var actividad = await _context.Actividades
                .FirstOrDefaultAsync(a => a.IdActividad == id);

            if (actividad == null)
            {
                return NotFound(new
                {
                    mensaje = "No se encontró la actividad."
                });
            }

            var error = await ValidarDatos(datos);

            if (error != null)
                return BadRequest(new { mensaje = error });

            var participantes = await _context.ParticipantesActividads
                .CountAsync(p => p.IdActividad == id);

            if (datos.Cupos < participantes)
            {
                return BadRequest(new
                {
                    mensaje = $"No puedes establecer menos de {participantes} cupos porque ya existen {participantes} participantes registrados."
                });
            }

            actividad.IdUsuario = datos.IdUsuario;
            actividad.IdUbicacion = datos.IdUbicacion;
            actividad.Titulo = datos.Titulo.Trim();
            actividad.Descripcion = datos.Descripcion.Trim();
            actividad.Fecha = datos.Fecha!.Value;
            actividad.Hora = datos.Hora!.Value;
            actividad.Cupos = datos.Cupos;
            actividad.Estado = datos.Estado.Trim();

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return Conflict(new
                {
                    mensaje = "No se pudieron guardar los cambios de la actividad."
                });
            }

            return Ok(new
            {
                mensaje = "Actividad actualizada correctamente.",
                participantesRegistrados = participantes,
                cuposDisponibles = actividad.Cupos - participantes
            });
        }

        // DELETE: api/actividades/1
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> EliminarActividad(int id)
        {
            var actividad = await _context.Actividades
                .FirstOrDefaultAsync(a => a.IdActividad == id);

            if (actividad == null)
            {
                return NotFound(new
                {
                    mensaje = "No se encontró la actividad."
                });
            }

            var participantes = await _context.ParticipantesActividads
                .CountAsync(p => p.IdActividad == id);

            if (participantes > 0)
            {
                return Conflict(new
                {
                    mensaje = $"No se puede eliminar esta actividad porque tiene {participantes} participante(s) registrado(s)."
                });
            }

            _context.Actividades.Remove(actividad);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return Conflict(new
                {
                    mensaje = "No se puede eliminar la actividad porque tiene registros relacionados."
                });
            }

            return Ok(new
            {
                mensaje = "Actividad eliminada correctamente."
            });
        }

        // Validación de datos y relaciones
        private async Task<string?> ValidarDatos(
            ActividadGuardarDto datos)
        {
            if (string.IsNullOrWhiteSpace(datos.Titulo))
                return "El título de la actividad es obligatorio.";

            if (datos.Titulo.Trim().Length > 100)
                return "El título no puede superar los 100 caracteres.";

            if (string.IsNullOrWhiteSpace(datos.Descripcion))
                return "La descripción es obligatoria.";

            if (datos.Descripcion.Trim().Length > 500)
                return "La descripción no puede superar los 500 caracteres.";

            if (datos.IdUsuario == null ||
                !await _context.Usuarios.AnyAsync(
                    u => u.IdUsuario == datos.IdUsuario))
            {
                return "Selecciona un organizador válido.";
            }

            if (datos.IdUbicacion == null ||
                !await _context.Ubicaciones.AnyAsync(
                    u => u.IdUbicacion == datos.IdUbicacion))
            {
                return "Selecciona una ubicación válida.";
            }

            if (datos.Fecha == null)
                return "La fecha de la actividad es obligatoria.";

            if (datos.Hora == null)
                return "La hora de la actividad es obligatoria.";

            if (datos.Cupos <= 0)
                return "Los cupos deben ser mayores que cero.";

            if (string.IsNullOrWhiteSpace(datos.Estado) ||
                !EstadosPermitidos.Contains(datos.Estado.Trim()))
            {
                return "El estado seleccionado no es válido.";
            }

            return null;
        }

        // Conversión de entidad a DTO
        private static ActividadRespuestaDto MapearRespuesta(
            Actividade a,
            int participantes)
        {
            return new ActividadRespuestaDto
            {
                IdActividad = a.IdActividad,
                IdUsuario = a.IdUsuario,
                IdUbicacion = a.IdUbicacion,
                Titulo = a.Titulo,
                Descripcion = a.Descripcion,
                Fecha = a.Fecha,
                Hora = a.Hora,
                Cupos = a.Cupos,
                Estado = a.Estado ?? "Programada",

                Organizador = a.IdUsuarioNavigation != null
                    ? a.IdUsuarioNavigation.Nombres + " " +
                      a.IdUsuarioNavigation.Apellidos
                    : "Usuario no disponible",

                Ubicacion = a.IdUbicacionNavigation != null
                    ? a.IdUbicacionNavigation.Direccion + ", " +
                      (a.IdUbicacionNavigation.Departamento ?? "")
                    : "Ubicación no disponible",

                ParticipantesRegistrados = participantes,
                CuposDisponibles = a.Cupos - participantes
            };
        }
    }

    public class ActividadGuardarDto
    {
        [System.ComponentModel.DataAnnotations.Required]
        [System.ComponentModel.DataAnnotations.Range(1, int.MaxValue)]
        public int? IdUsuario { get; set; }

        [System.ComponentModel.DataAnnotations.Required]
        [System.ComponentModel.DataAnnotations.Range(1, int.MaxValue)]
        public int? IdUbicacion { get; set; }

        [System.ComponentModel.DataAnnotations.Required]
        [System.ComponentModel.DataAnnotations.StringLength(100)]
        public string Titulo { get; set; } = string.Empty;

        [System.ComponentModel.DataAnnotations.Required]
        [System.ComponentModel.DataAnnotations.StringLength(500)]
        public string Descripcion { get; set; } = string.Empty;

        [System.ComponentModel.DataAnnotations.Required]
        public DateOnly? Fecha { get; set; }

        [System.ComponentModel.DataAnnotations.Required]
        public TimeOnly? Hora { get; set; }

        [System.ComponentModel.DataAnnotations.Range(1, int.MaxValue)]
        public int Cupos { get; set; }

        [System.ComponentModel.DataAnnotations.Required]
        [System.ComponentModel.DataAnnotations.StringLength(20)]
        public string Estado { get; set; } = string.Empty;
    }

    public class ActividadRespuestaDto
    {
        public int IdActividad { get; set; }

        public int? IdUsuario { get; set; }

        public int? IdUbicacion { get; set; }

        public string Titulo { get; set; } = string.Empty;

        public string Descripcion { get; set; } = string.Empty;

        public DateOnly Fecha { get; set; }

        public TimeOnly Hora { get; set; }

        public int Cupos { get; set; }

        public string Estado { get; set; } = string.Empty;

        public string Organizador { get; set; } = string.Empty;

        public string Ubicacion { get; set; } = string.Empty;

        public int ParticipantesRegistrados { get; set; }

        public int CuposDisponibles { get; set; }
    }
}