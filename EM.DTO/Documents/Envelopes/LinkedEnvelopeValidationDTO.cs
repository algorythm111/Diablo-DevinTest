using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Documents.Envelopes
{
    public class LinkedEnvelopeValidationDTO
    {
        public int RecipientIndex { get; set; }
        public int SignOrder { get; set; }
        public string DisplayName { get; set; }
        public string RecipientRole{ get; set; } // enum
        public string ValidationMessage { get; set; }
    }
}
