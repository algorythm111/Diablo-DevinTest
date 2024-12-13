using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Equityholders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Transactions
{
    public class TransfersListDetails
    {
        public decimal TransferId { get; set; }
        public decimal TransactionId { get; set; }
        public decimal? SharesTransferred { get; set; }
        public decimal? TotalSharesTransferred { get; set; }
        public decimal? DividendsTransferred { get; set; }
        public decimal? TotalDividendsTransferred { get; set; }
        public DateTime TransferDate { get; set; }
        public string TransferReason { get; set; }
        public decimal? ParentOptionId { get; set; }
        public decimal? ChildOptionId { get; set; }
        public decimal? ParentAwardId { get; set; }
        public decimal? ChildAwardId { get; set; }
        public AwardAndOption ParentGrant { get; set; }
        public AwardAndOption ChildGrant { get; set; }

        public TransfersListDetails()
        {

        }
    }
}