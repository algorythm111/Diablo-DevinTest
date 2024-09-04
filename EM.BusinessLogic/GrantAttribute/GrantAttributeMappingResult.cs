using EM.DTO.GrantAttribute.Enums;
using System.Collections.Generic;

namespace EM.BusinessLogic.GrantAttribute
{
    public class GrantAttributeMappingResult
    {
        public long AttributeId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Value { get; set; }
        public int DisplayOrder { get; set; }
        public GrantAttributeDataType? DataTypeId { get; set; }
        public bool ListValue { get; set; }
        public IList<GrantAttributeListValueResult> ListOfValues { get; set; }

        public GrantAttributeMappingResult()
        {
            ListOfValues = new List<GrantAttributeListValueResult>();
        }
    }
}
