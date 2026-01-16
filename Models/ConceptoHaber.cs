using System.ComponentModel.DataAnnotations;

namespace LiquidaciondeSueldos.Models
{
    public class ConceptoHaber
    {
        [Key]
        public int ConceptoId { get; set; }

        [Required, StringLength(10)]
        public string Codigo { get; set; }

        [Required, StringLength(100)]
        public string Descripcion { get; set; }

        [Required, StringLength(1)]
        public string Tipo { get; set; } // H / D

        [Required]
        public bool EsRemunerativo { get; set; }
    }
}
