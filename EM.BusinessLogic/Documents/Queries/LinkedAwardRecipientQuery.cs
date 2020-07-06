using EM.BusinessLogic.Awards.Queries;
using EM.BusinessLogic.CompanyContacts.Queries;
using EM.BusinessLogic.Equityholders.Queries;

namespace EM.BusinessLogic.Documents.Queries
{
    public class LinkedAwardRecipientQuery : LinkedPackageRecipientQuery
    {
        public CompanyContactQuery CompanyContactQuery { get; set; }
        public EquityHolderQuery EquityHolder { get; set; }
        public AwardQuery AwardQuery { get; set; }
    }
}
