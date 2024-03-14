using System;

namespace EM.BusinessLogic.ParticipantAttribute
{
    public class ParticipantAttributeResult : ParticipantAttributeBase
    {
        public decimal Id { get; set; }
        public decimal CompanyId { get; set; }
        public string Code { get; set; }
        public string IsTracked { get; set; }
        public decimal DisplayOrder { get; set; }
        public DateTime LastModDateTime { get; set; }

    }
}
