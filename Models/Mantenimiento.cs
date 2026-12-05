using System.ComponentModel.DataAnnotations;

namespace Mantenimientos_AD02.Models
{
    public class Mantenimiento
    {
        public int Id { get; set; }

        [Required]
        public int IdVehiculo { get; set; }

        [Required]
        public int IdTipoMantenimiento { get; set; }

        [Required]
        public DateTime Fecha { get; set; }

        [Required]
        public TimeSpan Hora { get; set; }

        [Range(0, int.MaxValue)]
        public int Kilometraje { get; set; }

        [Required]
        [StringLength(30)]
        public string Estado { get; set; } = "PENDIENTE";

        [StringLength(500)]
        public string? Observaciones { get; set; }

        // Relaciones
        public Vehiculo? Vehiculo { get; set; }

        public TipoMantenimiento? TipoMantenimiento { get; set; }
    }
}