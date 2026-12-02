using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp.Models;

namespace WebApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MatriculasController : ControllerBase
{
    private readonly MyDbContext _context;

    public MatriculasController(MyDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MatriculaRespuesta>>> GetMatriculas()
    {
        return await ConsultaMatriculas().ToListAsync();
    }

    [HttpGet("buscar")]
    public async Task<ActionResult<IEnumerable<MatriculaRespuesta>>> BuscarMatricula([FromQuery] MatriculaBusquedaParametros parametros)
    {
        var consulta = _context.Matriculas.AsNoTracking();
        var buscar = parametros.buscar?.Trim();

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            if (DateTime.TryParse(buscar, out var fecha))
            {
                consulta = consulta.Where(matricula =>
                    matricula.fecha.Date == fecha.Date ||
                    (matricula.Alumno != null &&
                        (matricula.Alumno.nombre.Contains(buscar) || matricula.Alumno.codigo.Contains(buscar))) ||
                    (matricula.Periodo != null && matricula.Periodo.periodo.Contains(buscar)));
            }
            else
            {
                consulta = consulta.Where(matricula =>
                    (matricula.Alumno != null &&
                        (matricula.Alumno.nombre.Contains(buscar) || matricula.Alumno.codigo.Contains(buscar))) ||
                    (matricula.Periodo != null && matricula.Periodo.periodo.Contains(buscar)));
            }
        }

        return await consulta.Select(matricula => new MatriculaRespuesta
        {
            idMatricula = matricula.idMatricula,
            idAlumno = matricula.idAlumno,
            idPeriodo = matricula.idPeriodo,
            fecha = matricula.fecha,
            alumno = matricula.Alumno == null ? null : new AlumnoMatriculaRespuesta
            {
                idAlumno = matricula.Alumno.idAlumno,
                codigo = matricula.Alumno.codigo,
                nombre = matricula.Alumno.nombre,
                direccion = matricula.Alumno.direccion,
                telefono = matricula.Alumno.telefono,
                email = matricula.Alumno.email
            },
            periodo = matricula.Periodo == null ? null : new PeriodoMatriculaRespuesta
            {
                idPeriodo = matricula.Periodo.idPeriodo,
                fecha = matricula.Periodo.fecha,
                periodo = matricula.Periodo.periodo
            }
        }).ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<MatriculaRespuesta>> GetMatricula(int id)
    {
        var matricula = await ConsultaMatriculas().FirstOrDefaultAsync(m => m.idMatricula == id);
        return matricula is null ? NotFound() : Ok(matricula);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<MatriculaRespuesta>> PutMatricula(int id, Matricula matricula)
    {
        if (id != matricula.idMatricula)
        {
            return BadRequest();
        }

        var existente = await _context.Matriculas.FindAsync(id);
        if (existente is null)
        {
            return NotFound();
        }

        var relacionesValidas =
            await _context.Alumnos.AnyAsync(a => a.idAlumno == matricula.idAlumno) &&
            await _context.Periodos.AnyAsync(p => p.idPeriodo == matricula.idPeriodo);

        if (!relacionesValidas)
        {
            return BadRequest("El alumno o el período seleccionado no existe.");
        }

        existente.idAlumno = matricula.idAlumno;
        existente.idPeriodo = matricula.idPeriodo;
        existente.fecha = matricula.fecha;

        await _context.SaveChangesAsync();
        var actualizado = await ConsultaMatriculas().FirstAsync(m => m.idMatricula == id);
        return Ok(actualizado);
    }

    [HttpPost]
    public async Task<ActionResult<MatriculaRespuesta>> PostMatricula(Matricula matricula)
    {
        var relacionesValidas =
            await _context.Alumnos.AnyAsync(a => a.idAlumno == matricula.idAlumno) &&
            await _context.Periodos.AnyAsync(p => p.idPeriodo == matricula.idPeriodo);

        if (!relacionesValidas)
        {
            return BadRequest("El alumno o el período seleccionado no existe.");
        }

        _context.Matriculas.Add(matricula);
        await _context.SaveChangesAsync();

        var creada = await ConsultaMatriculas().FirstAsync(m => m.idMatricula == matricula.idMatricula);
        return CreatedAtAction(nameof(GetMatricula), new { id = matricula.idMatricula }, creada);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteMatricula(int id)
    {
        var matricula = await _context.Matriculas.FindAsync(id);
        if (matricula is null)
        {
            return NotFound();
        }

        _context.Matriculas.Remove(matricula);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    private IQueryable<MatriculaRespuesta> ConsultaMatriculas()
    {
        return _context.Matriculas.AsNoTracking().Select(matricula => new MatriculaRespuesta
        {
            idMatricula = matricula.idMatricula,
            idAlumno = matricula.idAlumno,
            idPeriodo = matricula.idPeriodo,
            fecha = matricula.fecha,
            alumno = matricula.Alumno == null ? null : new AlumnoMatriculaRespuesta
            {
                idAlumno = matricula.Alumno.idAlumno,
                codigo = matricula.Alumno.codigo,
                nombre = matricula.Alumno.nombre,
                direccion = matricula.Alumno.direccion,
                telefono = matricula.Alumno.telefono,
                email = matricula.Alumno.email
            },
            periodo = matricula.Periodo == null ? null : new PeriodoMatriculaRespuesta
            {
                idPeriodo = matricula.Periodo.idPeriodo,
                fecha = matricula.Periodo.fecha,
                periodo = matricula.Periodo.periodo
            }
        });
    }
}
