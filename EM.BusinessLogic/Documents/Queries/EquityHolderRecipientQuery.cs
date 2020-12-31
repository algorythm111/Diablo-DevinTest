using EM.BusinessLogic.Equityholders.Queries;

namespace EM.BusinessLogic.Documents.Queries
{
    public class EquityHolderRecipientQuery : PackageRecipientQuery
    {
        public EquityHolderQuery EquityHolder { get; set; }
    }
}
