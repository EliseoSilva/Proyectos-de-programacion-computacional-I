
namespace Comunidad_Conecta_Formularios_Web.Models.DTOs.Donaciones
{
    public class DonacionRespuestaDto
    {
        public int IdDonacion { get; set; }

        public string Titulo { get; set; } = string.Empty;

        public int? IdCategoria { get; set; }

        public string? NombreCategoria { get; set; }

        public int? IdUsuario { get; set; }

        public string? NombreDonante { get; set; }

        public DateTime? FechaPublicacion { get; set; }

        public string Descripcion { get; set; } = string.Empty;

        public string? Estado { get; set; }
    }
}
