using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LiquidaciondeSueldos.Models
{
    public class Contrato
    {
        [Key]
        public int ContratoId { get; set; }

        [Required]
        public int EmpleadoId { get; set; }

        [ForeignKey(nameof(EmpleadoId))]
        public Empleado Empleado { get; set; }

        [Required]
        public DateTime FechaInicio { get; set; }

        public DateTime? FechaFin { get; set; }

        [Required, StringLength(50)]
        public string TipoContrato { get; set; }

        [StringLength(50)]
        public string Categoria { get; set; }

        [Required]
        public decimal SueldoBasico { get; set; }

        [Required]
        public int JornadaHoras { get; set; }
    }
}
