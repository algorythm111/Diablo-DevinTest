using System;

namespace EM.BusinessLogic.ParticipantAttribute
{
    public class ParticipantAttributeMappingResult
    {
        public decimal DisplayOrder { get; set; }
        public decimal AttributeId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsTracked { get; set; }
        public string Value { get; set; }
        public DateTime? AsOfDate { get; set; }
    }
}
