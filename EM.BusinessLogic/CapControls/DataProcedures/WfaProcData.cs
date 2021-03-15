using EM.BusinessLogic.CapControls.ClientData;
using EM.BusinessLogic.CapControls.Common.AnalyticsCalc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using EM.BusinessLogic.CapControls.Enum;

namespace EM.BusinessLogic.CapControls.DataProcedures
{
	public class WfaProcData : DataProceduresBase
	{
		public WfaProcData(int clientId, int capTableVesionId) : this(clientId, null, capTableVesionId) { }
		public WfaProcData(int clientId, AllClientData data, int capTableVesionId) : base(clientId, data, capTableVesionId) { }
		public List<CarveOutData> spGetClientOutcomeScenarioCarveOut(bool wizardMode, int? scenarioId = null)
		{

			ClientData.PullData(ProcedureNames.spGetClientOutcomeScenarioCarveOut);

			var carveOut = ClientData.v_cc_carve_out_with_proposedData
				.Join(
					ClientData.v_cc_security_series_with_proposedData,
					co => co.SecuritySeriesID,
					ss => ss.SecuritySeriesID,
					(co, ss) => new CarveOutData()
					{
						CarveOutID = co.CarveOutID,
						SecuritySeriesID = co.SecuritySeriesID,
						FixedAmount = co.FixedAmount,
						PercentEV = co.PercentEV,
						PercentCustom = co.PercentCustom,
						DescCustom = co.DescCustom,
						SecDesc = ss.Name,
						IsOverride = ss.Override,
						IsProposed = ss.Proposed,
						IsExisting = ss.Existing,
						OverridenSecuritySeriesID = null,
						Amount = null,
						COType = co.COType,
						VariesType = co.VariesType
					}).ToList();

			//	If we don't have a scenario ID, get rid of all the proposed and override carve-outs.
			//	We only want to return the real security series.
			if (scenarioId == null)
				carveOut.RemoveAll(co =>
					co.IsOverride ||
					(co.IsProposed &&
					!co.IsExisting));   //	Keep the series that are "real" in the modeling tool
										//	Specific scenario
			else
			{
				//	Get rid of proposed carve-outs that are not assigned to this scenario
				carveOut.RemoveAll(co =>
					co.IsProposed &&
					!co.IsExisting &&   //	Keep the series that are "real" in the modeling tool
					!ClientData.v_cc_clientoutcomescenarioseriesData.Any(coss =>
						coss.ScenarioID == scenarioId &&
						coss.SecuritySeriesID == co.SecuritySeriesID));

				//	Delete overriden carve-outs that aren't assigned to this scenario
				carveOut.RemoveAll(co =>
					co.IsOverride &&
					!ClientData.v_cc_ClientOutcomeScenarioOverrideData.Any(coso =>
						coso.ScenarioID == scenarioId &&
						coso.OvrSecuritySeriesID == co.SecuritySeriesID));

				//TODO: Ramya - Commented the below 2 sections since ClientOutcomeScenarioOverrideData and ClientOutcomeScenarioCarveOutData not in EM
				//	Set the user-inputted carve-out amount
				//carveOut
				//	.Join(
				//		ClientData.ClientOutcomeScenarioCarveOutData,
				//		co => co.CarveOutID,
				//		coso => coso.CarveOutID,
				//		(co, coso) => new { co, coso })
				//	.ToList()
				//	.ForEach(j => j.co.Amount = j.coso.Amount);

				////	Set the overridenSecuritySeriesID for the overriden carve-outs
				//carveOut.Where(co => co.IsOverride)
				//	.Join(
				//		ClientData.ClientOutcomeScenarioOverrideData
				//			.Where(coso => coso.ScenarioID == scenarioId),
				//		co => co.SecuritySeriesID,
				//		coso => coso.OvrSecuritySeriesID,
				//		(co, coso) => new { co, coso })
				//	.ToList()
				//	.ForEach(j => j.co.OverridenSecuritySeriesID = j.coso.OrgSecuritySeriesID);

				//	If we're not in wizard mode, delete real series that have been overridden
				if (!wizardMode)
					carveOut.RemoveAll(co => carveOut.Any(co2 =>
						co2.IsOverride && co2.OverridenSecuritySeriesID == co.SecuritySeriesID));

			}

			return carveOut;
		}
		public List<OutcomeScenarioOverrides> spGetOutcomeScenarioOverrides(int? scenarioId = null)
		{

			ClientData.PullData(ProcedureNames.spGetOutcomeScenarioOverrides);

			var cosoDict = (scenarioId.HasValue
				? ClientData.v_cc_ClientOutcomeScenarioOverrideData.Where(coso => coso.ScenarioID == scenarioId.Value).Select(coso => coso.OrgSecuritySeriesID)
				: new string[0]).Distinct().ToDictionary(k => k);

			var data = ClientData.v_cc_securityseriesData.Where(ss =>
				(!ss.Proposed || ss.Existing) &&
				!ss.Override &&
				!cosoDict.ContainsKey(ss.SecuritySeriesID))
				.Join(
					ClientData.ems_cc_security_issue_typeData,
					ss => ss.SecurityIssueTypeID,
					sit => sit.SecurityIssueTypeID,
					(ss, sit) => new { ss, sit })
				.LeftJoin(
					ClientData.v_cc_preferredData,
					j => j.ss.SecuritySeriesID,
					p => p.SecuritySeriesID,
					(j, p) => new { j.ss, j.sit, p })
				.Select(j => new OutcomeScenarioOverrides()
				{
					ScenarioID = null,
					OrgSecID = j.ss.SecuritySeriesID,
					//OrgSecGUID = j.ss.SecuritySeriesGUID,
					OrgName = j.ss.Name,
					OvrSecID = null,
					OvrSecGUID = null,
					OvrName = null,
					SecurityIssueTypeName = j.sit.SecurityIssueTypeName,
					SecurityIssueTypeID = (SecurityIssueTypes)j.ss.SecurityIssueTypeID,
					SecurityIssueMacroTypeID = (SecurityMacTypes)j.sit.SecurityIssueMacroTypeID,
					PreferredClosedDateSort = j.p != null ? j.p.ClosedDate : MinDate
				});

			if (scenarioId.HasValue)
			{
				var union = ClientData.v_cc_ClientOutcomeScenarioOverrideData.Where(cso => cso.ScenarioID == scenarioId.Value)
					.Join(
						ClientData.v_cc_security_series_with_proposedData,
						cso => cso.OrgSecuritySeriesID,
						ss1 => ss1.SecuritySeriesID,
						(cso, ss1) => new { cso, ss1 })
					.Join(
						ClientData.v_cc_security_series_with_proposedData,
						j => j.cso.OvrSecuritySeriesID,
						ss2 => ss2.SecuritySeriesID,
						(j, ss2) => new { j.cso, j.ss1, ss2 })
					.Join(
						ClientData.ems_cc_security_issue_typeData,
						j => j.ss1.SecurityIssueTypeID,
						sit => sit.SecurityIssueTypeID,
						(j, sit) => new { j.cso, j.ss1, j.ss2, sit })
					.LeftJoin(
						ClientData.v_cc_preferred_with_proposedData,
						j => j.ss1.SecuritySeriesID,
						p => p.SecuritySeriesID,
						(j, p) => new { j.cso, j.ss1, j.ss2, j.sit, p })
					.Select(j => new OutcomeScenarioOverrides()
					{
						ScenarioID = j.cso.ScenarioID,
						OrgSecID = j.ss1.SecuritySeriesID,
						//OrgSecGUID = j.ss1.SecuritySeriesGUID,
						OrgName = j.ss1.Name,
						OvrSecID = j.ss2.SecuritySeriesID,
						//OvrSecGUID = j.ss2.SecuritySeriesGUID,
						OvrName = j.ss2.Name,
						SecurityIssueTypeName = j.sit.SecurityIssueTypeName,
						SecurityIssueTypeID = (SecurityIssueTypes)j.ss1.SecurityIssueTypeID,
						SecurityIssueMacroTypeID = (SecurityMacTypes)j.sit.SecurityIssueMacroTypeID,
						PreferredClosedDateSort = j.p != null ? j.p.ClosedDate : MinDate
					});
				data = data.Concat(union);
			}

			return data.OrderBy(oso => oso.SecurityIssueMacroTypeID)
				.ThenBy(oso => oso.SecurityIssueTypeID)
				.ThenBy(oso => oso.PreferredClosedDateSort)
				.ThenBy(oso => oso.OrgName)
				.ToList();
		}
		public ClientOutcomeScenarioInfo spGetClientOutcomeScenario(int? scenarioId, Guid? scenarioGuid)
		{
			//	If neither is valid, return null
			if (scenarioId == null && scenarioGuid == null)
				return null;

			ClientData.PullData(ProcedureNames.spGetClientOutcomeScenario);

			//	Get the scenario record
			ClientOutcomeScenarioTable cosRecord = ClientData.v_cc_outcome_scenarioData.Where(x => x.ScenarioID == scenarioId).FirstOrDefault();			

			//	If no record, return empty result
			if (cosRecord == null)
				return null;

			//	If GUID was passed get the Id
			if (scenarioId == null)
				scenarioId = cosRecord.ScenarioID;

			//	Create item
			var item = new ClientOutcomeScenarioInfo()
			{
				ScenarioID = cosRecord.ScenarioID,
				ScenarioDescription = cosRecord.ScenarioDescription,
				EnterpriseValue = cosRecord.EnterpriseValue,
				CloseDate = cosRecord.CloseDate,
				//CreatedBy = cosRecord.CreatedBy,
				//PoAuthorizedShares = cosRecord.PoAuthorizedShares,
				ClientAuthorizedShares = ClientData.v_cc_clientData.First().TotalOptionsAuthorized,
				//ScenarioGUID = cosRecord.ScenarioGUID,
				//UserGroupID = cosRecord.UserGroupID
			};

			//	Set user information (if available)
			//var userRecord = ClientData.MembershipUsersData.FirstOrDefault(u => u.UserId == cosRecord.CreatedBy);
			//if (userRecord != null)
			//{
			//	item.CreatedByUserName = userRecord.UserName;
			//	var clientUser = ClientData.v_cc_client_userData.FirstOrDefault(cu => cu.UserID == userRecord.UserId);
			//	if (clientUser != null)
			//		item.CreatedByInternalAdmin = clientUser.InternalAdmin;
			//}

			//	Create a dictionary of OrgSecuritySeriesID from ClientOutcomeScenarioOverride joined to ClientOutcomeScenarioCarveOut
			//	with null Amount
			//Ramya - Commenting since overrides and scenarioCarveout are not applicable to EM
			//var coOvr = ClientData.ClientOutcomeScenarioOverrideData
			//	.Where(coso => coso.ScenarioID == scenarioId)
			//	.Join(
			//		ClientData.ClientOutcomeScenarioCarveOutData
			//			.Where(cosco => cosco.Amount == null),
			//		coso => coso.ScenarioID,
			//		cosco => cosco.ScenarioID,
			//		(coso, cosco) => coso.OrgSecuritySeriesID)
			//		.Distinct()
			//		.ToDictionary(k => k);

			//	Any Invalid carve-outs?
			//if (ClientData.ClientOutcomeScenarioCarveOutData
			//	.Where(cosco => cosco.ScenarioID == scenarioId && cosco.Amount == null)
			//	.Join(
			//		ClientData.v_cc_carve_outData,
			//		cosco => cosco.CarveOutID,
			//		co => co.CarveOutID,
			//		(cosco, co) => co.SecuritySeriesID)
			//	.Any(id => !coOvr.ContainsKey(id)))
			//	item.InvalidCarveOuts = true;

			return item;
		}
		public List<SeriesOptionPlan> spGetSeriesOptionPlan(string securitySeriesId)
		{
			ClientData.PullData(ProcedureNames.spGetSeriesOptionPlan);

			var c = ClientData.v_cc_clientData.First();

			var data = ClientData.v_cc_OptionPlanWithProposedData
				.Where(op => op.SecuritySeriesID == securitySeriesId)
				.Join(
					ClientData.v_cc_security_series_with_proposedData,
					op => op.SecuritySeriesID,
					ss => ss.SecuritySeriesID,
					(op, ss) => new SeriesOptionPlan()
					{
						SecuritySeriesID = op.SecuritySeriesID,
						ConvertsIntoSeriesID = op.ConvertsIntoSeriesID,
						ExerciseExpiration = op.ExerciseExpiration,
						IsISO = op.IsISO,
						IsNQSO = op.IsNQSO,
						AllowRestricted = op.AllowRestricted,
						AllowCancelWhenExpired = op.AllowCancelWhenExpired,
						AllowExerciseBeforeVested = op.AllowExerciseBeforeVested,
						AllowExercisePostExpiration = op.AllowExercisePostExpiration,
						DaysAfterTermination = op.DaysAfterTermination,
						IsCurrentPlan = op.IsCurrentPlan,
						PlanTerminationDate = op.PlanTerminationDate,
						ExpirationEnteredAsYears = op.ExpirationEnteredAsYears,
						TotalOptionsAuthorized = c.TotalOptionsAuthorized,
						SeriesName = ss.Name,
						OptionGrantTypeID = (OptionGrantType?)op.OptionGrantTypeID,
						TrackAuthorizedOverTime = c.TrackAuthorizedOverTime
					})
				.ToList();

			return data;
		}
		public List<OutcomeScenarioSeries> spGetOutcomeScenarioSeries(int scenarioId)
		{
			if (scenarioId == -99)
				return new List<OutcomeScenarioSeries>();

			ClientData.PullData(ProcedureNames.spGetOutcomeScenarioSeries);

			var data = ClientData.v_cc_clientoutcomescenarioseriesData
				.Where(css => css.ScenarioID == scenarioId)
				.Join(
					ClientData.v_cc_security_series_with_proposedData,
					css => css.SecuritySeriesID,
					ss => ss.SecuritySeriesID,
					(css, ss) => new { css, ss })
				.Join(
					ClientData.ems_cc_security_issue_typeData,
					j => j.ss.SecurityIssueTypeID,
					sit => sit.SecurityIssueTypeID,
					(j, sit) => new OutcomeScenarioSeries()
					{
						SecuritySeriesID = j.ss.SecuritySeriesID,
						//SecuritySeriesGUID = j.ss.SecuritySeriesGUID,
						Name = j.ss.Name,
						SecurityIssueTypeName = sit.SecurityIssueTypeName,
						SecurityIssueTypeID = (SecurityIssueTypes)j.ss.SecurityIssueTypeID,
						IsExisting = j.ss.Existing
					})
				.ToList();

			return data;
		}
		public List<ControlledParty> spGetAllControlledParties()
		{
			return new List<ControlledParty>();
			//TODO:  Think this is not needed.  So commenting.  check it.
			//ClientData.PullData(ProcedureNames.spGetAllControlledParties);

			////var calcProcs = new AnalyticsCalculation.CalcProcedures(ClientId, ClientData, CapTableVersionId);
			//var calcProcs = new AnalyticsCalculation.CalcProcedures(ClientId, ClientData, CapTableVersionId);

			//var data = ClientData.ClientAffiliateControllingPartyData
			//	.Join(
			//		ClientData.v_cc_client_affiliateData,
			//		cp => cp.ControlledPartyAffiliateID,
			//		ca => ca.AffiliateID,
			//		(cp, ca) => new ControlledParty()
			//		{
			//			AffiliateId = cp.AffiliateID,
			//			ControlledAffiliateId = cp.ControlledPartyAffiliateID,
			//			InvestorName = calcProcs.fnGetFullName(ca.EntityName, ca.FirstName, ca.MiddleName, ca.LastName, ca.Suffix)
			//		})
			//	.ToList();

			//return data;

		}

	}
	public class CarveOutData
	{
		public int CarveOutID { get; set; } //	0
		public string SecuritySeriesID { get; set; }   //	1
		public decimal? FixedAmount { get; set; }   //	2
		public decimal? PercentEV { get; set; } //	3
		public decimal? PercentCustom { get; set; } //	4
		public string DescCustom { get; set; }  //	5
		public string SecDesc { get; set; } //	6
		public bool IsOverride { get; set; }    //	7
		public bool IsProposed { get; set; }    //	8
		public bool IsExisting { get; set; }    //	9
		public string OverridenSecuritySeriesID { get; set; } //	10
		public decimal? Amount { get; set; }    //	11
		public byte COType { get; set; }    //	12
		public byte VariesType { get; set; }    //	13
		public override string ToString()
		{
			//	Create decimal formats
			string d4 = Utility.DecimalFormat(4);
			string d12 = Utility.DecimalFormat(12);

			//	0-based "id's" of properties that will need decimal format
			var d4List = new int[] { 2, 14 }.Select(id => new SpecialFormat(id, d4));
			var d12List = new int[] { 3, 4, 11 }.Select(id => new SpecialFormat(id, d12));

			//	Concatenate the format list
			var formatList = d4List.Concat(d12List).ToArray();

			//	Build format string
			string format = Utility.BuildFormatString(14, formatList);
			return string.Format(format,
				CarveOutID, SecuritySeriesID, FixedAmount, PercentEV, PercentCustom, DescCustom, SecDesc, IsOverride, IsProposed, IsExisting, OverridenSecuritySeriesID, Amount, COType, VariesType);
		}
	}
	public class OutcomeScenarioOverrides
	{
		public int? ScenarioID { get; set; }    // 0
		public string OrgSecID { get; set; }   // 1
		public Guid OrgSecGUID { get; set; }    // 2
		public string OrgName { get; set; } // 3
		public string OvrSecID { get; set; }  // 4
		public Guid? OvrSecGUID { get; set; }   // 5
		public string OvrName { get; set; } // 6
		public string SecurityIssueTypeName { get; set; }   // 7
		public SecurityIssueTypes SecurityIssueTypeID { get; set; } // 8
		public SecurityMacTypes SecurityIssueMacroTypeID { get; set; }  // 9
		public DateTime PreferredClosedDateSort { get; set; }   // 10
		public override string ToString()
		{
			//	Build format string
			string format = Utility.BuildFormatString(11);
			return string.Format(format,
				ScenarioID, OrgSecID, OrgSecGUID, OrgName, OvrSecID, OvrSecGUID, OvrName, SecurityIssueTypeName,
				(byte)SecurityIssueTypeID, (byte)SecurityIssueMacroTypeID, PreferredClosedDateSort);
		}
	}
	public class ClientOutcomeScenarioInfo
	{
		public int ScenarioID { get; set; } // 0
		public string ScenarioDescription { get; set; } // 1
		public decimal EnterpriseValue { get; set; }    // 2
		public DateTime CloseDate { get; set; } // 3
		public Guid CreatedBy { get; set; } // 4
		public decimal? PoAuthorizedShares { get; set; }    // 5
		public decimal? ClientAuthorizedShares { get; set; }    // 6
		public string CreatedByUserName { get; set; }   // 7
		public bool CreatedByInternalAdmin { get; set; }    // 8
		public Guid ScenarioGUID { get; set; }  // 9
		public int? UserGroupID { get; set; }   // 10
		public bool InvalidCarveOuts { get; set; }  // 11
		public override string ToString()
		{

			//	Create decimal formats
			string d12 = Utility.DecimalFormat(12);

			//	0-based "id's" of properties that will need decimal format
			var d12List = new int[] { 2, 5, 6 }.Select(id => new SpecialFormat(id, d12));

			//	Concatenate the format list
			var formatList = d12List.ToArray();

			//	Build format string
			string format = Utility.BuildFormatString(12, formatList);
			return string.Format(format,
				ScenarioID, ScenarioDescription, EnterpriseValue, CloseDate, CreatedBy, PoAuthorizedShares, ClientAuthorizedShares,
				CreatedByUserName, CreatedByInternalAdmin, ScenarioGUID, UserGroupID, InvalidCarveOuts);
		}
	}
	public class SeriesOptionPlan
	{
		public string SecuritySeriesID { get; set; }   // 0
		public string ConvertsIntoSeriesID { get; set; }   // 1
		public short ExerciseExpiration { get; set; }   // 2
		public bool IsISO { get; set; } // 3
		public bool IsNQSO { get; set; }    // 4
		public bool AllowRestricted { get; set; }   // 5
		public bool AllowCancelWhenExpired { get; set; }    // 6
		public bool AllowExerciseBeforeVested { get; set; } // 7
		public bool AllowExercisePostExpiration { get; set; }   // 8
		public short DaysAfterTermination { get; set; } // 9
		public bool IsCurrentPlan { get; set; } // 10
		public DateTime PlanTerminationDate { get; set; }   // 11
		public bool ExpirationEnteredAsYears { get; set; }  // 12
		public decimal? TotalOptionsAuthorized { get; set; }    // 13
		public string SeriesName { get; set; }  // 14
		public OptionGrantType? OptionGrantTypeID { get; set; } // 15
		public bool TrackAuthorizedOverTime { get; set; }   // 16
		public override string ToString()
		{
			//	Create decimal formats
			string d12 = Utility.DecimalFormat(12);

			//	0-based "id's" of properties that will need decimal format
			var d12List = new int[] { 13 }.Select(id => new SpecialFormat(id, d12));

			//	Concatenate the format list
			var formatList = d12List.ToArray();

			//	Build format string
			string format = Utility.BuildFormatString(17, formatList);
			return string.Format(format,
				SecuritySeriesID, ConvertsIntoSeriesID, ExerciseExpiration, IsISO, IsNQSO, AllowRestricted,
				AllowCancelWhenExpired, AllowExerciseBeforeVested, AllowExercisePostExpiration,
				DaysAfterTermination, IsCurrentPlan, PlanTerminationDate, ExpirationEnteredAsYears,
				TotalOptionsAuthorized, SeriesName, (byte?)OptionGrantTypeID, TrackAuthorizedOverTime);
		}
	}
	public class OutcomeScenarioSeries
	{
		public string SecuritySeriesID { get; set; }   // 0
		public Guid SecuritySeriesGUID { get; set; }    // 1
		public string Name { get; set; }    // 2
		public string SecurityIssueTypeName { get; set; }   // 3
		public SecurityIssueTypes SecurityIssueTypeID { get; set; } // 4
		public bool IsExisting { get; set; }    // 5
		public override string ToString()
		{
			//	Build format string
			string format = Utility.BuildFormatString(6);
			return string.Format(format,
				SecuritySeriesID, SecuritySeriesGUID, Name, SecurityIssueTypeName, (byte)SecurityIssueTypeID, IsExisting);
		}
	}
	public class ControlledParty
	{
		public int AffiliateId { get; set; }
		public int ControlledAffiliateId { get; set; }
		public string InvestorName { get; set; }
		public override string ToString()
		{
			//	Build format string
			string format = Utility.BuildFormatString(3);
			return string.Format(format, AffiliateId, ControlledAffiliateId, InvestorName);
		}
	}
}