using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using LiquidaciondeSueldos.Models;
using LiquidaciondeSueldos.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Collections.Generic;

namespace LiquidaciondeSueldos.Controllers
{
    public class RecibosMvcController : Controller
    {
        private readonly LiquidacionesContext _context;

        public RecibosMvcController(LiquidacionesContext context)
        {
            _context = context;
        }

        // GET: /RecibosMvc
        public IActionResult Index()
        {
            return View(new List<Liquidacion>());
        }

        // GET: /RecibosMvc/Buscar?periodo=AAAAMM
        [HttpGet]
        public async Task<IActionResult> Buscar(string periodo)
        {
            try
            {
                if (string.IsNullOrEmpty(periodo))
                {
                    ViewBag.Error = "Debe ingresar un período (AAAAMM).";
                    return View("Index", new List<Liquidacion>());
                }

                var lista = await _context.Liquidaciones
                    .Include(l => l.Empleado)
                    .Where(l => l.Periodo == periodo)
                    .OrderBy(l => l.Empleado.Apellido)
                    .ToListAsync();

                if (!lista.Any())
                {
                    ViewBag.Error = $"No existen liquidaciones para el período {periodo}.";
                }

                return View("Index", lista);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error al buscar liquidaciones: {ex.Message}";
                return View("Index", new List<Liquidacion>());
            }
        }

        // GET: /RecibosMvc/Ver/5
        [HttpGet]
        public async Task<IActionResult> Ver(int id)
        {
            try
            {
                var encabezado = await _context.Liquidaciones
                    .Include(l => l.Empleado)
                    .FirstOrDefaultAsync(l => l.LiquidacionId == id);

                if (encabezado == null)
                { 
                    return NotFound("Liquidación inexistente.");
                }

                var detalle = await _context.LiquidacionDetalle
                    .Where(d => d.LiquidacionId == id)
                    .OrderBy(d => d.Tipo)
                    .ThenBy(d => d.Codigo)
                    .ToListAsync();

                var vm = new ReciboViewModel
                {
                    Liquidacion = encabezado,
                    Detalles = detalle
                };

                return View(vm);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error al cargar el recibo: {ex.Message}");
            }
        }
    }
}
