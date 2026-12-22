
namespace PideYa.Menu.Models
{
    // Lista de productos en memoria (la tarea no pide base de datos).
    public class ProductoRepositorio
    {
        private readonly List<Producto> _productos = new()
        {
            new Producto { Id = 1, Nombre = "Café americano",    Precio = 10.00m },
            new Producto { Id = 2, Nombre = "Sándwich de pollo", Precio = 25.00m },
            new Producto { Id = 3, Nombre = "Pupusas (3)",       Precio = 18.00m },
            new Producto { Id = 4, Nombre = "Licuado de fresa",  Precio = 15.00m, Activo = false },
            new Producto { Id = 5, Nombre = "Pan con frijol",    Precio = 8.00m }
        };

        public List<Producto> ObtenerTodos() => _productos;

        public List<Producto> ObtenerActivos() => _productos.Where(p => p.Activo).ToList();

        public Producto? ObtenerPorId(int id) => _productos.FirstOrDefault(p => p.Id == id);
    }
}