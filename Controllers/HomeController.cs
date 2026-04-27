using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParcialProgramacionIsleño.Data;
using ParcialProgramacionIsleño.Models;
using System.Diagnostics;

namespace ParcialProgramacionIsleño.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            List<Productos> producto = new List<Productos>();
            using (var _context = new AppDBContext())
            {
                producto = _context.Productos.Include(p => p.Categoria).Where(p => p.favorito == true).ToList();
            }
                return View(producto);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
