using System;
using System.Collections.Generic;
using System.Text;

namespace EM.DTO.ParticipantAttribute
{
    public class ParticipantAttributeGetDto
    {
        public decimal Id { get; set; }
        public decimal CompanyId { get; set; }
        public string Code { get; set; }
        public string AttributeName { get; set; }
        public string Description { get; set; }
        public string IsTracked { get; set; }
        public decimal DisplayOrder { get; set; }
        public string SecurityMatrixEnabled { get; set; }
        public DateTime LastModDateTime { get; set; }
        public decimal LastModUserId { get; set; }
    }
}
