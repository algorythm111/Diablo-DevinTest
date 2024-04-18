using System;

namespace EM.BusinessLogic.ParticipantAttribute
{
    public class ParticipantAttributeMappingCreate
    {
        public decimal AttributeId { get; set; }
        public string Value { get; set; }
        public DateTime? AsOfDate { get; set; }
    }
}
