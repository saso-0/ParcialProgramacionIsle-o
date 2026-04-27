using Microsoft.AspNetCore.Mvc;
using ParcialProgramacionIsleño.Models;
using ParcialProgramacionIsleño.Data;
using Microsoft.Identity.Client;
using Microsoft.EntityFrameworkCore;

namespace ParcialProgramacionIsleño.Controllers
{
    public class ProductosController : Controller
    {
        public IActionResult Index()
        {
            List<Productos> ListaProductos = new List<Productos>();
            using (var _context = new AppDBContext())
            {
                ListaProductos = _context.Productos.Include(p => p.Categoria).ToList();
                ViewBag.Categorias = _context.Categorias.ToList();
                ViewBag.TotalProductos = _context.Productos.Count();
                ViewBag.TotalFav = _context.Productos.Where(p => p.favorito == true).Count();
            }
            return View(ListaProductos);
        }

        public IActionResult CrearProducto()
        {
            using (var _context = new AppDBContext())
            {
                ViewBag.Categorias = _context.Categorias.ToList();
            }
            return View();
        }

        [HttpPost]
        public IActionResult CrearProducto(Productos producto)
        {
            try
            {
                using (var _context = new AppDBContext())
                {
                    _context.Add(producto);
                    _context.SaveChanges();
                }
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error al intentar cargar el producto " + ex;
                return View(producto);
            }
        }

        public IActionResult EditarProducto(int id)
        {
            Productos producto = new Productos();
            using (var _context = new AppDBContext())
            {
                producto = _context.Productos.Where(p => p.Id == id).FirstOrDefault();
                ViewBag.Categorias = _context.Categorias.ToList();
            }
            return View(producto);
        }

        [HttpPost]
        public IActionResult EditarProducto(Productos producto)
        {
            try
            {
                using ( var _context = new AppDBContext())
                {
                    _context.Update(producto);
                    _context.SaveChanges();
                }
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewBag.Error = "ERROR! " + ex;
                return View(producto);
            }
        }

        public IActionResult BorrarProducto(int id)
        {
            try
            {
                using (var _context = new AppDBContext())
                {
                    Productos producto = _context.Productos.Where(p => p.Id == id).FirstOrDefault();
                    _context.Remove(producto);
                    _context.SaveChanges();
                }
                return RedirectToAction("Index");
            }
            catch(Exception ex)
            {
                ViewBag.Error = "ERROR! " + ex;
                return RedirectToAction("Index");
            }
        }
    }
}
