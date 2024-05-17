using System;
using System.Collections.Generic;
using System.Text;

namespace EM.DTO.ParticipantAttribute
{
    public class ParticipantAttributeAutocompleteDto
    {
        public ParticipantAttributeAutocompleteDto() {
            AttributeValues = new List<string>();
        }
        public decimal AttributeId { get; set; }
        public string Name { get; set; }
        public IList<string> AttributeValues { get; set; }
    }
}
