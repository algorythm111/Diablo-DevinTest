using System;

namespace EM.BusinessLogic.EquityHolderAttribute
{
    public class EquityHolderAttributeMappingCreate
    {
        public long AttributeId { get; set; }
        public string Value { get; set; }
        public DateTime? AsOfDate { get; set; }
    }
}
