using Comunidad_Conecta_Formularios_Web.Data;
using Comunidad_Conecta_Formularios_Web.Models.DTOs.Donaciones;
using Comunidad_Conecta_Formularios_Web.Models.EntidadesBD;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Comunidad_Conecta_Formularios_Web.Controllers
{
    [Authorize(Roles = "Administrador")]
    [ApiController]
    [Route("api/donaciones")]
    public class DonacionesController : ControllerBase
    {
        private readonly ComunidadConectaScaffoldContext _context;

        public DonacionesController(ComunidadConectaScaffoldContext context)
        {
            _context = context;
        }

        // GET: api/donaciones
        [HttpGet]
        public async Task<IActionResult> ObtenerDonaciones()
        {
            var donaciones = await _context.Donaciones
                .AsNoTracking()
                .Include(d => d.IdCategoriaNavigation)
                .Include(d => d.IdUsuarioNavigation)
                .OrderByDescending(d => d.FechaPublicacion)
                .Select(d => new DonacionRespuestaDto
                {
                    IdDonacion = d.IdDonacion,
                    Titulo = d.Titulo,
                    IdCategoria = d.IdCategoria,
                    NombreCategoria = d.IdCategoriaNavigation != null
                        ? d.IdCategoriaNavigation.Nombre : null,
                    IdUsuario = d.IdUsuario,
                    NombreDonante = d.IdUsuarioNavigation != null
                        ? d.IdUsuarioNavigation.Nombres + " " +
                          d.IdUsuarioNavigation.Apellidos : null,
                    FechaPublicacion = d.FechaPublicacion,
                    Descripcion = d.Descripcion,
                    Estado = d.Estado
                })
                .ToListAsync();

            return Ok(donaciones);
        }

        // GET: api/donaciones/1
        [HttpGet("{id:int}")]
        public async Task<IActionResult> ObtenerDonacion(int id)
        {
            var donacion = await _context.Donaciones
                .AsNoTracking()
                .Include(d => d.IdCategoriaNavigation)
                .Include(d => d.IdUsuarioNavigation)
                .Where(d => d.IdDonacion == id)
                .Select(d => new DonacionRespuestaDto
                {
                    IdDonacion = d.IdDonacion,
                    Titulo = d.Titulo,
                    IdCategoria = d.IdCategoria,
                    NombreCategoria = d.IdCategoriaNavigation != null
                        ? d.IdCategoriaNavigation.Nombre : null,
                    IdUsuario = d.IdUsuario,
                    NombreDonante = d.IdUsuarioNavigation != null
                        ? d.IdUsuarioNavigation.Nombres + " " +
                          d.IdUsuarioNavigation.Apellidos : null,
                    FechaPublicacion = d.FechaPublicacion,
                    Descripcion = d.Descripcion,
                    Estado = d.Estado
                })
                .FirstOrDefaultAsync();

            if (donacion == null)
                return NotFound(new { mensaje = "Donación no encontrada." });

            return Ok(donacion);
        }

        // POST: api/donaciones
        [HttpPost]
        public async Task<IActionResult> CrearDonacion(
            [FromBody] DonacionGuardarDto datos)
        {
            var validacion = await ValidarDatos(datos);

            if (validacion != null)
                return validacion;

            var donacion = new Donacione
            {
                Titulo = datos.Titulo.Trim(),
                IdCategoria = datos.IdCategoria,
                IdUsuario = datos.IdUsuario,
                IdUbicacion = null,
                FechaPublicacion = datos.FechaPublicacion ?? DateTime.Now,
                Descripcion = datos.Descripcion?.Trim() ?? string.Empty,
                Estado = datos.Estado.Trim()
            };

            _context.Donaciones.Add(donacion);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(ObtenerDonacion),
                new { id = donacion.IdDonacion },
                new
                {
                    mensaje = "Donación registrada correctamente.",
                    id = donacion.IdDonacion
                });
        }

        // PUT: api/donaciones/1
        [HttpPut("{id:int}")]
        public async Task<IActionResult> EditarDonacion(
            int id,
            [FromBody] DonacionGuardarDto datos)
        {
            var donacion = await _context.Donaciones
                .FirstOrDefaultAsync(d => d.IdDonacion == id);

            if (donacion == null)
                return NotFound(new { mensaje = "Donación no encontrada." });

            var validacion = await ValidarDatos(datos);

            if (validacion != null)
                return validacion;

            donacion.Titulo = datos.Titulo.Trim();
            donacion.IdCategoria = datos.IdCategoria;
            donacion.IdUsuario = datos.IdUsuario;
            donacion.FechaPublicacion = datos.FechaPublicacion;
            donacion.Descripcion = datos.Descripcion?.Trim() ?? string.Empty;
            donacion.Estado = datos.Estado.Trim();

            await _context.SaveChangesAsync();

            return Ok(new
            {
                mensaje = "Donación actualizada correctamente."
            });
        }

        // DELETE: api/donaciones/1
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> EliminarDonacion(int id)
        {
            var donacion = await _context.Donaciones
                .FirstOrDefaultAsync(d => d.IdDonacion == id);

            if (donacion == null)
                return NotFound(new { mensaje = "Donación no encontrada." });

            _context.Donaciones.Remove(donacion);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return Conflict(new
                {
                    mensaje = "No se puede eliminar esta donación porque tiene registros relacionados."
                });
            }

            return Ok(new
            {
                mensaje = "Donación eliminada correctamente."
            });
        }

        // Validaciones compartidas para crear y editar
        private async Task<IActionResult?> ValidarDatos(
            DonacionGuardarDto datos)
        {
            if (string.IsNullOrWhiteSpace(datos.Titulo))
                return BadRequest(new { mensaje = "El título es obligatorio." });

            if (datos.IdCategoria == null)
                return BadRequest(new { mensaje = "Debes seleccionar una categoría." });

            if (datos.IdUsuario == null)
                return BadRequest(new { mensaje = "Debes seleccionar un donante." });

            if (datos.Descripcion == null)
                return BadRequest(new { mensaje = "La descripción no puede ser nula." });

            var estadosPermitidos = new[]
            {
                "Disponible",
                "En proceso",
                "Entregada"
            };

            if (string.IsNullOrWhiteSpace(datos.Estado) ||
                !estadosPermitidos.Contains(datos.Estado.Trim()))
            {
                return BadRequest(new
                {
                    mensaje = "El estado seleccionado no es válido."
                });
            }

            bool categoriaExiste = await _context.Categorias
                .AnyAsync(c => c.IdCategoria == datos.IdCategoria &&
                               c.Estado == true);

            if (!categoriaExiste)
                return BadRequest(new { mensaje = "La categoría no existe o está inactiva." });

            bool usuarioExiste = await _context.Usuarios
                .AnyAsync(u => u.IdUsuario == datos.IdUsuario);

            if (!usuarioExiste)
                return BadRequest(new { mensaje = "El donante seleccionado no existe." });

            return null;
        }
    }
}
