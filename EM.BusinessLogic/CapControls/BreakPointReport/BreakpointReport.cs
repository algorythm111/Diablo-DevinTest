using System;

namespace EM.BusinessLogic.CapControls
{
    public class BreakpointReport

    {
        public decimal EnterpriseValue { get; set; }
        public decimal PricePerShare { get; set; }
        public string SeriesName { get; set; }
        public string Description { get; set; }
        public bool IsAPFApplied { get; set; }
        public bool IsVestMultipleApplied { get; set; }

        public BreakpointReport(decimal enterpriseValue, decimal pricePerShare, string seriesName, string description, bool isAPFApplied, bool isVestMultipleApplied)
        {
            EnterpriseValue = enterpriseValue;
            PricePerShare = pricePerShare;
            SeriesName = seriesName;
            Description = description;
            IsAPFApplied = isAPFApplied;
            IsVestMultipleApplied = isVestMultipleApplied;
        }

        public BreakpointReport()
        {
        }
    }

}
