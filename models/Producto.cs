using System.Runtime.Serialization;

[DataContract]
public class Producto
{
    [DataMember]
    public int Id { get; set; }
    
    [DataMember]
    public int IdTipo { get; set; }
    
    [DataMember]
    public string Descripcion { get; set; } = string.Empty;
    
    [DataMember]
    public decimal Valor { get; set; }
    
    [DataMember]
    public decimal Costo { get; set; }

    // El '?' permite la limpieza que hacemos en el Service
    [IgnoreDataMember]
    public virtual TipoProducto? TipoProducto { get; set; }
}