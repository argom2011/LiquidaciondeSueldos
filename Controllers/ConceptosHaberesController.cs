using LiquidaciondeSueldos.Data;
using LiquidaciondeSueldos.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LiquidaciondeSueldos.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConceptosHaberesController : ControllerBase
    {
        private readonly LiquidacionesContext _context;
        private readonly ILogger<ConceptosHaberesController> _logger;

        public ConceptosHaberesController(LiquidacionesContext context, ILogger<ConceptosHaberesController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/ConceptosHaberes/GetAll
        [HttpGet("GetAll")]
        public async Task<ActionResult<IEnumerable<ConceptoHaber>>> GetAll()
        {
            return await _context.ConceptosHaberes.ToListAsync();
        }

        // GET: api/ConceptosHaberes/Get/5
        [HttpGet("Get/{id}")]
        public async Task<ActionResult<ConceptoHaber>> Get(int id)
        {
            var concepto = await _context.ConceptosHaberes.FindAsync(id);
            if (concepto == null)
            { 
                return NotFound("Concepto inexistente.");
            }
            return concepto;
        }

        // POST: api/ConceptosHaberes/Insert
        [HttpPost("Insert")]
        public async Task<ActionResult<ConceptoHaber>> Insert([FromBody] ConceptoHaber concepto)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(concepto.Codigo))
                { 
                    return BadRequest("El Código es obligatorio.");
                }
                
                if (string.IsNullOrWhiteSpace(concepto.Descripcion))
                { 
                    return BadRequest("La Descripción es obligatoria.");
                }
                
                if (concepto.Tipo != "H" && concepto.Tipo != "D")
                { 
                    return BadRequest("El Tipo debe ser 'H' (Haber) o 'D' (Descuento).");
                }
                
                if (_context.ConceptosHaberes.Any(c => c.Codigo == concepto.Codigo))
                { 
                    return BadRequest("Ya existe un concepto con ese Código.");
                }
                
                _context.ConceptosHaberes.Add(concepto);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(Get), new { id = concepto.ConceptoId }, concepto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al insertar concepto");
                return StatusCode(500, "Error interno al crear concepto.");
            }
        }

        // PUT: api/ConceptosHaberes/Update/5
        [HttpPut("Update/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ConceptoHaber concepto)
        {
            var existing = await _context.ConceptosHaberes.FindAsync(id);
            if (existing == null)
            { 
                return NotFound("Concepto inexistente.");
            }

            if (concepto.Tipo != "H" && concepto.Tipo != "D")
            {
                return BadRequest("El Tipo debe ser 'H' (Haber) o 'D' (Descuento).");
            }

            existing.Codigo = concepto.Codigo;
            existing.Descripcion = concepto.Descripcion;
            existing.Tipo = concepto.Tipo;
            existing.EsRemunerativo = concepto.EsRemunerativo;

            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
