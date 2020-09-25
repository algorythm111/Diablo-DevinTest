using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Documents.Envelopes
{
    public class EnvelopeRecipientStatusDTO
    {
        public int EnvelopeRecipientId { get; set; }
        public SigningResult SigningResult { get; set; }
    }

    public enum SigningResult
    {
        success,
        decline,
        error,
        later
    }
}
