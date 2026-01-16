using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LiquidaciondeSueldos.Models
{
    public class Recibo
    {
        [Key]
        public int ReciboId { get; set; }

        [Required]
        public int LiquidacionId { get; set; }

        [ForeignKey(nameof(LiquidacionId))]
        public Liquidacion Liquidacion { get; set; }

        [Required]
        public int ConceptoId { get; set; }

        [ForeignKey(nameof(ConceptoId))]
        public ConceptoHaber Concepto { get; set; }

        public decimal? Cantidad { get; set; }

        [Required]
        public decimal Importe { get; set; }
    }
}
