using System.Collections.Generic;

namespace EM.DTO.EquityHolderAttribute
{
    public class EquityHolderAttributeAutocompleteDto
    {
        public EquityHolderAttributeAutocompleteDto()
        {
            AttributeValues = new List<string>();
        }
        public long AttributeId { get; set; }
        public string Name { get; set; }
        public IList<string> AttributeValues { get; set; }
    }
}
