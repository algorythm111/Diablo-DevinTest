using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Securities
{
    public class EMS_INTEREST_RATE_SCHEDULE
    {
        [Key]
        public int InterestRateScheduleId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public decimal InterestRate { get; set; }
        public decimal SecurityId { get; set; }
        public virtual EmsSeedCapital SeedCapital { get; set; }
    }
}
