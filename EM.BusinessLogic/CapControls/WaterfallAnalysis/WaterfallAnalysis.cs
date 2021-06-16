using System;
using System.Collections.Generic;

namespace EM.BusinessLogic.CapControls.WaterfallAnalysis
{
    public class WaterfallAnalysis
    {
        public string SeriesName { get; set; }
        public TAEVTypes Type { get; set; }
        public byte SecType { get; set; }
        public string SeriesId { get; set; }
        public List<SeriesData> SeriesData { get; set; }
        public bool IsAPFApplied { get; set; }
        public bool IsVestTriggerMultipleOnAnyExercise { get; set; }
    }

    public class SeriesData
    {
        public decimal Outcome { get; set; } //Y Axis Value for the chart
        public int CalcDecision { get; set; } //TODO:  this should be string.  But changing this to string is causing the batchreporting to fail.
        public decimal EnterpriseValue { get; set; }    //comes from ChartData.EV - x-axis
        public decimal InvCostBasis { get; set; }
		public decimal PricePerShare { get; set; }
		public bool FromWar { get; set; }
		public bool FromCon { get; set; }
        public decimal Shares { get; set; }
        public decimal TotalShares { get; set; }
        public decimal Mult { get; set; }
	}
}
