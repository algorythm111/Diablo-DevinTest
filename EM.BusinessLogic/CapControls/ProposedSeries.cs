using System;

namespace EM.BusinessLogic.CapControls
{
	public class ProposedSeries
	{
		public string SeriesName { get; set; }
		public string SecurityTypeName { get; set; }
		public byte SecurityType { get; set; } //SecurityIssueTypes enum
		public int SecurityTypeID { get { return (int)SecurityType; } }
		public int SecuritySeriesID { get; set; }
		public Guid SecuritySeriesGUID { get; set; }
		public bool MarkedRemoved { get; set; }
		public bool IsExisting { get; set; }
		public int? ScenarioID { get; set; }
	}
}
