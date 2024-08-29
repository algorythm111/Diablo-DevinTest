using EM.DTO.GrantAttribute.Enums;
using EM.DTO.GrantAttribute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.GrantAttribute
{
    public class GrantAttributeMappingResult
    {
        public long AttributeId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Value { get; set; }
        public int DisplayOrder { get; set; }
        public GrantAttributeDataType DataTypeId { get; set; }
        public bool ListValue { get; set; }
        public List<GrantAttributeListValueResult> ListOfValues { get; set; }
    }
}
