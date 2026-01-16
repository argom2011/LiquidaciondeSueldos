using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LiquidaciondeSueldos.Models
{
    public class LiquidacionDetalle
    {
        [Key]
        public int LiquidacionDetalleId { get; set; }

        [Required]
        public int LiquidacionId { get; set; }

        [ForeignKey(nameof(LiquidacionId))]
        public Liquidacion Liquidacion { get; set; }

        [Required]
        public int ConceptoId { get; set; }

        [StringLength(10)]
        public string Codigo { get; set; }

        [StringLength(100)]
        public string Descripcion { get; set; }

        [Required, StringLength(1)]
        public string Tipo { get; set; } // H / D

        [Required]
        public decimal Cantidad { get; set; }

        [Required]
        public decimal Importe { get; set; }
    }
}
