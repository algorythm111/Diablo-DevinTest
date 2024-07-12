using EM.BusinessLogic.Enums;

namespace EM.BusinessLogic.ParticipantAttribute
{
    public class ParticipantAttributeHistoryValueToUpdate
    {
        public decimal Id { get; set; }
        public decimal MappingId { get; set; }
        public string Value { get; set; }
        public ParticipantAttributeValue ValueType { get; set; }
    }
}
