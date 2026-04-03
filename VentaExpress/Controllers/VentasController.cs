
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

        // 🔥 AGREGAR PRODUCTO
        [HttpPost]
        public IActionResult Agregar(Producto p)
        {
            if (ModelState.IsValid)
            {
                _logger.LogInformation("Agregando producto: {nombre} Precio={precio} Cantidad={cantidad}", p.Nombre, p.Precio, p.Cantidad);
                _context.Productos.Add(p);
                _context.SaveChanges();
            }
            else
            {
                _logger.LogWarning("Intento de agregar producto inválido. ModelState tiene {errors} errores.", ModelState.ErrorCount);
            }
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
