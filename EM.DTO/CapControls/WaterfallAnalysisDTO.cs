using System;
using System.Collections.Generic;

namespace EM.DTO.CapControls
{
    public class WaterfallAnalysisDTO
    {
        public string SeriesName { get; set; }
        public List<SeriesDataDTO> SeriesData { get; set; }
        public decimal Liquidation { get; set; }
        public bool IsAPFApplied { get; set; }
        public bool IsVestTriggerMultipleOnAnyExercise { get; set; }
    }

    public class SeriesDataDTO
    {
        public decimal Outcome { get; set; } //Y Axis Value for the chart
        public int CalcDecision { get; set; } //Dont know what this is -- 
        public decimal EnterpriseValue { get; set; }    //X Axis Value -- comes from ChartData.EV
        public decimal InvCostBasis { get; set; }
        public decimal PricePerShare { get; set; }
        public bool FromWar { get; set; }
        public bool FromCon { get; set; }
        public decimal Shares { get; set; }
        public decimal TotalShares { get; set; }
        public decimal Mult { get; set; }
    }
}
