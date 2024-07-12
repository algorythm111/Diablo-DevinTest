using EM.BusinessLogic.Enums;

namespace EM.BusinessLogic.EquityHolderAttribute
{
    public class EquityHolderAttributeHistoryValueToUpdate
    {
        public long Id { get; set; }
        public long MappingId { get; set; }
        public string Value { get; set; }
        public EquityHolderAttributeValue ValueType { get; set; }
    }
}
