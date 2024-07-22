using System;

namespace EM.BusinessLogic.EquityHolderAttribute
{
    public class EquityHolderAttributeMappingResult
    {
        public int DisplayOrder { get; set; }
        public long AttributeId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsTracked { get; set; }
        public string Value { get; set; }
        public DateTime? AsOfDate { get; set; }
    }
}
