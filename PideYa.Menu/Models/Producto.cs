
namespace PideYa.Menu.Models
{
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
        public decimal Precio { get; set; }
        public bool Activo { get; set; } = true;

        // Regla del negocio: el modelo sabe cambiar su propio estado.
        public void CambiarEstado()
        {
            Activo = !Activo;
        }
    }
}