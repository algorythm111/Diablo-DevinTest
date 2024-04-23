using System;

namespace EM.DTO.ParticipantAttribute
{
    public class ParticipantAttributeGetDto : ParticipantAttributeCreateDto
    {
        public decimal Id { get; set; }
        public decimal CompanyId { get; set; }
        public decimal DisplayOrder { get; set; }
        public DateTime LastModDateTime { get; set; }
    }
}
