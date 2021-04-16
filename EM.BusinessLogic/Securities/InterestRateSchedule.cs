using EM.BusinessLogic.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Securities
{
    /// <summary>
    ///  Represents a variable interest rate schedule associated with a security.
    /// </summary>
    public class InterestRateSchedule : BaseEntity
    {
        public int InterestRateScheduleId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public decimal InterestRate { get; set; }
        public int SecurityId { get; set; }
    }
}
