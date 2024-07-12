using System.Collections.Generic;

namespace EM.BusinessLogic.ParticipantAttribute
{
    public class ParticipantAttributeHistoryToUpdate
    {
        public IEnumerable<ParticipantAttributeHistoryValueToUpdate> Histories { get; set; }

        public ParticipantAttributeHistoryToUpdate()
        {
            Histories = new List<ParticipantAttributeHistoryValueToUpdate>();
        }
    }
}
