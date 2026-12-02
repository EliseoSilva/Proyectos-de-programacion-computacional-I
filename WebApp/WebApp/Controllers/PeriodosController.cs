using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp.Models;

namespace WebApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PeriodosController : ControllerBase
{
    private readonly MyDbContext _context;

    public PeriodosController(MyDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Periodo>>> GetPeriodos()
    {
        return await _context.Periodos.AsNoTracking().ToListAsync();
    }

    [HttpGet("buscar")]
    public async Task<ActionResult<IEnumerable<Periodo>>> BuscarPeriodo([FromQuery] PeriodoBusquedaParametro parametros)
    {
        var consulta = _context.Periodos.AsNoTracking();
        var buscar = parametros.buscar?.Trim();

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            if (DateTime.TryParse(buscar, out var fecha))
            {
                consulta = consulta.Where(periodo =>
                    periodo.fecha.Date == fecha.Date || periodo.periodo.Contains(buscar));
            }
            else
            {
                consulta = consulta.Where(periodo => periodo.periodo.Contains(buscar));
            }
        }

        return await consulta.ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Periodo>> GetPeriodo(int id)
    {
        var periodo = await _context.Periodos.AsNoTracking().FirstOrDefaultAsync(p => p.idPeriodo == id);
        if (periodo is null)
        {
            return NotFound();
        }

        return Ok(periodo);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<Periodo>> PutPeriodo(int id, Periodo periodo)
    {
        if (id != periodo.idPeriodo)
        {
            return BadRequest();
        }

        var existente = await _context.Periodos.FindAsync(id);
        if (existente is null)
        {
            return NotFound();
        }

        existente.fecha = periodo.fecha;
        existente.periodo = periodo.periodo;

        await _context.SaveChangesAsync();
        return Ok(existente);
    }

    [HttpPost]
    public async Task<ActionResult<Periodo>> PostPeriodo(Periodo periodo)
    {
        _context.Periodos.Add(periodo);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetPeriodo), new { id = periodo.idPeriodo }, periodo);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeletePeriodo(int id)
    {
        var periodo = await _context.Periodos.FindAsync(id);
        if (periodo is null)
        {
            return NotFound();
        }

        var matriculas = await _context.Matriculas.Where(m => m.idPeriodo == id).ToListAsync();
        _context.Matriculas.RemoveRange(matriculas);
        _context.Periodos.Remove(periodo);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
