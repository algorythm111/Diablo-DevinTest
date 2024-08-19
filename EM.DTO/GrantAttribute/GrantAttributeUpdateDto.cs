using EM.DTO.GrantAttribute.Enums;
using System.Collections.Generic;
namespace EM.DTO.GrantAttribute
{
    public class GrantAttributeUpdateDto
    {
        public decimal Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool Disable { get; set; }
        public GrantAttributeDataType DataTypeId { get; set; }
        public bool ListValue { get; set; }
        public List<GrantAttributeListValueDto> ListOfValues { get; set; }
        public List<GrantAttributeListValueDto> DeletedListOfValues { get; set; }
    }
}
