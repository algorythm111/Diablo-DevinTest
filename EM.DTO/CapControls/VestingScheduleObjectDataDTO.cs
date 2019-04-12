using System;

namespace EM.DTO.CapControls
{
    public class VestingScheduleObjectDataDTO
    {
        public string InvestorName { get; set; }
        public string ExternalVestingScheduleKey { get; set; }
        public string ScheduleName { get; set; }
        public DateTime VestAsOfDate { get; set; }
        public int NumberOfSharesVested { get; set; }
    }
}
