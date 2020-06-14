using EM.BusinessLogic.Documents.Envelopes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Documents.Queries
{

    public class EnvelopeQuery
    {
        public int Id { get; set; }
        public EnvelopeStatus Status { get; set; }
        public DateTime StatusLastModDateTime { get; set; }
        public IQueryable<EnvelopeRecipientQuery> Recipients { get; set; }
    }
}
