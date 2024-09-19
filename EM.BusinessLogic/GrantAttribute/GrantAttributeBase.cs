using EM.DTO.GrantAttribute.Enums;

namespace EM.BusinessLogic.GrantAttribute
{
    public abstract class GrantAttributeBase
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public bool Disable { get; set; }
        public GrantAttributeDataType DataTypeId { get; set; }
        public bool ListValue { get; set; }
    }
}
