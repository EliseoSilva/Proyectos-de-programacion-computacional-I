using System.Data;
using Comunidad_Conecta_Formularios_Web.Data;
using Comunidad_Conecta_Formularios_Web.Models.EntidadesBD;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Comunidad_Conecta_Formularios_Web.Controllers
{
    [ApiController]
    [Route("api/ayudas")]
    [Authorize(Roles = "Administrador")]
    public class AyudasController : ControllerBase
    {
        private readonly ComunidadConectaScaffoldContext _context;

        private const string EstadoEnProceso = "En Proceso";
        private const string EstadoFinalizada = "Finalizada";
        private const string EstadoCancelada = "Cancelada";

        public AyudasController(
            ComunidadConectaScaffoldContext context)
        {
            _context = context;
        }

        // =========================================
        // GET: api/ayudas
        // Obtener todos los registros
        // =========================================

        [HttpGet]
        public async Task<IActionResult> ObtenerAyudas()
        {
            var ayudas = await _context.Ayudas
                .AsNoTracking()
                .Include(a => a.IdSolicitudNavigation)
                .Include(a => a.IdOfertaNavigation)
                .OrderByDescending(a => a.Fecha)
                .ToListAsync();

            var resultado = ayudas
                .Select(MapearRespuesta)
                .ToList();

            return Ok(resultado);
        }

        // =========================================
        // GET: api/ayudas/1
        // Obtener una ayuda específica
        // =========================================

        [HttpGet("{id:int}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var ayuda = await _context.Ayudas
                .AsNoTracking()
                .Include(a => a.IdSolicitudNavigation)
                .Include(a => a.IdOfertaNavigation)
                .FirstOrDefaultAsync(a => a.IdAyuda == id);

            if (ayuda == null)
            {
                return NotFound(new
                {
                    mensaje = "No se encontró el registro de ayuda."
                });
            }

            return Ok(MapearRespuesta(ayuda));
        }

        // =========================================
        // GET: api/ayudas/catalogos
        // Catálogos para vincular solicitudes y ofertas
        // =========================================

        [HttpGet("catalogos")]
        public async Task<IActionResult> ObtenerCatalogos()
        {
            var solicitudes = await _context.SolicitudesAyuda
                .AsNoTracking()
                .Where(s => s.Estado != "Resuelta")
                .OrderByDescending(s => s.FechaPublicacion)
                .Select(s => new
                {
                    idSolicitud = s.IdSolicitud,
                    titulo = s.Titulo,
                    estado = s.Estado
                })
                .ToListAsync();

            var ofertas = await _context.OfertasAyuda
                .AsNoTracking()
                .Where(o => o.Estado != EstadoFinalizada)
                .OrderBy(o => o.Titulo)
                .Select(o => new
                {
                    idOferta = o.IdOferta,
                    titulo = o.Titulo,
                    estado = o.Estado
                })
                .ToListAsync();

            return Ok(new
            {
                solicitudes,
                ofertas
            });
        }

        // =========================================
        // POST: api/ayudas
        // Crear una relación entre solicitud y oferta
        // =========================================

        [HttpPost]
        public async Task<IActionResult> CrearAyuda(
            [FromBody] AyudaCrearDto datos)
        {
            if (datos.IdSolicitud <= 0 || datos.IdOferta <= 0)
            {
                return BadRequest(new
                {
                    mensaje = "Selecciona una solicitud y una oferta válidas."
                });
            }

            await using var transaccion =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
                var solicitud = await _context.SolicitudesAyuda
                    .FirstOrDefaultAsync(
                        s => s.IdSolicitud == datos.IdSolicitud);

                if (solicitud == null)
                {
                    return NotFound(new
                    {
                        mensaje = "La solicitud seleccionada no existe."
                    });
                }

                if (EsEstado(solicitud.Estado, "Resuelta"))
                {
                    return Conflict(new
                    {
                        mensaje = "No se puede asignar ayuda a una solicitud que ya está resuelta."
                    });
                }

                var oferta = await _context.OfertasAyuda
                    .FirstOrDefaultAsync(
                        o => o.IdOferta == datos.IdOferta);

                if (oferta == null)
                {
                    return NotFound(new
                    {
                        mensaje = "La oferta seleccionada no existe."
                    });
                }

                if (EsEstado(oferta.Estado, EstadoFinalizada))
                {
                    return Conflict(new
                    {
                        mensaje = "No se puede utilizar una oferta que ya está finalizada."
                    });
                }

                // Evitar una relación activa duplicada.
                var estadosRelacion = await _context.Ayudas
                    .Where(a =>
                        a.IdSolicitud == datos.IdSolicitud &&
                        a.IdOferta == datos.IdOferta)
                    .Select(a => a.Estado)
                    .ToListAsync();

                bool relacionActivaExiste = estadosRelacion.Any(
                    estado => EsEstado(estado, EstadoEnProceso));

                if (relacionActivaExiste)
                {
                    return Conflict(new
                    {
                        mensaje = "Esta solicitud ya tiene una ayuda activa vinculada a esa oferta."
                    });
                }

                var ayuda = new Ayuda
                {
                    IdSolicitud = datos.IdSolicitud,
                    IdOferta = datos.IdOferta,
                    Fecha = DateTime.Now,
                    Estado = EstadoEnProceso
                };

                _context.Ayudas.Add(ayuda);

                // Guardar primero para insertar el registro.
                await _context.SaveChangesAsync();

                // Sincronizar el estado de la solicitud.
                await SincronizarEstadoSolicitud(solicitud);

                // Sincronizar el estado de la oferta.
                await SincronizarEstadoOferta(oferta);

                // Guardar ambos cambios.
                await _context.SaveChangesAsync();

                // Confirmar toda la operación.
                await transaccion.CommitAsync();

                await _context.Entry(ayuda)
                    .Reference(a => a.IdSolicitudNavigation)
                    .LoadAsync();

                await _context.Entry(ayuda)
                    .Reference(a => a.IdOfertaNavigation)
                    .LoadAsync();

                return CreatedAtAction(
                    nameof(ObtenerPorId),
                    new { id = ayuda.IdAyuda },
                    MapearRespuesta(ayuda));
            }
            catch (DbUpdateException)
            {
                await transaccion.RollbackAsync();

                return Conflict(new
                {
                    mensaje = "No se pudo registrar la ayuda. Se revirtieron los cambios."
                });
            }
            catch
            {
                await transaccion.RollbackAsync();
                throw;
            }
        }

        // =========================================
        // PUT: api/ayudas/1/estado
        // Finalizar o cancelar una ayuda
        // =========================================

        [HttpPut("{id:int}/estado")]
        public async Task<IActionResult> ActualizarEstado(
            int id,
            [FromBody] AyudaEstadoDto datos)
        {
            if (string.IsNullOrWhiteSpace(datos.Estado))
            {
                return BadRequest(new
                {
                    mensaje = "Debes seleccionar un estado."
                });
            }

            var nuevoEstado = datos.Estado.Trim();

            if (!EsEstado(nuevoEstado, EstadoFinalizada) &&
                !EsEstado(nuevoEstado, EstadoCancelada))
            {
                return BadRequest(new
                {
                    mensaje = "Solo se permite finalizar o cancelar una ayuda en proceso."
                });
            }

            await using var transaccion =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
                var ayuda = await _context.Ayudas
                    .FirstOrDefaultAsync(a => a.IdAyuda == id);

                if (ayuda == null)
                {
                    return NotFound(new
                    {
                        mensaje = "No se encontró el registro de ayuda."
                    });
                }

                if (!EsEstado(ayuda.Estado, EstadoEnProceso))
                {
                    return Conflict(new
                    {
                        mensaje = "Solo se pueden modificar ayudas que estén en proceso."
                    });
                }

                // Actualizar la ayuda.
                ayuda.Estado = nuevoEstado;

                await _context.SaveChangesAsync();

                // Sincronizar la solicitud.
                if (ayuda.IdSolicitud.HasValue)
                {
                    var solicitud = await _context.SolicitudesAyuda
                        .FirstOrDefaultAsync(
                            s => s.IdSolicitud == ayuda.IdSolicitud.Value);

                    if (solicitud != null)
                    {
                        await SincronizarEstadoSolicitud(solicitud);
                    }
                }

                // Sincronizar la oferta.
                OfertasAyudum? oferta = null;

                if (ayuda.IdOferta.HasValue)
                {
                    oferta = await _context.OfertasAyuda
                        .FirstOrDefaultAsync(
                            o => o.IdOferta == ayuda.IdOferta.Value);

                    if (oferta != null)
                    {
                        await SincronizarEstadoOferta(oferta);
                    }
                }

                // Guardar los estados sincronizados.
                await _context.SaveChangesAsync();

                await transaccion.CommitAsync();

                return Ok(new
                {
                    mensaje = "Estado de la ayuda actualizado correctamente.",
                    idAyuda = ayuda.IdAyuda,
                    estadoAyuda = ayuda.Estado,
                    idSolicitud = ayuda.IdSolicitud,
                    estadoSolicitud = ayuda.IdSolicitud.HasValue
                        ? await _context.SolicitudesAyuda
                            .Where(s => s.IdSolicitud == ayuda.IdSolicitud.Value)
                            .Select(s => s.Estado)
                            .FirstOrDefaultAsync()
                        : null,
                    idOferta = oferta?.IdOferta,
                    estadoOferta = oferta?.Estado
                });
            }
            catch (DbUpdateException)
            {
                await transaccion.RollbackAsync();

                return Conflict(new
                {
                    mensaje = "No se pudo actualizar el estado. Se revirtieron los cambios."
                });
            }
            catch
            {
                await transaccion.RollbackAsync();
                throw;
            }
        }

        // =========================================
        // PUT: api/ayudas/ofertas/2/finalizar
        // Cerrar una oferta definitivamente
        // =========================================

        [HttpPut("ofertas/{idOferta:int}/finalizar")]
        public async Task<IActionResult> FinalizarOferta(int idOferta)
        {
            await using var transaccion =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
                var oferta = await _context.OfertasAyuda
                    .FirstOrDefaultAsync(
                        o => o.IdOferta == idOferta);

                if (oferta == null)
                {
                    return NotFound(new
                    {
                        mensaje = "No se encontró la oferta."
                    });
                }

                var estadosAyudas = await _context.Ayudas
                    .Where(a => a.IdOferta == idOferta)
                    .Select(a => a.Estado)
                    .ToListAsync();

                bool tieneAyudasActivas = estadosAyudas.Any(
                    estado => EsEstado(estado, EstadoEnProceso));

                if (tieneAyudasActivas)
                {
                    return Conflict(new
                    {
                        mensaje = "No se puede finalizar la oferta porque tiene ayudas en proceso."
                    });
                }

                if (EsEstado(oferta.Estado, EstadoFinalizada))
                {
                    return Conflict(new
                    {
                        mensaje = "La oferta ya está finalizada."
                    });
                }

                oferta.Estado = EstadoFinalizada;

                await _context.SaveChangesAsync();

                await transaccion.CommitAsync();

                return Ok(new
                {
                    mensaje = "Oferta finalizada correctamente.",
                    idOferta = oferta.IdOferta,
                    estado = oferta.Estado
                });
            }
            catch (DbUpdateException)
            {
                await transaccion.RollbackAsync();

                return Conflict(new
                {
                    mensaje = "No se pudo finalizar la oferta."
                });
            }
            catch
            {
                await transaccion.RollbackAsync();
                throw;
            }
        }

        // =========================================
        // SINCRONIZACIÓN DE SOLICITUDES
        // =========================================

        private async Task SincronizarEstadoSolicitud(
            SolicitudesAyudum solicitud)
        {
            var estadosAyudas = await _context.Ayudas
                .Where(a => a.IdSolicitud == solicitud.IdSolicitud)
                .Select(a => a.Estado)
                .ToListAsync();

            bool tieneAyudasActivas = estadosAyudas.Any(
                estado => EsEstado(estado, EstadoEnProceso));

            bool tieneAyudasFinalizadas = estadosAyudas.Any(
                estado => EsEstado(estado, EstadoFinalizada));

            if (tieneAyudasActivas)
            {
                solicitud.Estado = "En proceso";
            }
            else if (tieneAyudasFinalizadas)
            {
                solicitud.Estado = "Resuelta";
            }
            else
            {
                // Si todas las ayudas fueron canceladas,
                // la solicitud vuelve a estar disponible.
                solicitud.Estado = "Activa";
            }
        }

        // =========================================
        // SINCRONIZACIÓN DE OFERTAS
        // =========================================

        private async Task SincronizarEstadoOferta(
            OfertasAyudum oferta)
        {
            var estadosAyudas = await _context.Ayudas
                .Where(a => a.IdOferta == oferta.IdOferta)
                .Select(a => a.Estado)
                .ToListAsync();

            bool tieneAyudasActivas = estadosAyudas.Any(
                estado => EsEstado(estado, EstadoEnProceso));

            if (tieneAyudasActivas)
            {
                oferta.Estado = "En proceso";
            }
            else if (!EsEstado(oferta.Estado, EstadoFinalizada))
            {
                // Sin ayudas activas, la oferta puede reutilizarse.
                oferta.Estado = "Disponible";
            }
        }

        // =========================================
        // COMPARACIÓN DE ESTADOS
        // =========================================

        private static bool EsEstado(
            string? actual,
            string esperado)
        {
            return string.Equals(
                actual?.Trim(),
                esperado,
                StringComparison.OrdinalIgnoreCase);
        }

        // =========================================
        // MAPEO DE RESPUESTA
        // =========================================

        private static AyudaRespuestaDto MapearRespuesta(Ayuda ayuda)
        {
            return new AyudaRespuestaDto
            {
                IdAyuda = ayuda.IdAyuda,
                IdSolicitud = ayuda.IdSolicitud,
                IdOferta = ayuda.IdOferta,
                Fecha = ayuda.Fecha,
                Estado = ayuda.Estado,

                Solicitud = ayuda.IdSolicitudNavigation?.Titulo
                    ?? "Sin solicitud",

                Oferta = ayuda.IdOfertaNavigation?.Titulo
                    ?? "Sin oferta"
            };
        }
    }

    // =========================================
    // DTO PARA CREAR UNA AYUDA
    // =========================================

    public class AyudaCrearDto
    {
        [System.ComponentModel.DataAnnotations.Range(1, int.MaxValue)]
        public int IdSolicitud { get; set; }

        [System.ComponentModel.DataAnnotations.Range(1, int.MaxValue)]
        public int IdOferta { get; set; }
    }

    // =========================================
    // DTO PARA ACTUALIZAR ESTADO
    // =========================================

    public class AyudaEstadoDto
    {
        [System.ComponentModel.DataAnnotations.Required]
        [System.ComponentModel.DataAnnotations.StringLength(20)]
        public string Estado { get; set; } = string.Empty;
    }

    // =========================================
    // DTO DE RESPUESTA
    // =========================================

    public class AyudaRespuestaDto
    {
        public int IdAyuda { get; set; }

        public int? IdSolicitud { get; set; }

        public int? IdOferta { get; set; }

        public DateTime? Fecha { get; set; }

        public string? Estado { get; set; }

        public string Solicitud { get; set; } = string.Empty;

        public string Oferta { get; set; } = string.Empty;
    }
}