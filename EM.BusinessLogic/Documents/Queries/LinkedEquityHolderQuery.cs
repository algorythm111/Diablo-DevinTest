using EM.BusinessLogic.CompanyContacts.Queries;
using EM.BusinessLogic.Equityholders.Queries;
using EM.BusinessLogic.Lookup.Qeries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Documents.Queries
{
    public class LinkedEquityHolderQuery<T>
        where T: DocumentPackageQuery
    {
        public T Package { get; set; }
        public EquityHolderRecipientQuery LinkedEquityHolderRecipient { get; set; }
        public IQueryable<EquityHolderRecipientQuery> EquityHolderRecipients { get; set; }
        public IQueryable<EquityHolderRecipientQuery> EquityHolderContactRecipients { get; set; }
        public IQueryable<CompanyContactInfoRecipientQuery> ContactRecipients { get; set; }
        public IQueryable<EnvelopeQuery> Envelopes { get; set; }
    }
}
