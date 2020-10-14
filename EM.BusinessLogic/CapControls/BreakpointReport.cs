using System;

namespace EM.BusinessLogic.CapControls
{
    public class BreakpointReport

    {
        public decimal EnterpriseValue { get; set; }
        public double PricePerShare { get; set; }
        public string SeriesName { get; set; }
        public string Description { get; set; }

        public BreakpointReport(decimal enterpriseValue, double pricePerShare, string seriesName, string description)
        {
            EnterpriseValue = enterpriseValue;
            PricePerShare = pricePerShare;
            SeriesName = seriesName;
            Description = description;
        }
    }

}
