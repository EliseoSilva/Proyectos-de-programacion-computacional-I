
using System.ComponentModel.DataAnnotations;

namespace Comunidad_Conecta_Formularios_Web.Models.DTOs.Donaciones
{
    public class DonacionGuardarDto
    {
        [Required]
        [StringLength(100)]
        public string Titulo { get; set; } = string.Empty;

        [Required]
        public int? IdCategoria { get; set; }

        [Required]
        public int? IdUsuario { get; set; }

        public DateTime? FechaPublicacion { get; set; }

        [Required]
        [StringLength(500)]
        public string Descripcion { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Estado { get; set; } = "Disponible";
    }
}
