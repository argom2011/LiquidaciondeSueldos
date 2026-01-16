using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LiquidaciondeSueldos.Models
{
    public class Liquidacion
    {
        [Key]
        public int LiquidacionId { get; set; }

        [Required]
        public int EmpleadoId { get; set; }

        [ForeignKey(nameof(EmpleadoId))]
        public Empleado Empleado { get; set; }

        [Required, StringLength(6)]
        public string Periodo { get; set; }

        [Required]
        public DateTime FechaLiquidacion { get; set; }

        [Required]
        public decimal TotalHaberes { get; set; }

        [Required]
        public decimal TotalDescuentos { get; set; }

        [Required]
        public decimal NetoCobrar { get; set; }

        [Required, StringLength(30)]
        public string Estado { get; set; }
    }
}
