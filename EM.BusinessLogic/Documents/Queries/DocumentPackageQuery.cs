using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Documents.Queries
{
    public class DocumentPackageQuery
    {
        public decimal Id { get; set; }
        public decimal CompanyId { get; set; }
        public string Description { get; set; }
        public DateTime LastModDateTime { get; set; }
        public int LastModUserId { get; set; }
        public string Name { get; set; }
        public IQueryable<DocumentQuery> TemplateDocuments { get; set; }
        public IQueryable<EnvelopeQuery> Envelopes { get; set; }
        public IEnumerable<DynamicRecipientQuery> DynamicRecipients { get; set; }
    }
}
