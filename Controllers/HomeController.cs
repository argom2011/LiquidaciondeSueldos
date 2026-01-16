using System.Diagnostics;
using LiquidaciondeSueldos.Models;
using Microsoft.AspNetCore.Mvc;

namespace LiquidaciondeSueldos.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        // Acción para la raíz del sitio
        public IActionResult Index()
        {
            // Módulo por defecto al abrir la página
            ViewData["Modulo"] = "Empleados";
            return View();
        }

        // Acción para cargar un módulo específico según el menú
        public IActionResult Modulo(string id)
        {
            ViewData["Modulo"] = id;
            return View("Index");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
