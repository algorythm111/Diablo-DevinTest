using System;
using System.Collections.Generic;

namespace EM.DTO.ParticipantAttribute
{
    public class ParticipantAttributeMappingDto
    {
        public ParticipantAttributeMappingDto() {
            AttributeValues = new List<string>();
        }
        public decimal AttributeId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string IsTracked { get; set; }

        public string Value { get; set; }
        public List<string> AttributeValues { get; set; }
        public DateTime? AsOfDate { get; set; }
    }
}
