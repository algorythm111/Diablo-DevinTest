using System;

namespace EM.DTO.ParticipantAttribute
{
    public class ParticipantAttributeGetDto : ParticipantAttributeCreateDto
    {
        public long Id { get; set; }
        public decimal CompanyId { get; set; }
        public int DisplayOrder { get; set; }
        public DateTime LastModDateTime { get; set; }
    }
}
