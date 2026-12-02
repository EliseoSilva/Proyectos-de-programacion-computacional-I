using System.ComponentModel.DataAnnotations;

namespace WebApp.Models;

public class Periodo
{
    [Key]
    public int idPeriodo { get; set; }
    public DateTime fecha { get; set; }
    public string periodo { get; set; } = string.Empty;
    public ICollection<Matricula> Matriculas { get; set; } = new List<Matricula>();
}
