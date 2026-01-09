using CoreWCF;
using System.Collections.Generic;

[ServiceContract]
public interface IProductoService
{
    [OperationContract] List<Producto> ListarProductos();
    [OperationContract] void InsertarProducto(Producto producto);
    [OperationContract] void ActualizarProducto(Producto producto);
    [OperationContract] void EliminarProducto(int id);
}