using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApp.Models;

[Table("matricula")]
public class Matricula
{
    [Key]
    public int idMatricula { get; set; }
    public int idAlumno { get; set; }
    public int idPeriodo { get; set; }
    public DateTime fecha { get; set; }
    [ForeignKey(nameof(idAlumno))]
    public Alumno? Alumno { get; set; }
    [ForeignKey(nameof(idPeriodo))]
    public Periodo? Periodo { get; set; }
}
