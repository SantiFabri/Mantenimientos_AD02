using System.ComponentModel.DataAnnotations;

namespace Mantenimientos_AD02.Models
{
    public class TipoMantenimiento
    {
        public int Id { get; set; }

        [Required]
        [StringLength(80)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Descripcion { get; set; }
    }
}