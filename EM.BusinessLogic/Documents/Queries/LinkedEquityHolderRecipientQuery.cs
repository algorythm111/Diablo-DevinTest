using EM.BusinessLogic.CompanyContacts.Queries;
using EM.BusinessLogic.Equityholders.Queries;

namespace EM.BusinessLogic.Documents.Queries
{
    public class LinkedEquityHolderRecipientQuery : LinkedPackageRecipientQuery
    {
        public CompanyContactQuery CompanyContactQuery { get; set; }
        public EquityHolderQuery EquityHolder { get; set; }
    }
}
