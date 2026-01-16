using LiquidaciondeSueldos.Data;
using LiquidaciondeSueldos.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LiquidaciondeSueldos.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class NovedadesController : ControllerBase
    {
        private readonly LiquidacionesContext _context;
        private readonly ILogger<NovedadesController> _logger;

        public NovedadesController(LiquidacionesContext context, ILogger<NovedadesController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/Novedades/GetAll
        [HttpGet("GetAll")]
        public async Task<ActionResult<IEnumerable<Novedad>>> GetAll()
        {
            return await _context.Novedades
                .Include(n => n.Empleado)
                .OrderByDescending(n => n.Periodo)
                .ThenBy(n => n.EmpleadoId)
                .ToListAsync();
        }

        // GET: api/Novedades/Get/5
        [HttpGet("Get/{id}")]
        public async Task<ActionResult<Novedad>> Get(int id)
        {
            var novedad = await _context.Novedades
                .Include(n => n.Empleado)
                .FirstOrDefaultAsync(n => n.NovedadId == id);

            if (novedad == null)
            { 
                return NotFound("Novedad inexistente.");
            }
            return novedad;
        }

        // POST: api/Novedades/Insert
        [HttpPost("Insert")]
        public async Task<ActionResult<Novedad>> Insert([FromBody] NovedadDTO dto)
        {
            if (!_context.Empleados.Any(e => e.EmpleadoId == dto.EmpleadoId))
            { 
                return BadRequest("El Empleado no existe.");
            }

            var novedad = new Novedad
            {
                EmpleadoId = dto.EmpleadoId,
                Periodo = dto.Periodo,
                Tipo = dto.Tipo,
                Cantidad = dto.Cantidad,
                Importe = dto.Importe,
                Observaciones = dto.Observaciones
            };

            _context.Novedades.Add(novedad);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = novedad.NovedadId }, novedad);
        }


        // PUT: api/Novedades/Update/5
        [HttpPut("Update/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] NovedadDTO dto)
        {
            var existing = await _context.Novedades.FindAsync(id);
            if (existing == null)
            {
                return NotFound("Novedad inexistente.");
            }

            if (!_context.Empleados.Any(e => e.EmpleadoId == dto.EmpleadoId))
            {
                return BadRequest("El Empleado asociado no existe.");
            }

            if (string.IsNullOrWhiteSpace(dto.Periodo) || dto.Periodo.Length != 6)
            {
                return BadRequest("El Período debe tener formato AAAAMM.");
            } 
            
            if (string.IsNullOrWhiteSpace(dto.Tipo))
            { 
                return BadRequest("El Tipo de novedad es obligatorio.");
            }
            
            if (dto.Cantidad <= 0)
            { 
                return BadRequest("La Cantidad debe ser mayor a 0.");
            }

        existing.EmpleadoId = dto.EmpleadoId;
            existing.Periodo = dto.Periodo;
            existing.Tipo = dto.Tipo;
            existing.Cantidad = dto.Cantidad;
            existing.Importe = dto.Importe;
            existing.Observaciones = dto.Observaciones;

            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
