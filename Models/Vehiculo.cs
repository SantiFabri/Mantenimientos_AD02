using System.ComponentModel.DataAnnotations;

namespace Mantenimientos_AD02.Models
{
    public class Vehiculo
    {
        public int Id { get; set; }

        [Required]
        [StringLength(10)]
        public string Placa { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Marca { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Modelo { get; set; } = string.Empty;

        [Range(1950, 2100)]
        public short Anio { get; set; }

        [Range(0, int.MaxValue)]
        public int Kilometraje { get; set; }
    }
}