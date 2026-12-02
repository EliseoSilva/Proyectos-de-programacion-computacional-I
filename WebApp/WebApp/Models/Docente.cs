using System.ComponentModel.DataAnnotations;

namespace WebApp.Models;

public class Docente
{
    [Key]
    public int idDocente { get; set; }

    [Required, StringLength(10)]
    public string codigo { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string nombre { get; set; } = string.Empty;

    [StringLength(150)]
    public string? direccion { get; set; }

    [StringLength(10)]
    public string? telefono { get; set; }

    [EmailAddress, StringLength(100)]
    public string? email { get; set; }

    [Required, StringLength(25)]
    public string escalafon { get; set; } = string.Empty;
}
