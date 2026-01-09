using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

public class ProductoService : IProductoService
{
    private readonly AppDbContext _context;

    public ProductoService(AppDbContext context)
    {
        _context = context;
    }

    public List<Producto> ListarProductos()
    {
        // Retornamos la lista simple de productos
        return _context.Productos.ToList();
    }

    public void InsertarProducto(Producto producto)
    {
        // Forzamos el Id a 0 para que la DB genere el autoincremental
        producto.Id = 0;
        _context.Productos.Add(producto);
        _context.SaveChanges();
    }

    public void ActualizarProducto(Producto producto)
    {
        // Verificamos si el producto existe antes de intentar actualizar
        var existe = _context.Productos.Any(p => p.Id == producto.Id);
        if (existe)
        {
            _context.Entry(producto).State = EntityState.Modified;
            _context.SaveChanges();
        }
    }

    public void EliminarProducto(int id)
    {
        var producto = _context.Productos.Find(id);
        if (producto != null)
        {
            _context.Productos.Remove(producto);
            _context.SaveChanges();
        }
    }
}