using EM.DTO.GrantAttribute.Enums;
using System.Collections.Generic;

namespace EM.DTO.GrantAttribute
{
    public class GrantAttributeMappingDto
    {
        public long AttributeId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Value { get; set; }
        public int? DisplayOrder { get; set; }
        public GrantAttributeDataType? DataTypeId { get; set; }
        public bool? ListValue { get; set; }
        public List<GrantAttributeListValueDto> ListOfValues { get; set; }
    }
}
