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
    public class LinkedEquityHolderQuery
    {
        public DocumentPackageQuery Package { get; set; }
        public EquityHolderRecipientQuery LinkedEquityHolderRecipient { get; set; }
        public List<EquityHolderRecipientQuery> EquityHolderRecipients { get; set; }
        public List<EquityHolderRecipientQuery> EquityHolderContacts { get; set; }
        public List<CompanyContactInfoRecipientQuery> Contacts { get; set; }
    }
}
