using System.Data;
using System.Reflection;
using System.Security.Claims;
using Comunidad_Conecta_Formularios_Web.Data;
using Comunidad_Conecta_Formularios_Web.Models.EntidadesBD;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Comunidad_Conecta_Formularios_Web.Controllers
{
    [ApiController]
    [Route("api/ciudadano/actividades")]
    [Authorize(Roles = "Ciudadano")]
    public class CiudadanoActividadesController : ControllerBase
    {
        private readonly ComunidadConectaScaffoldContext _context;

        public CiudadanoActividadesController(ComunidadConectaScaffoldContext context)
        {
            _context = context;
        }

        // Las actividades las publica el administrador. El ciudadano puede consultar
        // las programadas y gestionar su propia inscripción.
        [HttpGet]
        public async Task<IActionResult> ObtenerActividades()
        {
            if (!ObtenerIdUsuario(out int idUsuario)) return Unauthorized();

            var actividades = await _context.Actividades
                .AsNoTracking()
                .Include(a => a.IdUbicacionNavigation)
                .Include(a => a.IdUsuarioNavigation)
                .ToListAsync();

            var participaciones = await _context.ParticipantesActividads
                .AsNoTracking()
                .ToListAsync();

            var resultado = actividades
                .Select(actividad => CrearDtoActividad(actividad, participaciones, idUsuario))
                .Where(a => a.Estado.Equals("Programada", StringComparison.OrdinalIgnoreCase) ||
                            a.Estado.Equals("En curso", StringComparison.OrdinalIgnoreCase))
                .OrderBy(a => a.Fecha)
                .ThenBy(a => a.Hora)
                .ToList();

            return Ok(resultado);
        }

        [HttpPost("{id:int}/inscripcion")]
        public async Task<IActionResult> Inscribirme(int id)
        {
            if (!ObtenerIdUsuario(out int idUsuario)) return Unauthorized();

            await using var transaccion = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

            try
            {
                var actividad = await _context.Actividades
                    .AsNoTracking()
                    .FirstOrDefaultAsync(a => a.IdActividad == id);

                if (actividad == null)
                    return NotFound(new { mensaje = "La actividad no existe." });

                var estado = LeerTexto(actividad, "Estado") ?? "Programada";
                if (!estado.Equals("Programada", StringComparison.OrdinalIgnoreCase) &&
                    !estado.Equals("En curso", StringComparison.OrdinalIgnoreCase))
                {
                    return Conflict(new { mensaje = "Esta actividad ya no admite inscripciones." });
                }

                var participantes = await _context.ParticipantesActividads.ToListAsync();
                var inscritos = participantes.Where(p =>
                    ConvertirEntero(Leer(p, "IdActividad")) == id &&
                    (LeerTexto(p, "Estado") ?? "Inscrito").Equals("Inscrito", StringComparison.OrdinalIgnoreCase)).ToList();

                var participacionActual = participantes.FirstOrDefault(p =>
                    ConvertirEntero(Leer(p, "IdActividad")) == id &&
                    ConvertirEntero(Leer(p, "IdUsuario")) == idUsuario);

                if (participacionActual != null &&
                    (LeerTexto(participacionActual, "Estado") ?? "").Equals("Inscrito", StringComparison.OrdinalIgnoreCase))
                {
                    return Conflict(new { mensaje = "Ya estás inscrito en esta actividad." });
                }

                int cupos = ConvertirEntero(Leer(actividad, "Cupos")) ?? 0;
                if (cupos > 0 && inscritos.Count >= cupos)
                    return Conflict(new { mensaje = "Esta actividad ya no tiene cupos disponibles." });

                if (participacionActual == null)
                {
                    var nueva = new ParticipantesActividad();
                    Asignar(nueva, "IdActividad", id);
                    Asignar(nueva, "IdUsuario", idUsuario);
                    Asignar(nueva, "FechaRegistro", DateTime.Now);
                    Asignar(nueva, "Estado", "Inscrito");
                    _context.ParticipantesActividads.Add(nueva);
                }
                else
                {
                    Asignar(participacionActual, "Estado", "Inscrito");
                    Asignar(participacionActual, "FechaRegistro", DateTime.Now);
                }

                await _context.SaveChangesAsync();
                await transaccion.CommitAsync();

                return Ok(new { mensaje = "Tu inscripción se registró correctamente." });
            }
            catch (DbUpdateException)
            {
                await transaccion.RollbackAsync();
                return Conflict(new { mensaje = "No se pudo registrar tu inscripción. Inténtalo nuevamente." });
            }
            catch
            {
                await transaccion.RollbackAsync();
                throw;
            }
        }

        [HttpDelete("{id:int}/inscripcion")]
        public async Task<IActionResult> CancelarInscripcion(int id)
        {
            if (!ObtenerIdUsuario(out int idUsuario)) return Unauthorized();

            var participaciones = await _context.ParticipantesActividads.ToListAsync();
            var participacion = participaciones.FirstOrDefault(p =>
                ConvertirEntero(Leer(p, "IdActividad")) == id &&
                ConvertirEntero(Leer(p, "IdUsuario")) == idUsuario &&
                (LeerTexto(p, "Estado") ?? "").Equals("Inscrito", StringComparison.OrdinalIgnoreCase));

            if (participacion == null)
                return NotFound(new { mensaje = "No tienes una inscripción activa para esta actividad." });

            Asignar(participacion, "Estado", "Cancelado");
            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Tu inscripción se canceló correctamente." });
        }

        private static ActividadCiudadanaDto CrearDtoActividad(
            Actividade actividad,
            List<ParticipantesActividad> participaciones,
            int idUsuario)
        {
            int idActividad = ConvertirEntero(Leer(actividad, "IdActividad")) ?? 0;
            var inscritos = participaciones.Where(p =>
                ConvertirEntero(Leer(p, "IdActividad")) == idActividad &&
                (LeerTexto(p, "Estado") ?? "Inscrito").Equals("Inscrito", StringComparison.OrdinalIgnoreCase)).ToList();

            var miInscripcion = inscritos.Any(p => ConvertirEntero(Leer(p, "IdUsuario")) == idUsuario);
            var ubicacion = Leer(actividad, "IdUbicacionNavigation");
            var usuario = Leer(actividad, "IdUsuarioNavigation");
            var direccion = LeerTexto(ubicacion, "Direccion");
            var departamento = LeerTexto(ubicacion, "Departamento");
            var lugar = string.Join(", ", new[] { direccion, departamento }
                .Where(s => !string.IsNullOrWhiteSpace(s)));

            return new ActividadCiudadanaDto
            {
                IdActividad = idActividad,
                Titulo = LeerTexto(actividad, "Titulo") ?? "Actividad comunitaria",
                Descripcion = LeerTexto(actividad, "Descripcion") ?? string.Empty,
                Fecha = FormatearFecha(Leer(actividad, "Fecha")),
                Hora = FormatearHora(Leer(actividad, "Hora")),
                Lugar = string.IsNullOrWhiteSpace(lugar) ? "Lugar por confirmar" : lugar,
                Cupos = ConvertirEntero(Leer(actividad, "Cupos")) ?? 0,
                Inscritos = inscritos.Count,
                Estado = LeerTexto(actividad, "Estado") ?? "Programada",
                Organizador = LeerTexto(usuario, "Nombres") is string nombres
                    ? $"{nombres} {LeerTexto(usuario, "Apellidos")}".Trim()
                    : "Comunidad Conecta",
                MiInscripcion = miInscripcion
            };
        }

        private bool ObtenerIdUsuario(out int idUsuario)
        {
            var valor = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(valor, out idUsuario) && idUsuario > 0;
        }

        private static object? Leer(object? entidad, string propiedad)
        {
            return entidad?.GetType().GetProperty(propiedad, BindingFlags.Instance | BindingFlags.Public)?.GetValue(entidad);
        }

        private static string? LeerTexto(object? entidad, string propiedad)
        {
            return Convert.ToString(Leer(entidad, propiedad));
        }

        private static int? ConvertirEntero(object? valor)
        {
            if (valor == null) return null;
            return int.TryParse(Convert.ToString(valor), out int resultado) ? resultado : null;
        }

        private static void Asignar(object entidad, string propiedad, object valor)
        {
            var info = entidad.GetType().GetProperty(propiedad, BindingFlags.Instance | BindingFlags.Public);
            if (info == null || !info.CanWrite)
                throw new InvalidOperationException($"No existe la propiedad editable '{propiedad}' en {entidad.GetType().Name}.");

            var tipo = Nullable.GetUnderlyingType(info.PropertyType) ?? info.PropertyType;
            var valorConvertido = tipo.IsInstanceOfType(valor)
                ? valor
                : Convert.ChangeType(valor, tipo);
            info.SetValue(entidad, valorConvertido);
        }

        private static string FormatearFecha(object? valor)
        {
            if (valor == null) return string.Empty;
            if (valor is DateOnly fechaDateOnly) return fechaDateOnly.ToString("yyyy-MM-dd");
            if (valor is DateTime fechaDateTime) return fechaDateTime.ToString("yyyy-MM-dd");
            return Convert.ToString(valor) ?? string.Empty;
        }

        private static string FormatearHora(object? valor)
        {
            if (valor == null) return string.Empty;
            if (valor is TimeOnly horaTimeOnly) return horaTimeOnly.ToString("HH:mm");
            if (valor is TimeSpan horaTimeSpan) return horaTimeSpan.ToString(@"hh\:mm");
            if (valor is DateTime fechaHora) return fechaHora.ToString("HH:mm");
            return Convert.ToString(valor) ?? string.Empty;
        }
    }

    public class ActividadCiudadanaDto
    {
        public int IdActividad { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string Fecha { get; set; } = string.Empty;
        public string Hora { get; set; } = string.Empty;
        public string Lugar { get; set; } = string.Empty;
        public int Cupos { get; set; }
        public int Inscritos { get; set; }
        public string Estado { get; set; } = string.Empty;
        public string Organizador { get; set; } = string.Empty;
        public bool MiInscripcion { get; set; }
    }
}
