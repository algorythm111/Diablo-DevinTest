using System;

namespace EM.BusinessLogic.ParticipantAttribute
{
    public class ParticipantAttributeHistoryResult : ParticipantAttributeHistoryValueToUpdate
    {
        public DateTime? AsOfDate { get; set; }
    }
}
