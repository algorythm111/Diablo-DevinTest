using EM.DTO.Dividend;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace EM.BusinessLogic.Dividends
{
    public class DEUTransferVestingSchedule
    {
        public decimal AwardId { get; set; }
        public List<DateTime> VestingScheduleAsOfDates { get; set; }
        public List<DEVestingSegment> DEVestingSegments { get; set; }
    }
}