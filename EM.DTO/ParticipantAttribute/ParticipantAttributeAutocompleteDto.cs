using System.Collections.Generic;

namespace EM.DTO.ParticipantAttribute
{
    public class ParticipantAttributeAutocompleteDto
    {
        public ParticipantAttributeAutocompleteDto()
        {
            AttributeValues = new List<string>();
        }
        public long AttributeId { get; set; }
        public string Name { get; set; }
        public IList<string> AttributeValues { get; set; }
    }
}
