using System;
using System.Collections.Generic;

namespace EM.BusinessLogic.CapControls
{
	public class OutcomeScenarioCarveOut
	{
		public int ClientID { get; set; }
		public int? ScenarioID { get; set; }
		public int CarveOutID { get; set; }
		public decimal? CustomAmount { get; set; }
		public string Description { get; set; }
		public string SeriesName { get; set; }
		public decimal? PercentCustom { get; set; }
		public decimal? PercentCustomDisplay { get; set; }
		public decimal? FixedAmount { get; set; }
		public decimal? PercentEV { get; set; }
		public string CODesc { get; set; }
		public decimal TotalAdjustment { get; set; }
		public decimal AllocationAmount { get; set; }
		public bool IsProposed { get; set; }
		public bool IsExisting { get; set; }
		public bool IsOverride { get; set; }
		public int SecuritySeriesID { get; set; }
		public byte COType { get; set; } //CarveoutType enum
		public byte COVType { get; set; } //CarveoutVariesType enum
		public List<CarveoutRange> Ranges { get; set; }
		public List<int> IncludeSeries { get; set; }
		public bool IsLiquidation { get; set; }
	}
}
