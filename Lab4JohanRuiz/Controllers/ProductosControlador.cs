using Lab4JohanRuiz.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lab4JohanRuiz.Controllers;

public class ProductosControlador : Controller
{
    public IActionResult Index()
    {
        var productos = ProductoRepositorio.ObtenerTodos();
        return View(productos);
    }

    public IActionResult Detalles(int id)
    {
        var producto = ProductoRepositorio.ObtenerPorId(id);
        if (producto == null)
        {
            return NotFound();
        }
        return View(producto);
    }

    public IActionResult Crear()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Crear(Producto producto)
    {
        if (ModelState.IsValid)
        {
            ProductoRepositorio.Agregar(producto);
            return RedirectToAction(nameof(Index));
        }
        return View(producto);
    }

    public IActionResult Editar(int id)
    {
        var producto = ProductoRepositorio.ObtenerPorId(id);
        if (producto == null)
        {
            return NotFound();
        }
        return View(producto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Editar(int id, Producto producto)
    {
        if (id != producto.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            ProductoRepositorio.Actualizar(producto);
            return RedirectToAction(nameof(Index));
        }
        return View(producto);
    }

    public IActionResult Eliminar(int id)
    {
        var producto = ProductoRepositorio.ObtenerPorId(id);
        if (producto == null)
        {
            return NotFound();
        }
        return View(producto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult EliminarConfirmado(int id)
    {
        ProductoRepositorio.Eliminar(id);
        return RedirectToAction(nameof(Index));
    }
}