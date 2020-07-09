using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Documents.Envelopes
{
    public class EnvelopeDocument
    {
        public int Id { get; set; }
        public int EnvelopeId { get; set; }
        public string ExternalId { get; set; }
        public int DocumentIndex { get; set; }
        public int? SignedDocId { get; set; }
        public decimal DocId { get; internal set; }
    }
}
