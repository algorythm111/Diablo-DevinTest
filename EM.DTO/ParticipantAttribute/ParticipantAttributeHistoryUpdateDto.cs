using System.Collections.Generic;

namespace EM.DTO.ParticipantAttribute
{
    public class ParticipantAttributeHistoryUpdateDto
    {
        public IEnumerable<History> Histories { get; set; }
        public class History
        {
            public decimal Id { get; set; }
            public decimal MappingId { get; set; }
            public string Value { get; set; }
            public int ValueType { get; set; }
        }
    }
}
