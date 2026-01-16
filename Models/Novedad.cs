using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LiquidaciondeSueldos.Models
{
    public class Novedad
    {
        [Key]
        public int NovedadId { get; set; }

        [Required]
        public int EmpleadoId { get; set; }

        [ForeignKey(nameof(EmpleadoId))]
        public Empleado Empleado { get; set; }

        [Required, StringLength(6)]
        public string Periodo { get; set; } // AAAAMM

        [Required, StringLength(50)]
        public string Tipo { get; set; }

        [Required]
        public decimal Cantidad { get; set; }

        public decimal? Importe { get; set; }

        [StringLength(250)]
        public string Observaciones { get; set; }
    }
}
