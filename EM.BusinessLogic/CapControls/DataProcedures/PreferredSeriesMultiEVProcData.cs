using EM.BusinessLogic.CapControls.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.CapControls.DataProcedures
{
	public class PreferredSeriesMultiEVProcData : DataProceduresBase
	{
		public PreferredSeriesMultiEVProcData(int clientId) : base(clientId, 0) { }
		public PreferredSeriesMultiEVProcData(int clientId, AllClientData data) : base(clientId, data, 0) { }
		public List<PreferredSeriesMultiEV> spGetPreferredSeriesMultiEV(Guid? scenarioGUID)
		{
			ClientData.PullData(ProcedureNames.spGetPreferredSeriesMultiEV);
			var scenarioData = ClientData.v_cc_outcome_scenarioData.FirstOrDefault(); // d => d.ScenarioID == scenarioGUID);
			var scenarioId = scenarioData != null ? (int?)scenarioData.ScenarioID : null;

			//	Create dictionaries for Exists/Not Exists
			var outcomeScenarioOverrideData = ClientData.v_cc_ClientOutcomeScenarioOverrideData//.ClientOutcomeScenarioOverrideData
				.Where(coso => coso.ScenarioID == scenarioId)
				.Select(coso => new { coso.OrgSecuritySeriesID, coso.OvrSecuritySeriesID })
				.ToList();
			var outcomeOverridesOrg = outcomeScenarioOverrideData
				.Select(coso => coso.OrgSecuritySeriesID)
				.Distinct()
				.ToDictionary(id => id);
			var outcomeScenarioSeries = ClientData.v_cc_clientoutcomescenarioseriesData//.ClientOutcomeScenarioSeriesData
				.Where(coss => coss.ScenarioID == scenarioId)
				.Select(coss => coss.SecuritySeriesID)
				.Distinct()
				.ToDictionary(id => id);

			var baseData = ClientData.v_cc_securityseriesData
				.Where(ss => (SecurityIssueTypes)ss.SecurityIssueTypeID != SecurityIssueTypes.Debt &&
					!ss.Proposed && !ss.Override && !outcomeOverridesOrg.ContainsKey(ss.SecuritySeriesID))
				.Join(
					ClientData.ems_cc_security_issue_typeData,
					ss => ss.SecurityIssueTypeID,
					sit => sit.SecurityIssueTypeID,
					(ss, sit) => new PreferredSeriesMultiEV()
					{
						//SecuritySeriesGUID = null, //ss.SecuritySeriesGUID,
						Name = ss.Name,
						SecuritySeriesID = ss.SecuritySeriesID,
						SecurityIssueTypeID = (SecurityIssueTypes)ss.SecurityIssueTypeID,
						SecurityIssueMacroTypeID = (SecurityMacTypes)sit.SecurityIssueMacroTypeID
					});

			var overrides = ClientData.v_cc_security_series_with_proposedData
				.Where(ss => (SecurityIssueTypes)ss.SecurityIssueTypeID != SecurityIssueTypes.Debt)
				.Join(
					ClientData.ems_cc_security_issue_typeData,
					ss => ss.SecurityIssueTypeID,
					sit => sit.SecurityIssueTypeID,
					(ss, sit) => new { ss, sit })
				.Join(
					outcomeScenarioOverrideData,
					j => j.ss.SecuritySeriesID,
					coo => coo.OvrSecuritySeriesID,
					(j, coo) => new PreferredSeriesMultiEV()
					{
						//SecuritySeriesGUID = j.ss.SecuritySeriesGUID,
						Name = j.ss.Name,
						SecuritySeriesID = j.ss.SecuritySeriesID,
						SecurityIssueTypeID = (SecurityIssueTypes)j.ss.SecurityIssueTypeID,
						SecurityIssueMacroTypeID = (SecurityMacTypes)j.sit.SecurityIssueMacroTypeID
					});

			var proposed = ClientData.v_cc_security_series_with_proposedData
				.Where(ss => (SecurityIssueTypes)ss.SecurityIssueTypeID != SecurityIssueTypes.Debt && ss.Proposed &&
					outcomeScenarioSeries.ContainsKey(ss.SecuritySeriesID))
				.Join(
					ClientData.ems_cc_security_issue_typeData,
					ss => ss.SecurityIssueTypeID,
					sit => sit.SecurityIssueTypeID,
					(ss, sit) => new PreferredSeriesMultiEV()
					{
						//SecuritySeriesGUID = ss.SecuritySeriesGUID,
						Name = ss.Name,
						SecuritySeriesID = ss.SecuritySeriesID,
						SecurityIssueTypeID = (SecurityIssueTypes)ss.SecurityIssueTypeID,
						SecurityIssueMacroTypeID = (SecurityMacTypes)sit.SecurityIssueMacroTypeID
					});

			return baseData.Concat(overrides).Concat(proposed)
				.OrderBy(d => d.SecurityIssueMacroTypeID).ThenBy(d => d.Name)
				.ToList();
		}
	}

	public class PreferredSeriesMultiEV
	{
		//public Guid SecuritySeriesGUID { get; set; }
		public string Name { get; set; }
		public string SecuritySeriesID { get; set; }
		public SecurityIssueTypes SecurityIssueTypeID { get; set; }
		public SecurityMacTypes SecurityIssueMacroTypeID { get; set; }
		public PreferredSeriesMultiEV Clone()
		{
			return new PreferredSeriesMultiEV()
			{
				//SecuritySeriesGUID = this.SecuritySeriesGUID,
				Name = this.Name,
				SecuritySeriesID = this.SecuritySeriesID,
				SecurityIssueTypeID = this.SecurityIssueTypeID,
				SecurityIssueMacroTypeID = this.SecurityIssueMacroTypeID
			};
		}
		public override string ToString()
		{
			string format = CapControls.Common.AnalyticsCalc.Utility.BuildFormatString(5);
			return string.Format(format, /*SecuritySeriesGUID,*/ Name, SecuritySeriesID, (byte)SecurityIssueTypeID, (byte)SecurityIssueMacroTypeID);
		}
	}

}
