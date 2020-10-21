using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Documents.Envelopes
{
    public class VoidEnvelopesDTO
    {
        public int packageId { get; set; }
        public List<int> EnvelopeIds { get; set; }
        public string UserMessage { get; set; }
    }
}
