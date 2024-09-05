using System.Collections.Generic;

namespace EM.DTO.GrantAttribute
{
    public class GrantAttributeAutocompleteDto
    {
        public GrantAttributeAutocompleteDto()
        {
            AttributeValues = new List<string>();
        }
        public long AttributeId { get; set; }
        public string Name { get; set; }
        public IList<string> AttributeValues { get; set; }
    }
}
