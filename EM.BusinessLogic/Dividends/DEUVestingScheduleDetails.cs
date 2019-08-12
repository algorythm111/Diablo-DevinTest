using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Dividends
{
    public class DEUVestingScheduleDetails
    {
        public decimal? DESequenceNumber { get; set; }
        public string GrantNumber { get; set; }
        public string DivEquivType { get; set; }
        public decimal? DividendEquivalentUnits { get; set; }
        public decimal Vested { get; set; }
        public decimal Unvested { get; set; }
        public decimal Cancelled { get; set; }
        public DateTime? RecordDate { get; set; }
        public int DeuPecision { get; set; }
        public bool IsScheduleEditable { get; set; }

        public string DEVestMethod { get; set; }
        public List<DateTime> VestingScheduleAsOfDates { get; set; }

        public decimal TotalSegmentShares { get; set; }
        public List<DEVestingSegment> DEVestingSegments { get; set; }

        public DEUVestingScheduleDetails()
        {
            DEVestingSegments = new List<DEVestingSegment>();
            VestingScheduleAsOfDates = new List<DateTime>();
        }
    }
}

