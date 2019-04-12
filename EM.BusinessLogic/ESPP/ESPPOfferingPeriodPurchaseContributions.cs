using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.ESPP.Enums;

namespace EM.BusinessLogic.ESPP
{
    public class ESPPOfferingPeriodPurchaseContributions
    {
        public decimal? DiscountRate { get; set; }
        public TerminationContributionTreatment? TerminationContributionTreatment { get; set; }
        public decimal? OfferingShareLimit { get; set; }
        public decimal? PurchaseShareLimit { get; set; }
        public decimal? PurchaseTotalCashLimit { get; set; }
        public decimal? SingleCashContributionLimit { get; set; }
        public decimal? AggregateShareLimit { get; set; }
        public int? AnnualSharesLimit { get; set; }
        public decimal? AnnualCashContributionLimit { get; set; }
        public string CalendarFiscalYear { get; set; }
    }
}
