using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Awards
{
    public class TransferData
    {
        public decimal? TransferId { get; set; }
        public decimal? OptionId { get; set; }
        public decimal? AwardId { get; set; }
        public decimal? ParentOptionId { get; set; }
        public decimal? ParentAwardId { get; set; }
        public decimal? SharesTransferred { get; set; }
        public decimal? DividendsTransferred { get; set; }
        public DateTime TransferDate { get; set; }
        public string TransferReason { get; set; }
        public bool TransferType { get; set; }
        public Cancellation Cancellation { get; set; }
        public List<VestingSchedule> VestingSchedules { get; set; }
        public List<CancellationSegment> DeuCancellationSegments { get; set; }
        public decimal TransactionId { get; set; }
        public decimal CompanyId { get; set; }
        public decimal? TotalSharesTransferred { get; set; }
        public decimal? TotalDividendsTransferred { get; set; }
        public int RoleId { get; set; }
        public decimal? CancellationTranNumber { get; set; }
        public byte[] referenceId { get; set; }
        public decimal? ParentId { get; set; }
        public decimal? ChildId { get; set; }
    }
}
