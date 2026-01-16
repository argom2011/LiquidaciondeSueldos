using LiquidaciondeSueldos.Data;
using LiquidaciondeSueldos.Models;
using LiquidaciondeSueldos.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LiquidaciondeSueldos.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class LiquidacionesController : ControllerBase
    {
        private readonly LiquidacionesContext _context;
        private readonly ILogger<LiquidacionesController> _logger;

        public LiquidacionesController(LiquidacionesContext context,
                                        ILogger<LiquidacionesController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/Liquidaciones/GetAll
        [HttpGet("GetAll")]
        public async Task<ActionResult<IEnumerable<Liquidacion>>> GetAll()
        {
            return await _context.Liquidaciones
                .Include(l => l.Empleado)
                .OrderByDescending(l => l.FechaLiquidacion)
                .ToListAsync();
        }

        // GET: api/Liquidaciones/Get/5
        [HttpGet("Get/{id}")]
        public async Task<ActionResult<Liquidacion>> Get(int id)
        {
            var liq = await _context.Liquidaciones
                .Include(l => l.Empleado)
                .FirstOrDefaultAsync(l => l.LiquidacionId == id);

            if (liq == null)
            { 
                return NotFound("Liquidación inexistente.");
            }
            return liq;
        }

        // POST: api/Liquidaciones/Generar
        [HttpPost("Generar")]
        public async Task<IActionResult> Generar([FromBody] GenerarLiquidacionDTO dto)
        {
            try
            {
                if (!_context.Empleados.Any(e => e.EmpleadoId == dto.EmpleadoId))
                { 
                    return BadRequest("El Empleado no existe.");
                }
                
                if (string.IsNullOrWhiteSpace(dto.Periodo) || dto.Periodo.Length != 6)
                { 
                    return BadRequest("El período debe tener formato AAAAMM.");
                }

                // Evitar doble liquidación
                if (_context.Liquidaciones.Any(l =>
                        l.EmpleadoId == dto.EmpleadoId &&
                        l.Periodo == dto.Periodo))
                {
                    return BadRequest("Ya existe una liquidación para ese período.");
                }

                await _context.Database.ExecuteSqlRawAsync(
                    "EXEC SP_GenerarLiquidacion @p0, @p1",
                    dto.EmpleadoId,
                    dto.Periodo
                );

                return Ok("Liquidación generada correctamente.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al generar liquidación");
                return StatusCode(500, ex.Message);
            }
        }
    }
}
