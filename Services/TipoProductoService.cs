using System;
using System.Collections.Generic;
using System.Linq;
using CoreWCF;
using Microsoft.EntityFrameworkCore;

public class TipoProductoService : ITipoProductoService
{
    private readonly AppDbContext _context;

    public TipoProductoService(AppDbContext context)
    {
        _context = context;
    }

    public List<TipoProducto> ListarTipos()
    {
        return _context.TipoProductos.ToList();
    }
    public void InsertarTipo(TipoProducto tipo)
    {
        try
        {
            if (tipo == null)
                throw new FaultException("El tipo de producto no puede ser nulo.");
            
            if (string.IsNullOrWhiteSpace(tipo.Tipo))
                throw new FaultException("El campo 'Tipo' es requerido.");

            // Forzamos el ID a 0 para que la DB genere el autoincremental
            tipo.Id = 0;
            // Limpiamos la colección de navegación
            tipo.Productos = null;

            _context.TipoProductos.Add(tipo);
            _context.SaveChanges();
        }
        catch (FaultException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new FaultException($"Error al insertar tipo: {ex.InnerException?.Message ?? ex.Message}");
        }
    }

    public void ActualizarTipo(TipoProducto tipo)
    {
        // Limpiamos la navegación para que EF no intente validar arreglos SOAP de tamaño fijo
        tipo.Productos = null;

        try
        {
            var tipoExistente = _context.TipoProductos.FirstOrDefault(t => t.Id == tipo.Id);
            if (tipoExistente != null)
            {
                // Usamos SetValues para actualizar solo las propiedades simples
                _context.Entry(tipoExistente).CurrentValues.SetValues(tipo);
                _context.SaveChanges();
            }
            else
            {
                throw new FaultException($"El tipo de producto con ID {tipo.Id} no existe.");
            }
        }
        catch (Exception ex)
        {
            throw new FaultException($"Error al actualizar tipo: {ex.Message}");
        }
    }

    public void EliminarTipo(int id)
    {
        var tipo = _context.TipoProductos.Find(id);
        if (tipo != null)
        {
            _context.TipoProductos.Remove(tipo);
            _context.SaveChanges();
        }
    }
}