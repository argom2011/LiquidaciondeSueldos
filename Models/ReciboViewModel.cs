namespace LiquidaciondeSueldos.Models
{
    public class ReciboViewModel
    {
        public Liquidacion Liquidacion { get; set; }
        public List<LiquidacionDetalle> Detalles { get; set; }
    }
}
