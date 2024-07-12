using System.Collections.Generic;

namespace EM.DTO.ParticipantAttribute
{
    public class ParticipantAttributeHistoryUpdateDto
    {
        public IEnumerable<ParticipantAttributeHistoryValueUpdateDto> Histories { get; set; }
    }
}
