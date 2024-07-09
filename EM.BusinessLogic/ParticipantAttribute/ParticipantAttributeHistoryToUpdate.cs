using EM.BusinessLogic.Enums;
using System.Collections.Generic;

namespace EM.BusinessLogic.ParticipantAttribute
{
    public class ParticipantAttributeHistoryToUpdate
    {
        public IEnumerable<History> Histories { get; set; }

        public ParticipantAttributeHistoryToUpdate()
        {
            Histories = new List<History>();
        }
        public class History
        {
            public decimal Id { get; set; }
            public decimal MappingId { get; set; }
            public string Value { get; set; }
            public ParticipantAttributeValue ValueType { get; set; }
        }
    }
}
