using EM.BusinessLogic.Enums;
using System;

namespace EM.BusinessLogic.ParticipantAttribute
{
    public class ParticipantAttributeHistoryResult : ParticipantAttributeHistoryToUpdate.History
    {
        public DateTime? AsOfDate { get; set; }
        public ParticipantAttributeValue ValueType { get; set; }
    }
}
