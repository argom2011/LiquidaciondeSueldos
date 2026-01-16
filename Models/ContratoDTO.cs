public class ContratoDTO
{
    public int EmpleadoId { get; set; }
    public DateTime FechaInicio { get; set; }
    public DateTime? FechaFin { get; set; }
    public string TipoContrato { get; set; }
    public string Categoria { get; set; }
    public decimal SueldoBasico { get; set; }
    public int JornadaHoras { get; set; }
}
