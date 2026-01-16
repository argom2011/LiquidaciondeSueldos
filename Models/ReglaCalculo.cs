using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LiquidaciondeSueldos.Models
{
    public class ReglaCalculo
    {
        [Key]
        public int ReglaId { get; set; }

        [Required]
        public int ConceptoId { get; set; }

        [ForeignKey(nameof(ConceptoId))]
        public ConceptoHaber Concepto { get; set; }

        [Required, StringLength(500)]
        public string Formula { get; set; }

        [Required]
        public int Prioridad { get; set; }
    }
}
