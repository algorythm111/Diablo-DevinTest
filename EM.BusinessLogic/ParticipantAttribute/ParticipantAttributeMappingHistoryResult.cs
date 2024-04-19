using System;

namespace EM.BusinessLogic.ParticipantAttribute
{
    public class ParticipantAttributeMappingHistoryResult
    {
        public decimal Id { get; set; }
        public decimal MappingId { get; set; }
        public string Value { get; set; }
        public DateTime AsOfDate { get; set; }
    }
}
