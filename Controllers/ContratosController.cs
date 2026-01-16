using LiquidaciondeSueldos.Data;
using LiquidaciondeSueldos.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LiquidaciondeSueldos.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContratosController : ControllerBase
    {
        private readonly LiquidacionesContext _context;
        private readonly ILogger<ContratosController> _logger;

        public ContratosController(LiquidacionesContext context, ILogger<ContratosController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/Contratos/GetAll
        [HttpGet("GetAll")]
        public async Task<ActionResult<IEnumerable<Contrato>>> GetAll()
        {
            return await _context.Contratos
                .Include(c => c.Empleado)
                .ToListAsync();
        }

        // GET: api/Contratos/Get/5
        [HttpGet("Get/{id}")]
        public async Task<ActionResult<Contrato>> Get(int id)
        {
            var contrato = await _context.Contratos
                .Include(c => c.Empleado)
                .FirstOrDefaultAsync(c => c.ContratoId == id);

            if (contrato == null)
            { 
                return NotFound("Contrato inexistente.");
            }
            return contrato;
        }

        // POST: api/Contratos/Insert
        [HttpPost("Insert")]
        public async Task<ActionResult<Contrato>> Insert([FromBody] ContratoDTO dto)
        {
            if (!_context.Empleados.Any(e => e.EmpleadoId == dto.EmpleadoId))
            { 
                return BadRequest("El Empleado no existe.");
            }

            var contrato = new Contrato
            {
                EmpleadoId = dto.EmpleadoId,
                FechaInicio = dto.FechaInicio,
                FechaFin = dto.FechaFin,
                TipoContrato = dto.TipoContrato,
                Categoria = dto.Categoria,
                SueldoBasico = dto.SueldoBasico,
                JornadaHoras = dto.JornadaHoras
            };

            _context.Contratos.Add(contrato);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = contrato.ContratoId }, contrato);
        }


        // PUT: api/Contratos/Update/5
        [HttpPut("Update/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ContratoDTO dto)
        {
            var existing = await _context.Contratos.FindAsync(id);
            
            if (existing == null)
            { 
                return NotFound("Contrato inexistente.");
            }

            existing.FechaInicio = dto.FechaInicio;
            existing.FechaFin = dto.FechaFin;
            existing.TipoContrato = dto.TipoContrato;
            existing.Categoria = dto.Categoria;
            existing.SueldoBasico = dto.SueldoBasico;
            existing.JornadaHoras = dto.JornadaHoras;

            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
