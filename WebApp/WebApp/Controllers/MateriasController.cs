using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp.Models;

namespace WebApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MateriasController : ControllerBase
{
    private readonly MyDbContext _context;

    public MateriasController(MyDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Materia>>> GetMaterias()
    {
        return await _context.Materias.AsNoTracking().ToListAsync();
    }

    [HttpGet("buscar")]
    public async Task<ActionResult<IEnumerable<Materia>>> BuscarMateria([FromQuery] MateriaBusquedaParametros parametros)
    {
        var consulta = _context.Materias.AsNoTracking();
        var buscar = parametros.buscar?.Trim();

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            consulta = consulta.Where(materia =>
                materia.nombre.Contains(buscar) || materia.codigo.ToString().Contains(buscar));
        }

        return await consulta.ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Materia>> GetMateria(int id)
    {
        var materia = await _context.Materias.AsNoTracking().FirstOrDefaultAsync(m => m.idMateria == id);
        if (materia is null)
        {
            return NotFound();
        }

        return Ok(materia);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<Materia>> PutMateria(int id, Materia materia)
    {
        if (id != materia.idMateria)
        {
            return BadRequest();
        }

        var existente = await _context.Materias.FindAsync(id);
        if (existente is null)
        {
            return NotFound();
        }

        existente.codigo = materia.codigo;
        existente.nombre = materia.nombre;
        existente.uv = materia.uv;

        await _context.SaveChangesAsync();
        return Ok(existente);
    }

    [HttpPost]
    public async Task<ActionResult<Materia>> PostMateria(Materia materia)
    {
        _context.Materias.Add(materia);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetMateria), new { id = materia.idMateria }, materia);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteMateria(int id)
    {
        var materia = await _context.Materias.FindAsync(id);
        if (materia is null)
        {
            return NotFound();
        }

        _context.Materias.Remove(materia);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
