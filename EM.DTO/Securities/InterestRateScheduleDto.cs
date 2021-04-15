using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Securities
{
    public class InterestRateScheduleDto
    {
        public int InterestRateScheduleId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public decimal InterestRate { get; set; }
        public decimal SecurityId { get; set; }
    }
}
