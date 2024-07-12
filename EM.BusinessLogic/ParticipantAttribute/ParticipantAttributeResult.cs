using System;

namespace EM.BusinessLogic.ParticipantAttribute
{
    public class ParticipantAttributeResult : ParticipantAttributeBase
    {
        public long Id { get; set; }
        public decimal CompanyId { get; set; }
        public int DisplayOrder { get; set; }
        public DateTime LastModDateTime { get; set; }
    }
}
