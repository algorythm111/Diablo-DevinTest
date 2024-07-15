using System.Collections.Generic;

namespace EM.BusinessLogic.EquityHolderAttribute
{
    public class EquityHolderAttributeAutoCompleteResult
    {
        public EquityHolderAttributeAutoCompleteResult()
        {
            AttributeValues = new List<string>();
        }
        public long AttributeId { get; set; }
        public string Name { get; set; }
        public IList<string> AttributeValues { get; set; }
    }
}
