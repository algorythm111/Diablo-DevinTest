using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.CapControls
{
    public class VestingScheduleObjectData
    {
        public string InvestorName { get; set; }
        public string ExternalVestingScheduleKey { get; set; }
        public string ScheduleName { get; set; }
        public DateTime VestAsOfDate { get; set; }
        public int NumberOfSharesVested { get; set; }
    }
}
