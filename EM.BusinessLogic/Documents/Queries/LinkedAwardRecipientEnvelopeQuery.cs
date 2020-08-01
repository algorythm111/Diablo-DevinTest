using EM.BusinessLogic.Awards.Queries;
using EM.BusinessLogic.CompanyContacts.Queries;
using EM.BusinessLogic.Equityholders.Queries;

namespace EM.BusinessLogic.Documents.Queries
{
    public class LinkedAwardRecipientEnvelopeQuery : LinkedEquityHolderRecipientEnvelopeQuery
    {
        public GrantQuery GrantQuery { get; set; }
    }
}
