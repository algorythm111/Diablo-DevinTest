using System;

namespace EM.BusinessLogic.CapControls
{
	public class SecuritySeriesOverride
	{
		public int OriginalID { get; set; }
		public Guid OriginalGUID { get; set; }
		public string OriginalName { get; set; }
		public int? OverrideID { get; set; }
		public Guid? OverrideGUID { get; set; }
		public string OverrideName { get; set; }
		public int? ScenarioID { get; set; }
		public string SecurityIssueTypeName { get; set; }
		public byte SecurityType { get; set; } //enum
		public int SecurityTypeID { get { return (int)SecurityType; } }
		public int SecuritySeriesID { get; set; }

	}
}
