using System;

namespace EM.DTO.ParticipantAttribute
{
    public class ParticipantAttributeMappingDto
    {
        public decimal AttributeId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string IsTracked { get; set; }

        public string Value { get; set; }
        public DateTime? AsOfDate { get; set; }
    }
}
