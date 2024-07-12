using System;

namespace EM.DTO.ParticipantAttribute
{
    public class ParticipantAttributeHistoryDto : ParticipantAttributeHistoryValueUpdateDto
    {
        public DateTime? AsOfDate { get; set; }
    }
}
