public class NovedadDTO
{
    public int EmpleadoId { get; set; }
    public string Periodo { get; set; } // AAAAMM
    public string Tipo { get; set; }
    public decimal Cantidad { get; set; }
    public decimal? Importe { get; set; }
    public string Observaciones { get; set; }
}
