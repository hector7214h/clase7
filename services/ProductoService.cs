using webapii.Models;
namespace webapii.Services;

public class ProductoService
{
    private static List<Producto> _productos = new List<Producto>
{
    new Producto { Id = 1, Nombre = "Laptop", Cantidad=10, Estado="Disponible"},
    new Producto { Id = 2, Nombre = "Celulares", Cantidad=10, Estado="Disponible"},
    new Producto { Id = 3, Nombre = "copete", Cantidad=10, Estado="Disponible"},


};
    //Para obtener todos los datos
    public List<Producto> ObtenerTodos() => _productos;

}