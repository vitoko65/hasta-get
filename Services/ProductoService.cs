using webapii.Models;
namespace webapii.Service;

public class ProductoService
{
    private static List<Producto> _productos = new List<Producto>
    {
        new Producto { Id = 1, Nombre = "Laptop", Cantidad = 10, Estado = "Disponible"},
        new Producto { Id = 2, Nombre = "Mouse", Cantidad = 5, Estado = "Disponible"},
        new Producto { Id = 3, Nombre = "Teclado", Cantidad = 0, Estado = "Agotado"}
    };
    public List<Producto> ObtenerTodos() => _productos;
}