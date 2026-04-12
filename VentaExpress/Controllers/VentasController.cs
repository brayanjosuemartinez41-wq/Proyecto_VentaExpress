
using Microsoft.AspNetCore.Mvc;
using VentaExpress.Models;
using VentaExpress.Data;
using Microsoft.Extensions.Logging;
using System.Linq;

namespace VentaExpress.Controllers
{
    public class VentasController : Controller
    {
        // 🔥 Conexión a la base de datos
        private readonly AppDbContext _context;
        private readonly ILogger<VentasController> _logger;

        public VentasController(AppDbContext context, ILogger<VentasController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // 🔥 MOSTRAR PRODUCTOS
        public IActionResult Index()
        {
            var lista = _context.Productos.ToList();
            _logger.LogInformation("Mostrando productos. Cantidad: {count}", lista.Count);
            return View(lista);
        }

        // 🔥 CREAR PRODUCTO (pantalla separada)
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Producto p)
        {
            if (ModelState.IsValid)
            {
                _logger.LogInformation("Creando producto: {nombre} Precio={precio} Cantidad={cantidad}", p.Nombre, p.Precio, p.Cantidad);
                _context.Productos.Add(p);
                _context.SaveChanges();
                TempData["Success"] = "Producto creado correctamente.";
                return RedirectToAction("Index");
            }
            _logger.LogWarning("Intento de crear producto inválido. ModelState tiene {errors} errores.", ModelState.ErrorCount);
            var errors = string.Join("; ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
            TempData["Error"] = string.IsNullOrWhiteSpace(errors) ? "Datos inválidos" : errors;
            return View(p);
        }

        // 🔥 VER DETALLES
        public IActionResult Details(int id)
        {
            var producto = _context.Productos.Find(id);
            if (producto == null) return NotFound();
            return View(producto);
        }

        // 🔥 EDITAR PRODUCTO
        public IActionResult Edit(int id)
        {
            var producto = _context.Productos.Find(id);
            if (producto == null) return NotFound();
            return View(producto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Producto p)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Intento de editar producto inválido. ModelState tiene {errors} errores.", ModelState.ErrorCount);
                return View(p);
            }
            var existente = _context.Productos.Find(p.Id);
            if (existente == null) return NotFound();
            existente.Nombre = p.Nombre;
            existente.Descripcion = p.Descripcion;
            existente.Categoria = p.Categoria;
            existente.Precio = p.Precio;
            existente.Cantidad = p.Cantidad;
            _context.SaveChanges();
            _logger.LogInformation("Producto actualizado Id={id} Nombre={nombre}", p.Id, p.Nombre);
            TempData["Success"] = "Producto actualizado correctamente.";
            return RedirectToAction("Index");
        }

        // 🔥 ELIMINAR (confirmación)
        public IActionResult Delete(int id)
        {
            var producto = _context.Productos.Find(id);
            if (producto == null) return NotFound();
            return View(producto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var producto = _context.Productos.Find(id);
            if (producto == null)
            {
                _logger.LogWarning("Intento de eliminar producto inexistente. Id={id}", id);
                return RedirectToAction("Index");
            }
            _logger.LogInformation("Eliminando producto Id={id} Nombre={nombre}", id, producto.Nombre);
            _context.Productos.Remove(producto);
            _context.SaveChanges();
            TempData["Success"] = "Producto eliminado correctamente.";
            return RedirectToAction("Index");
        }

        // 🔥 ELIMINAR PRODUCTO
        public IActionResult Eliminar(int id)
        {
            var producto = _context.Productos.Find(id);
            if (producto != null)
            {
                _logger.LogInformation("Eliminando producto Id={id} Nombre={nombre}", id, producto.Nombre);
                _context.Productos.Remove(producto);
                _context.SaveChanges();
            }
            else
            {
                _logger.LogWarning("Intento de eliminar producto inexistente. Id={id}", id);
            }
            return RedirectToAction("Index");
        }
    }
}
