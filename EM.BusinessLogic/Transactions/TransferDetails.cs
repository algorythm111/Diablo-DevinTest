using EM.BusinessLogic.Awards;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Transactions
{
    public class TransferDetails
    {
        public decimal TransferId { get; set; }
        public string TransferFromName { get; set; }
        public string TransferFromParticipantId { get; set; }
        public string TransferFromGrantNumber { get; set; }
        public decimal? TransferFromShares { get; set; }
        public decimal? TransferFromDividends { get; set; }
        public string TransferToName { get; set; }
        public string TransferToParticipantId { get; set; }
        public string TransferToGrantNumber { get; set; }
        public decimal? TransferToShares { get; set; }
        public decimal? TransferToDividends { get; set; }
        public TransferData TransferData { get; set; }
        public decimal TransactionId { get; set; }
        public IAward ParentGrant { get; set; }
        public List<ChildTransferDetails> ChildGrants { get; set; }

    }
}
