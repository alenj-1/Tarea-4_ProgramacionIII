using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pasalo.Data;
using Pasalo.Models;

namespace Pasalo.Controllers
{
    [Authorize]
    public class ArticulosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ArticulosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET
        [HttpGet]
        public IActionResult Index(string? busqueda, string? categoria, string? condicion, bool? disponible)
        {
            var consulta = _context.Articulos.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(busqueda))
            {
                busqueda = busqueda.Trim();
                consulta = consulta.Where(a => a.Nombre.ToLower().Contains(busqueda.ToLower()));
            }

            if (!string.IsNullOrWhiteSpace(categoria))
            {
                consulta = consulta.Where(a => a.Categoria == categoria);
            }

            if (!string.IsNullOrWhiteSpace(condicion))
            {
                consulta = consulta.Where(a => a.Condicion == condicion);
            }

            if (disponible.HasValue)
            {
                consulta = consulta.Where(a => a.Disponible == disponible.Value);
            }

            ViewData["Busqueda"] = busqueda;
            ViewData["Categoria"] = categoria;
            ViewData["Condicion"] = condicion;
            ViewData["Disponible"] = disponible;
            ViewData["HayDonaciones"] = _context.Articulos.Any();

            return View(consulta.ToList());
        }

        // GET
        [HttpGet]
        public IActionResult Details(int id)
        {
            var articulo = _context.Articulos.Find(id);

            if (articulo == null)
            {
                return NotFound();
            }

            return View(articulo);
        }

        // GET
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("Nombre,Categoria,Descripcion,Condicion,Ubicacion,Telefono")] Articulo articulo)
        {
            if (ModelState.IsValid)
            {
                articulo.Telefono = FormatearTelefono(articulo.Telefono);
                articulo.Disponible = true;

                _context.Articulos.Add(articulo);
                _context.SaveChanges();

                TempData["MensajeExito"] = "La donación se ha publicado correctamente.";
                return RedirectToAction(nameof(Index));
            }

            return View(articulo);
        }

        // GET
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var articulo = _context.Articulos.Find(id);

            if (articulo == null)
            {
                return NotFound();
            }

            return View(articulo);
        }

        // POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit([FromRoute] int id, [Bind("Nombre,Categoria,Descripcion,Condicion,Ubicacion,Telefono,Disponible")] Articulo articulo)
        {
            var articuloExistente = _context.Articulos.Find(id);

            if (articuloExistente == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                articuloExistente.Nombre = articulo.Nombre;
                articuloExistente.Categoria = articulo.Categoria;
                articuloExistente.Descripcion = articulo.Descripcion;
                articuloExistente.Condicion = articulo.Condicion;
                articuloExistente.Ubicacion = articulo.Ubicacion;
                articuloExistente.Telefono = FormatearTelefono(articulo.Telefono);
                articuloExistente.Disponible = articulo.Disponible;

                _context.SaveChanges();
                TempData["MensajeExito"] = "La donación se ha modificado correctamente.";

                return RedirectToAction(nameof(Index));
            }

            articulo.Id = id;
            return View(articulo);
        }

        // GET
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var articulo = _context.Articulos.Find(id);

            if (articulo == null)
            {
                return NotFound();
            }

            return View(articulo);
        }

        // POST
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed([FromRoute] int id)
        {
            var articulo = _context.Articulos.Find(id);

            if (articulo == null)
            {
                return NotFound();
            }

            _context.Articulos.Remove(articulo);
            _context.SaveChanges();

            TempData["MensajeExito"] = "La donación se ha eliminado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        private static string FormatearTelefono(string telefono)
        {
            var digitos = telefono.Replace("-", "");

            return $"{digitos[..3]}-{digitos[3..6]}-{digitos[6..]}";
        }
    }
}