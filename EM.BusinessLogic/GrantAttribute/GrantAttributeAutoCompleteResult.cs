using System.Collections.Generic;

namespace EM.BusinessLogic.GrantAttribute
{
    public class GrantAttributeAutoCompleteResult
    {
        public GrantAttributeAutoCompleteResult()
        {
            AttributeValues = new List<string>();
        }
        public long AttributeId { get; set; }
        public string Name { get; set; }
        public IList<string> AttributeValues { get; set; }
    }
}
