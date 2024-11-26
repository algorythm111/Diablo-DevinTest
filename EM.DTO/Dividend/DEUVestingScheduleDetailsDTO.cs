using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Dividend
{
    public class DEUVestingScheduleDetailsDTO
    {
        public decimal? DESequenceNumber { get; set; }
        public string GrantNumber { get; set; }
        public string DivEquivType { get; set; }
        public decimal? DividendEquivalentUnits { get; set; }
        public decimal Vested { get; set; }
        public decimal Unvested { get; set; }
        public decimal EarnedCash { get; set; }
        public decimal UnearnedCash { get; set; }
        public decimal CancelledShares { get; set; }
        public decimal? CurrentResidual { get; set; }
        public decimal? PreviousResidual { get; set; }
        public decimal CancelledCashPlusInterest { get; set; }
        public decimal IncrementalCash { get; set; }
        public DateTime? RecordDate { get; set; }
        public int DeuPecision { get; set; }
        public bool IsScheduleEditable { get; set; }

        public string DEVestMethod { get; set; }
        public List<DateTime> VestingScheduleAsOfDates { get; set; }

        public decimal TotalSegmentShares { get; set; }
        public DateTime? SelectedAsOfDate { get; set; }
        public decimal? DivEquivId { get; set; }
        public List<DEVestingSegmentDTO> DEVestingSegments { get; set; }
    }
}
