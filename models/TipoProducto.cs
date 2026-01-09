using System.Collections.Generic;
using System.Runtime.Serialization;

[DataContract]
public class TipoProducto
{
    [DataMember]
    public int Id { get; set; }
    
    [DataMember]
    public string Tipo { get; set; } = string.Empty;

    // El '?' permite que sea nulo y evita el Warning CS8625
    [IgnoreDataMember]
    public virtual ICollection<Producto>? Productos { get; set; }
}