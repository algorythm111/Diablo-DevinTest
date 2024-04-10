using System;
using System.Collections.Generic;
using System.Text;

namespace EM.DTO.ParticipantAttribute
{
    public class ParticipantAttributeUpdateDto
    {
        public decimal Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string IsTracked { get; set; }
        public string SecurityMatrixEnabled { get; set; }
        public string Disable { get; set; }
    }
}
