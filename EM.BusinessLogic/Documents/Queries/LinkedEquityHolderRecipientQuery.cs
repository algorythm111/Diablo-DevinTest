using EM.BusinessLogic.Equityholders.Queries;

namespace EM.BusinessLogic.Documents.Queries
{
    public class LinkedEquityHolderRecipientQuery : LinkedPackageRecipientQuery
    {
        public EquityHolderQuery EquityHolder { get; set; }
    }
}
