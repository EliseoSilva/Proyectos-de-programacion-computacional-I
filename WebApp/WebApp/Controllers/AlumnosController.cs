using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp.Models;

namespace WebApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AlumnosController : ControllerBase
{
    private readonly MyDbContext _context;

    public AlumnosController(MyDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Alumno>>> GetAlumnos()
    {
        return await _context.Alumnos.AsNoTracking().ToListAsync();
    }

    [HttpGet("buscar")]
    public async Task<ActionResult<IEnumerable<Alumno>>> BuscarAlumno([FromQuery] AlumnoBusquedaParametros parametros)
    {
        var consulta = _context.Alumnos.AsNoTracking();
        var buscar = parametros.buscar?.Trim();

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            consulta = consulta.Where(alumno =>
                alumno.nombre.Contains(buscar) || alumno.codigo.Contains(buscar));
        }

        return await consulta.ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Alumno>> GetAlumno(int id)
    {
        var alumno = await _context.Alumnos.AsNoTracking().FirstOrDefaultAsync(a => a.idAlumno == id);
        if (alumno is null)
        {
            return NotFound();
        }

        return Ok(alumno);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<Alumno>> PutAlumno(int id, Alumno alumno)
    {
        if (id != alumno.idAlumno)
        {
            return BadRequest();
        }

        var existente = await _context.Alumnos.FindAsync(id);
        if (existente is null)
        {
            return NotFound();
        }

        existente.codigo = alumno.codigo;
        existente.nombre = alumno.nombre;
        existente.direccion = alumno.direccion;
        existente.telefono = alumno.telefono;
        existente.email = alumno.email;

        await _context.SaveChangesAsync();
        return Ok(existente);
    }

    [HttpPost]
    public async Task<ActionResult<Alumno>> PostAlumno(Alumno alumno)
    {
        _context.Alumnos.Add(alumno);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAlumno), new { id = alumno.idAlumno }, alumno);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAlumno(int id)
    {
        var alumno = await _context.Alumnos.FindAsync(id);
        if (alumno is null)
        {
            return NotFound();
        }

        var matriculas = await _context.Matriculas.Where(m => m.idAlumno == id).ToListAsync();
        _context.Matriculas.RemoveRange(matriculas);
        _context.Alumnos.Remove(alumno);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
