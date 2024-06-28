using System;

namespace EM.DTO.ParticipantAttribute
{
    public class ParticipantAttributeHistoryDto : ParticipantAttributeHistoryUpdateDto.History
    {
        public DateTime? AsOfDate { get; set; }
        public int ValueType { get; set; }
    }
}
