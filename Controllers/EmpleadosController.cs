using LiquidaciondeSueldos.Data;
using LiquidaciondeSueldos.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Text.RegularExpressions;

namespace LiquidaciondeSueldos.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmpleadosController : Controller
    {
        private readonly LiquidacionesContext _context;
        private readonly ILogger<EmpleadosController> _logger;

        public IActionResult Index()
        {
            return View();
        }

        public EmpleadosController(LiquidacionesContext context, ILogger<EmpleadosController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/Empleados/GetAll
        [HttpGet("GetAll")]
        public async Task<ActionResult<IEnumerable<Empleado>>> GetAll()
        {
            return await _context.Empleados.ToListAsync();
        }

        // GET: api/Empleados/Get/5
        [HttpGet("Get/{id}")]
        public async Task<ActionResult<Empleado>> Get(int id)
        {
            var empleado = await _context.Empleados.FindAsync(id);
            if (empleado == null)
            { 
                return NotFound("Empleado inexistente.");
            }

            return empleado;
        }

        // POST: api/Empleados/Insert
        [HttpPost("Insert")]
        public async Task<ActionResult<Empleado>> Insert([FromBody] Empleado empleado)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(empleado.Legajo))
                {
                    return BadRequest("El Legajo es obligatorio.");
                }

                if (!Regex.IsMatch(empleado.Cuil, @"^\d{2}-\d{8}-\d{1}$"))
                {
                    return BadRequest("El CUIL no tiene formato válido (XX-XXXXXXXX-X).");
                }

                if (string.IsNullOrWhiteSpace(empleado.Nombre))
                {
                    return BadRequest("El Nombre es obligatorio.");
                }

                if (string.IsNullOrWhiteSpace(empleado.Apellido))
                {
                    return BadRequest("El Apellido es obligatorio.");
                }

                empleado.FechaAlta = DateTime.Now;
                empleado.Activo = true;

                _context.Empleados.Add(empleado);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(Get), new { id = empleado.EmpleadoId }, empleado);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al insertar empleado");
                return StatusCode(500, "Error interno al crear empleado.");
            }
        }

        // PUT: api/Empleados/Update/5
        [HttpPut("Update/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Empleado empleado)
        {
            var existing = await _context.Empleados.FindAsync(id);
            if (existing == null)
            { 
                return NotFound("Empleado inexistente.");
            }

            existing.Legajo = empleado.Legajo;
            existing.Cuil = empleado.Cuil;
            existing.Nombre = empleado.Nombre;
            existing.Apellido = empleado.Apellido;
            existing.Email = empleado.Email;
            existing.FechaNacimiento = empleado.FechaNacimiento;
            existing.FechaBaja = empleado.FechaBaja;
            existing.Activo = empleado.Activo;

            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
