using System.Collections.Generic;
using System.Linq;

namespace Lab4JohanRuiz.Models;

public static class ProductoRepositorio
{
    private static List<Producto> _productos = new List<Producto>();
    private static int _siguienteId = 1;

    public static List<Producto> ObtenerTodos()
    {
        return _productos;
    }

    public static Producto? ObtenerPorId(int id)
    {
        return _productos.FirstOrDefault(p => p.Id == id);
    }

    public static void Agregar(Producto producto)
    {
        producto.Id = _siguienteId++;
        _productos.Add(producto);
    }

    public static void Actualizar(Producto productoActualizado)
    {
        var producto = ObtenerPorId(productoActualizado.Id);
        if (producto != null)
        {
            producto.Nombre = productoActualizado.Nombre;
            producto.Precio = productoActualizado.Precio;
            producto.Categoria = productoActualizado.Categoria;
        }
    }

    public static void Eliminar(int id)
    {
        var producto = ObtenerPorId(id);
        if (producto != null)
        {
            _productos.Remove(producto);
        }
    }
}