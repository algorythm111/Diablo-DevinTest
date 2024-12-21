using System;
using System.Collections.Generic;
using System.Text;
namespace EM.DTO.Dividend
{
    public class DEUTransferVestingScheduleDTO
    {
        public decimal AwardId { get; set; }
        public List<DateTime> VestingScheduleAsOfDates { get; set; }
        public List<DEVestingSegmentDTO> DEVestingSegments { get; set; }
    }
}