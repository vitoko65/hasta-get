namespace webapii.Models; // El namespace corresponde a la ubicación del archivo

public class Producto
{
 public int Id { get; set; }
 public string? Nombre { get; set; } // El '?' permite que sea nulo temporalmente
 public int Cantidad { get; set; }
 public string? Estado { get; set; } // Ej: "Disponible", "Agotado", "Por llegar"
}