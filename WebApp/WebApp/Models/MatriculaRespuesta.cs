namespace WebApp.Models;

public class MatriculaRespuesta
{
    public int idMatricula { get; set; }
    public int idAlumno { get; set; }
    public int idPeriodo { get; set; }
    public DateTime fecha { get; set; }
    public AlumnoMatriculaRespuesta? alumno { get; set; }
    public PeriodoMatriculaRespuesta? periodo { get; set; }
}

public class AlumnoMatriculaRespuesta
{
    public int idAlumno { get; set; }
    public string codigo { get; set; } = string.Empty;
    public string nombre { get; set; } = string.Empty;
    public string direccion { get; set; } = string.Empty;
    public string telefono { get; set; } = string.Empty;
    public string email { get; set; } = string.Empty;
}

public class PeriodoMatriculaRespuesta
{
    public int idPeriodo { get; set; }
    public DateTime fecha { get; set; }
    public string periodo { get; set; } = string.Empty;
}
