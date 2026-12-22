
using Microsoft.AspNetCore.Mvc;
using PideYa.Menu.Models;

namespace PideYa.Menu.Controllers
{
    // Menú que ve el estudiante: solo productos activos
    public class MenuController : Controller
    {
        private readonly ProductoRepositorio _repositorio;

        public MenuController(ProductoRepositorio repositorio)
        {
            _repositorio = repositorio;   // es la MISMA lista que usa MenuAdmin (Singleton)
        }

        // GET /Menu
        public IActionResult Index()
        {
            var activos = _repositorio.ObtenerActivos();
            return View(activos);
        }
    }
}