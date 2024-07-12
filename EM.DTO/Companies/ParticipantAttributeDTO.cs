using System.Collections.Generic;

namespace EM.DTO.Companies
{
    public class EquityHolderAttributeDTO
    {
        public int ParticipantAttributeId { get; set; }
        public string ParticipantAttributeName { get; set; }
        public List<string> ParticipantAttributeValues { get; set; }
    }
}
