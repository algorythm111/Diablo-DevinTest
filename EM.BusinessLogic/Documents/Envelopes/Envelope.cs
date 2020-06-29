using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Documents.Envelopes
{
    public class Envelope
    {
        public int Id { get; set; }
        public EnvelopeStatus Status { get; set; }
        public int PackageId { get; set; }
        public int ReleaseId { get; set; }
        public string ExternalId { get; set; }
        public string VendorUrl { get; set; }
        public string VoidedReason { get; set; }
    }
}
