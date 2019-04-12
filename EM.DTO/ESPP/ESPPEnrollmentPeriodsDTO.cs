using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.ESPP
{
    public class ESPPEnrollmentPeriodsDTO
    {
        public int Id { get; set; }
        public string Prefix { get; set; }
        public decimal? EnrollmentNumber { get; set; }
        public string Description { get; set; }
        public DateTime BeginDate { get; set; }
        public DateTime EndDate { get; set; }
        public string CloseDayCutOffTime { get; set; }
        public int? PurchasePeriodId { get; set; }
        public int OfferingPeriodId { get; set; }
        public string AppliesToPurchasePeriod { get; set; }

    }
}
