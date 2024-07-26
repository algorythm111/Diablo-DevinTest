using EM.BusinessLogic.Enums;

namespace EM.BusinessLogic.GrantAttribute
{
    public class GrantAttributeBase
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public bool Disable { get; set; }
        public GrantAttributeDataType DataTypeId { get; set; }
        public bool ListValue { get; set; }
    }
}
