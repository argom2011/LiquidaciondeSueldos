using System.Text.RegularExpressions;
using LiquidaciondeSueldos.Data;
using LiquidaciondeSueldos.Models;
using LiquidaciondeSueldos.Models.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LiquidaciondeSueldos.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReglasCalculoController : ControllerBase
    {
        private readonly LiquidacionesContext _context;
        private readonly ILogger<ReglasCalculoController> _logger;

        public ReglasCalculoController(LiquidacionesContext context, ILogger<ReglasCalculoController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/ReglasCalculo/GetAll
        [HttpGet("GetAll")]
        public async Task<ActionResult<IEnumerable<ReglaCalculo>>> GetAll()
        {
            return await _context.ReglasCalculo
                .Include(r => r.Concepto)
                .OrderBy(r => r.Prioridad)
                .ToListAsync();
        }

        // GET: api/ReglasCalculo/Get/5
        [HttpGet("Get/{id}")]
        public async Task<ActionResult<ReglaCalculo>> Get(int id)
        {
            var regla = await _context.ReglasCalculo
                .Include(r => r.Concepto)
                .FirstOrDefaultAsync(r => r.ReglaId == id);

            if (regla == null)
            { 
                return NotFound("Regla de cálculo inexistente.");
            }
            return regla;
        }

        // POST: api/ReglasCalculo/Insert
        [HttpPost("Insert")]
        public async Task<ActionResult<ReglaCalculo>> Insert([FromBody] ReglaCalculoDTO dto)
        {
            if (!_context.ConceptosHaberes.Any(c => c.ConceptoId == dto.ConceptoId))
            { 
                return BadRequest("El Concepto asociado no existe.");
            }
            
            if (string.IsNullOrWhiteSpace(dto.Formula))
            { 
                return BadRequest("La Fórmula es obligatoria.");
            }
            
            if (dto.Prioridad <= 0)
            { 
                return BadRequest("La Prioridad debe ser mayor a 0.");
            }

            var regla = new ReglaCalculo
            {
                ConceptoId = dto.ConceptoId,
                Formula = dto.Formula,
                Prioridad = dto.Prioridad
            };

            _context.ReglasCalculo.Add(regla);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = regla.ReglaId }, regla);
        }

        // PUT: api/ReglasCalculo/Update/5
        [HttpPut("Update/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ReglaCalculoDTO dto)
        {
            var existing = await _context.ReglasCalculo.FindAsync(id);
            if (existing == null)
            { 
                return NotFound("Regla de cálculo inexistente.");
            }

            if (!_context.ConceptosHaberes.Any(c => c.ConceptoId == dto.ConceptoId))
            { 
                return BadRequest("El Concepto asociado no existe.");
            }

            if (string.IsNullOrWhiteSpace(dto.Formula))
            { 
                return BadRequest("La Fórmula es obligatoria.");
            }

            if (dto.Prioridad <= 0)
            { 
                return BadRequest("La Prioridad debe ser mayor a 0.");
            }

            existing.ConceptoId = dto.ConceptoId;
            existing.Formula = dto.Formula;
            existing.Prioridad = dto.Prioridad;

            await _context.SaveChangesAsync();
            return NoContent();
        }

    }
}
