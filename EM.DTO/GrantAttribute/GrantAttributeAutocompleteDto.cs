using System.Collections.Generic;

namespace EM.DTO.GrantAttribute
{
    public class GrantAttributeAutocompleteDto
    {      
        public long AttributeId { get; set; }
        public string Name { get; set; }
        public IList<string> AttributeValues { get; set; } = new List<string>();
    }
}
