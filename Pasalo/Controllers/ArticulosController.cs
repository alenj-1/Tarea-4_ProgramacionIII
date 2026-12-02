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

        // Muestra el listado y aplica los filtros seleccionados
        [HttpGet]
        public IActionResult Index(string? busqueda, string? categoria, string? condicion, bool? disponible)
        {
            ViewData["Busqueda"] = busqueda;
            ViewData["Categoria"] = categoria;
            ViewData["Condicion"] = condicion;
            ViewData["Disponible"] = disponible;

            // Valida la longitud del término de búsqueda
            if (busqueda != null && busqueda.Length > 100)
            {
                ViewData["ErrorBusqueda"] = "La búsqueda no puede superar los 100 caracteres.";

                return View(new List<Articulo>());
            }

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
            ViewData["HayDonaciones"] = _context.Articulos.Any();

            return View(consulta.ToList());
        }

        // Muestra los detalles de una donación existente
        [HttpGet]
        public IActionResult Details(int id)
        {
            if (id <= 0)
            {
                return BadRequest("El id de la donación debe ser mayor que cero.");
            }

            var articulo = _context.Articulos.Find(id);

            if (articulo == null)
            {
                return NotFound("No se pudo encontrar la donación solicitada.");
            }

            return View(articulo);
        }

        // Abre el formulario para publicar una donación
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // Valida y guarda una donación nueva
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

        // Carga los datos de la donación que se va a editar
        [HttpGet]
        public IActionResult Edit(int id)
        {
            if (id <= 0)
            {
                return BadRequest("El id de la donación debe ser mayor que cero.");
            }

            var articulo = _context.Articulos.Find(id);

            if (articulo == null)
            {
                return NotFound("No se pudo encontrar la donación solicitada.");
            }

            return View(articulo);
        }

        // Valida y guarda los cambios de una donación
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit([FromRoute] int id, [Bind("Nombre,Categoria,Descripcion,Condicion,Ubicacion,Telefono,Disponible")] Articulo articulo)
        {
            if (id <= 0)
            {
                return BadRequest("El id de la donación debe ser mayor que cero.");
            }

            var articuloExistente = _context.Articulos.Find(id);

            if (articuloExistente == null)
            {
                return NotFound("No se pudo encontrar la donación solicitada.");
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

        // Muestra la donación antes de confirmar su eliminación
        [HttpGet]
        public IActionResult Delete(int id)
        {
            if (id <= 0)
            {
                return BadRequest("El id de la donación debe ser mayor que cero.");
            }

            var articulo = _context.Articulos.Find(id);

            if (articulo == null)
            {
                return NotFound("No se pudo encontrar la donación solicitada.");
            }

            return View(articulo);
        }

        // Elimina la donación seleccionada y vuelve al listado
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed([FromRoute] int id)
        {
            if (id <= 0)
            {
                return BadRequest("El id de la donación debe ser mayor que cero.");
            }

            var articulo = _context.Articulos.Find(id);

            if (articulo == null)
            {
                return NotFound("No se pudo encontrar la donación solicitada.");
            }

            _context.Articulos.Remove(articulo);
            _context.SaveChanges();

            TempData["MensajeExito"] = "La donación se ha eliminado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        // Guarda el teléfono formateado con guiones
        private static string FormatearTelefono(string telefono)
        {
            var digitos = telefono.Replace("-", "");

            return $"{digitos[..3]}-{digitos[3..6]}-{digitos[6..]}";
        }
    }
}