using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Documents.Envelopes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Documents.Queries
{
    public class LinkedRecipientQuery
    {
        public RecipientAuth AuthType { get; set; }
        public EnvelopeStatus? EnvelopeStatus { get; set; }
        public DateTimeOffset? EnvelopeStatusLastModDateTime { get; set; }
    }
}
