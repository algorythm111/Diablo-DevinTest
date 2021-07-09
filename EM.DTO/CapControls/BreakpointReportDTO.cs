using System;

namespace EM.DTO.CapControls
{
    public class BreakpointReportDTO
    {
        public decimal EnterpriseValue { get; set; }
        public decimal PricePerShare { get; set; }
        public string SeriesName { get; set; }
        public string Description { get; set; }
        public bool IsAPFApplied { get; set; }
        public bool IsVestMultipleApplied { get; set; }
    }
}
