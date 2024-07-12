using EM.BusinessLogic.Enums;

namespace EM.BusinessLogic.ParticipantAttribute
{
    public class ParticipantAttributeHistoryValueToUpdate
    {
        public long Id { get; set; }
        public long MappingId { get; set; }
        public string Value { get; set; }
        public ParticipantAttributeValue ValueType { get; set; }
    }
}
