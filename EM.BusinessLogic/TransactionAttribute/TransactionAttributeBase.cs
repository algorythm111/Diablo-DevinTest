using EM.DTO.TransactionAttribute.Enums;

namespace EM.BusinessLogic.TransactionAttribute
{
    public abstract class TransactionAttributeBase
    {
        public TransactionAttributeDataType DataTypeId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool Disable { get; set; }

        public bool ListValue { get; set; }
    }
}
