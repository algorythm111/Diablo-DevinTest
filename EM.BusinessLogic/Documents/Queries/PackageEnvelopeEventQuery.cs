using EM.BusinessLogic.Documents.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Documents.Queries
{
    public class PackageEnvelopeEventQuery
    {
        public EnvelopeEventType EnvelopeEventType { get; set; }
        public DateTimeOffset TimeStamp { get; set; }
        public string Message { get; set; }
        public string PerformedBy { get; set; }
        public string UserMessage { get; set; }
        public int? EnvelopeRecipientId { get; set; }
    }
}
