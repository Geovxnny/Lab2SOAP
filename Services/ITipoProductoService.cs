using CoreWCF;
using System.Collections.Generic;

[ServiceContract]
public interface ITipoProductoService
{
    [OperationContract] List<TipoProducto> ListarTipos();
    [OperationContract] void InsertarTipo(TipoProducto tipo);
    [OperationContract] void ActualizarTipo(TipoProducto tipo);
    [OperationContract] void EliminarTipo(int id);
}