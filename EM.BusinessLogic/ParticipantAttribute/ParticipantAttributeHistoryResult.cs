using System;

namespace EM.BusinessLogic.ParticipantAttribute
{
    public class ParticipantAttributeHistoryResult : ParticipantAttributeHistoryToUpdate.History
    {
        public DateTime? AsOfDate { get; set; }
        public string Disable { get; set; }
    }
}
