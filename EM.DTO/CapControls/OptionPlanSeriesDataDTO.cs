using System;

namespace EM.DTO.CapControls
{
    public class OptionPlanSeriesDataDTO
    {
        public string ExternalSecuritySeriesKey { get; set; }
        public string SeriesName { get; set; }
        public int StockOptionPlanId { get; set; }
        public int CompanyId { get; set; }
        public int AuthorizedSharesAllPlans { get; set; }
        public DateTime TerminationDate { get; set; }
    }
}
