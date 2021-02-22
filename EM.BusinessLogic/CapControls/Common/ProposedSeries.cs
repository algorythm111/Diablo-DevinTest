using System;
using System.Collections.Generic;
using EM.BusinessLogic.CapControls.Enum;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.CapControls.Common
{
	public class ProposedSeries
	{
		public string SeriesName { get; set; }
		public string SecurityTypeName { get; set; }
		public SecurityIssueTypes SecurityType { get; set; } //SecurityIssueTypes enum
		public int SecurityTypeID { get { return (int)SecurityType; } }
		public string SecuritySeriesID { get; set; }
		public Guid SecuritySeriesGUID { get; set; }
		public bool MarkedRemoved { get; set; }
		public bool IsExisting { get; set; }
		public int? ScenarioID { get; set; }
		public ProposedSeries()
		{
		}
		public ProposedSeries(string _seriesName, string _securityTypeName, string _securitySeriesID, SecurityIssueTypes _securityType, bool _isExisting, Guid _securitySeriesGUID)
		{
			SeriesName = _seriesName;
			SecurityTypeName = _securityTypeName;
			SecuritySeriesID = _securitySeriesID;
			SecuritySeriesGUID = _securitySeriesGUID;
			SecurityType = _securityType;
			IsExisting = _isExisting;
		}

		[Transaction]
		public ProposedSeries DeepCopy()
		{
			ProposedSeries copy = new ProposedSeries();

			copy.SeriesName = this.SeriesName;
			copy.SecurityTypeName = this.SecurityTypeName;
			copy.SecurityType = this.SecurityType;
			copy.SecuritySeriesID = this.SecuritySeriesID;
			copy.SecuritySeriesGUID = this.SecuritySeriesGUID;
			copy.MarkedRemoved = this.MarkedRemoved;
			copy.ScenarioID = this.ScenarioID;
			copy.IsExisting = this.IsExisting;

			return copy;
		}

		[Transaction]
		public void Save(int clientID)
		{
			// Get the list of proposed series from the database
			DataAccess da = new DataAccess();
			Dictionary<string, object> paramList = new Dictionary<string, object>();

			if (MarkedRemoved)
			{
				paramList.Add("@nClientID", clientID);
				paramList.Add("@nSecuritySeriesID", SecuritySeriesID);
				paramList.Add("@nScenarioID", ScenarioID);

				da.ExecuteQuery("spDeleteOutcomeScenarioSeries", paramList, false);
			}
			else
			{
				paramList.Add("@nClientID", clientID);
				paramList.Add("@nSecuritySeriesID", SecuritySeriesID);
				paramList.Add("@nScenarioID", ScenarioID);

				da.ExecuteQuery("spEditOutcomeScenarioSeries", paramList, false);
			}
		}
	}
}