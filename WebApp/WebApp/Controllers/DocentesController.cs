using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp.Models;

namespace WebApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DocentesController : ControllerBase
{
    private readonly MyDbContext _context;

    public DocentesController(MyDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Docente>>> GetDocentes()
    {
        return await _context.Docentes.AsNoTracking().ToListAsync();
    }

    [HttpGet("buscar")]
    public async Task<ActionResult<IEnumerable<Docente>>> BuscarDocente([FromQuery] DocenteBusquedaParametros parametros)
    {
        var consulta = _context.Docentes.AsNoTracking();
        var buscar = parametros.buscar?.Trim();

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            consulta = consulta.Where(docente =>
                docente.nombre.Contains(buscar) || docente.codigo.Contains(buscar));
        }

        return await consulta.ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Docente>> GetDocente(int id)
    {
        var docente = await _context.Docentes.AsNoTracking().FirstOrDefaultAsync(d => d.idDocente == id);
        if (docente is null)
        {
            return NotFound();
        }

        return Ok(docente);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<Docente>> PutDocente(int id, Docente docente)
    {
        if (id != docente.idDocente)
        {
            return BadRequest();
        }

        var existente = await _context.Docentes.FindAsync(id);
        if (existente is null)
        {
            return NotFound();
        }

        existente.codigo = docente.codigo;
        existente.nombre = docente.nombre;
        existente.direccion = docente.direccion;
        existente.telefono = docente.telefono;
        existente.email = docente.email;
        existente.escalafon = docente.escalafon;

        await _context.SaveChangesAsync();
        return Ok(existente);
    }

    [HttpPost]
    public async Task<ActionResult<Docente>> PostDocente(Docente docente)
    {
        _context.Docentes.Add(docente);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetDocente), new { id = docente.idDocente }, docente);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteDocente(int id)
    {
        var docente = await _context.Docentes.FindAsync(id);
        if (docente is null)
        {
            return NotFound();
        }

        _context.Docentes.Remove(docente);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
