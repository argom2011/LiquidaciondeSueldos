namespace LiquidaciondeSueldos.Models.DTO
{
    public class ReglaCalculoDTO
    {
        public int ReglaId { get; set; }       // Para Update, opcional en Insert
        public int ConceptoId { get; set; }    // Obligatorio
        public string Formula { get; set; }    // Obligatorio
        public int Prioridad { get; set; }     // Obligatorio
    }
}
