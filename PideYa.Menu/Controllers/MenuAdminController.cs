

using Microsoft.AspNetCore.Mvc;
using PideYa.Menu.Models;

namespace PideYa.Menu.Controllers
{
    // HU-04: Como encargado, quiero activar o desactivar productos del menú
    public class MenuAdminController : Controller
    {
        private readonly ProductoRepositorio _repositorio;

        public MenuAdminController(ProductoRepositorio repositorio)
        {
            _repositorio = repositorio;   // lo inyecta ASP.NET (lo registramos en Program.cs)
        }

        // GET /MenuAdmin
        public IActionResult Index()
        {
            var productos = _repositorio.ObtenerTodos();
            return View(productos);
        }

        // POST /MenuAdmin/CambiarEstado/3
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CambiarEstado(int id)
        {
            var producto = _repositorio.ObtenerPorId(id);
            if (producto == null)
            {
                return NotFound();
            }

            producto.CambiarEstado();   // la regla está en el modelo

            TempData["Mensaje"] = $"«{producto.Nombre}» ahora está {(producto.Activo ? "activo" : "inactivo")}.";
            return RedirectToAction(nameof(Index));
        }
    }
}