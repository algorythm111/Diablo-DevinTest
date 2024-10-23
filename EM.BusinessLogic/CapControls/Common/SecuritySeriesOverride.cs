using System;
using System.Collections.Generic;
using EM.BusinessLogic.CapControls.Enum;
using Datadog.Trace.Annotations;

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
		public SecurityIssueTypes SecurityType { get; set; } //SecurityIssueTypes enum
		public int SecurityTypeID { get { return (int)SecurityType; } }
		public int SecuritySeriesID { get; set; }

		[Trace]
		public void Save(int clientID)
		{
			if (OverrideID != null)
			{
				DataAccess dt = new DataAccess();
				Dictionary<string, object> paramList = new Dictionary<string, object>();
				paramList.Add("@nClientID", clientID);
				paramList.Add("@nScenarioID", ScenarioID);
				paramList.Add("@nOrgSecID", OriginalID);
				paramList.Add("@nOvrSecID", OverrideID);

				dt.ExecuteQuery("spEditOutcomeScenarioOverride", paramList, false);
			}
		}

	}
}
