using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;

namespace EM.BusinessLogic.Awards
{
    public class AwardProcessingDefault
    {
        public TransactionType TaxEvent { get; set; }
        public AwardPaymentMethod TaxPaymentMethod { get; set; }
        public ShareElectionMethod ShareElection { get; set; }
        public ElectionMethod ElectionMethod { get; set; }
    }
}
