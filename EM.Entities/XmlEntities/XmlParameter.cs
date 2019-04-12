using System.Xml.Serialization;
namespace EM.Entities.XmlEntities
{
    [XmlType(TypeName = "row")]
    public class XmlParameter<T>
    {
        public T KeyValue { get; set; }
    }
}
