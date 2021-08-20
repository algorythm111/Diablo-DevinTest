using System;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.CapControls.Enum;
using EM.BusinessLogic.CapControls.ClientData;
using EM.BusinessLogic.CapControls.AnalyticsCalculation;
using EM.BusinessLogic.CapControls.Common.AnalyticsCalc;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.CapControls.DataProcedures
{
	public class LedgerDetailsProcData : DataProceduresBase
	{
		public LedgerDetailsProcData(int clientId, int capTableVersionId) : base(clientId, capTableVersionId) { }
		public LedgerDetailsProcData(int clientId, AllClientData data, int capTableVersionId) : base(clientId, data, capTableVersionId) { }

		[Transaction]
		public List<LedgerDetails> spGetLedgerDetails(SecurityMacTypes macType, bool isActive = false, int? affiliateID = null, string issueID = null, DateTime? calcDate = null, DateTime? terminationDate = null, int? daysAfterTermination = null, Guid? issueGUID = null, bool hideInclusion = false, int? scenarioID = null)
		{
			ClientData.PullData(ProcedureNames.spGetLedgerDetails);
			DateTime theCalcDate = (calcDate ?? DateTime.Now).Date;

			var cp = new CalcProcedures(ClientId, ClientData, CapTableVersionId);

			if (issueID == null && issueGUID.HasValue && issueGUID.Value != Guid.Empty)
				issueID = ClientData.morphSeriesIssueData.Where(si => si.IssueGUID == issueGUID.Value).First().IssueID;

			cp.spGetSeriesIssueInclusionDatesNew(theCalcDate);
			var vestedUnitsIssueLevel = cp.spGetVestedUnitsIssue(issueID, affiliateID, theCalcDate, scenarioID, terminationDate);

			//	This technique creates an empty List<a> for an anonymous type
			var gIssue = new int[0].Select(i => new
			{
				IssueID = "",
				ExpirationDate = (DateTime?)null,
				ExercisePrice = (decimal?)null,
				TerminationDate = (DateTime?)null,
				OptionGrantTypeID = (byte?)null,
				ExercisedType = (byte?)null,
				CostBasis = (decimal?)null,
				LegalName = (string)null,
				VestTriggerMultiple = (decimal?)null,
				PIUGrantPrice = (decimal?)null
			}).ToList();

			//	Get certificate issue for equity
			if (macType.In(SecurityMacTypes.Equity, SecurityMacTypes.All))
				gIssue.AddRange(ClientData.morphCertificateIssueData.Select(ci => new
				{
					IssueID = ci.IssueID,
					ExpirationDate = (DateTime?)MaxDate,
					ExercisePrice = (decimal?)0,
					TerminationDate = (DateTime?)null,
					OptionGrantTypeID = (byte?)null,
					ExercisedType = (byte?)null,
					CostBasis = ci.CostBasis,
					LegalName = ci.LegalName,
					VestTriggerMultiple = (decimal?)0,
					PIUGrantPrice = (decimal?)0
				}));

			var exerciseTransferLedger = new List<tempExerciseTransferLedger>();
			if (macType.In(SecurityMacTypes.Option, SecurityMacTypes.Warrant, SecurityMacTypes.All, SecurityMacTypes.OptionWarrantStockAppreciationRight))
			{
				exerciseTransferLedger.AddRange(
					ClientData.v_cc_ExerciseTransferLedgerData
						.GroupBy(etl => etl.OldIssueID)
						.Select(g => new tempExerciseTransferLedger()
						{
							IssueID = g.Key,
							UnitsExercised = g.Sum(a => a.UnitsExercised)
						}));
				gIssue.AddRange(
					ClientData.morphGrantIssueData.Select(gi => new
					{
						gi.IssueID,
						gi.ExpirationDate,
						gi.ExercisePrice,
						gi.TerminationDate,
						gi.OptionGrantTypeID,
						ExercisedType = (byte?)null,
						CostBasis = (decimal?)null,
						LegalName = (string)null,
						gi.VestTriggerMultiple,
						gi.PIUGrantPrice
					}));
			}

			var seriesIssuePrefiltered = ClientData.morphSeriesIssueData
				.Where(si => (affiliateID == null || si.AffiliateID == affiliateID) && (issueID == null || si.IssueID == issueID)).ToList();

			//	Sum the number of units exercised for sars
			if (macType.In(SecurityMacTypes.StockAppreciationRight, SecurityMacTypes.All, SecurityMacTypes.OptionWarrantStockAppreciationRight))
			{
				var tetl = seriesIssuePrefiltered
					.Join(
						ClientData.morphSARIssueData,
						si => si.IssueID,
						sari => sari.IssueID,
						(si, sari) => new { si, sari })
					.LeftJoin(
						ClientData.v_cc_ExerciseTransferLedgerData,
						j => j.si.IssueID,
						etl => etl.OldIssueID,
						(j, etl) => new { j.si, j.sari, etl })
					.GroupBy(g => new { g.si.IssueID, g.sari.ExercisedType })
					.Select(g =>
					{
						var ue = 0m;
						if (g.Key.ExercisedType.HasValue)
						{
							if ((ExerciseConvertTypes)g.Key.ExercisedType == ExerciseConvertTypes.ConvertsStock)
								ue = g.Sum(a => a.etl != null ? (decimal?)a.etl.UnitsExercised : null) ?? 0;
							else if ((ExerciseConvertTypes)g.Key.ExercisedType == ExerciseConvertTypes.ConvertsCash)
								ue = ClientData.v_cc_SAR_FMVData.Where(sfmv => sfmv.IssueID == g.Key.IssueID).Select(sfmv => sfmv.RightsExercised).Sum();
						}
						return new tempExerciseTransferLedger()
						{
							IssueID = g.Key.IssueID,
							UnitsExercised = ue
						};
					})
					.ToList();

				exerciseTransferLedger.AddRange(
					tetl.Where(t => !exerciseTransferLedger.Any(etl => etl.IssueID == t.IssueID))
					.Select(t => new tempExerciseTransferLedger()
					{
						IssueID = t.IssueID,
						UnitsExercised = t.UnitsExercised
					}));

				exerciseTransferLedger
					.Join(
						tetl,
						etl => etl.IssueID,
						t => t.IssueID,
						(etl, t) => new { etl, t.UnitsExercised })
					.ToList().ForEach(j => j.etl.UnitsExercised = j.UnitsExercised);

				gIssue.AddRange(
					ClientData.morphSARIssueData.Select(sar => new
					{
						sar.IssueID,
						sar.ExpirationDate,
						sar.ExercisePrice,
						TerminationDate = (DateTime?)null,
						OptionGrantTypeID = (byte?)null,
						sar.ExercisedType,
						CostBasis = (decimal?)null,
						LegalName = (string)null,
						VestTriggerMultiple = (decimal?)null,
						PIUGrantPrice = (decimal?)null
					}));

			}

			string commonStockDesc = null;
			string commonStockSecId = null;
			Guid? commonStockSecGUID = null;

			var ssInfo = ClientData.v_cc_securityseriesData
				.LastOrDefault(ss => ((SecurityIssueTypes)ss.SecurityIssueTypeID).In(SecurityIssueTypes.Common, SecurityIssueTypes.CommonUnits) &&
					!ss.Proposed && !ss.Override);

			if (ssInfo != null)
			{
				commonStockDesc = ssInfo.Name;
				commonStockSecId = ssInfo.SecuritySeriesID;
				//commonStockSecGUID = ssInfo.SecuritySeriesGUID;
			}

			var seriesIssueInclusionDates = cp.spGetSeriesIssueInclusionDatesNew(theCalcDate);

			//	Great Series Specific Table
			var specData = new int[0].Select(i => new
			{
				SecuritySeriesID = "",
				AllowExercisePostExpiration = false,
				ExerciseExpiration = (short?)null,
				DaysAfterTermination = (short?)null,
				AllowExerciseBeforeVested = false,
				ExerciseType = (byte)0,
				OptionGrantTypeID = (byte?)0,
				PlanTerminationDate = (DateTime?)null,
				ExpireType = (ExpireTypes?)null,
				ExpireTime = (short?)null,
				ExercisePrice = (decimal?)null,
				ConvertsIntoSeriesID = (string)null,
				ConvertsIntoSeriesGUID = (Guid?)null,
				ConvertsintoSeriesName = (string)null,
				PricePerUnit = (decimal?)null,
				HasVotingRights = (bool?)null,
				VotingMultiple = (decimal?)null,
			}).ToList();

			if (macType.In(SecurityMacTypes.Equity, SecurityMacTypes.All))
				specData.AddRange(
					ClientData.v_cc_preferred_with_proposedData.Select(pwp =>
						new { pwp.SecuritySeriesID, pwp.PricePerUnit, HasVotingRights = (bool?)pwp.HasVotingRights, pwp.VotingMultiple })
					.Concat(
					ClientData.v_cc_security_series_with_proposedData
						.Where(sswp => ((SecurityIssueTypes)sswp.SecurityIssueTypeID).In(SecurityIssueTypes.Common, SecurityIssueTypes.RestrictedStock, SecurityIssueTypes.CommonUnits, SecurityIssueTypes.RestrictedUnits))
						.Select(sswp =>
						new { sswp.SecuritySeriesID, PricePerUnit = (decimal?)null, HasVotingRights = (bool?)null, VotingMultiple = (decimal?)null }))
					.Select(u => new
					{
						SecuritySeriesID = u.SecuritySeriesID,
						AllowExercisePostExpiration = false,
						ExerciseExpiration = (short?)0,
						DaysAfterTermination = (short?)0,
						AllowExerciseBeforeVested = false,
						ExerciseType = (byte)0,
						OptionGrantTypeID = (byte?)0,
						PlanTerminationDate = (DateTime?)ZeroDate,
						ExpireType = (ExpireTypes?)null,
						ExpireTime = (short?)null,
						ExercisePrice = (decimal?)null,
						ConvertsIntoSeriesID = commonStockSecId,
						ConvertsIntoSeriesGUID = (Guid?)commonStockSecGUID,
						ConvertsintoSeriesName = commonStockDesc,
						PricePerUnit = u.PricePerUnit,
						HasVotingRights = u.HasVotingRights,
						VotingMultiple = u.VotingMultiple,
					}));

			if (macType.In(SecurityMacTypes.Option, SecurityMacTypes.All, SecurityMacTypes.OptionWarrantStockAppreciationRight))
				specData.AddRange(
					ClientData.v_cc_OptionPlanWithProposedData.Select(opwp => new
					{
						opwp.SecuritySeriesID,
						opwp.AllowExercisePostExpiration,
						ExerciseExpiration = (short?)opwp.ExerciseExpiration,
						DaysAfterTermination = (short?)opwp.DaysAfterTermination,
						opwp.AllowExerciseBeforeVested,
						ExerciseType = (byte)0,
						opwp.OptionGrantTypeID,
						PlanTerminationDate = (DateTime?)opwp.PlanTerminationDate,
						ExpireType = (ExpireTypes?)null,
						ExpireTime = (short?)null,
						ExercisePrice = (decimal?)null,
						ConvertsIntoSeriesID = commonStockSecId,
						ConvertsIntoSeriesGUID = (Guid?)commonStockSecGUID,
						ConvertsintoSeriesName = commonStockDesc,
						PricePerUnit = (decimal?)null,
						HasVotingRights = (bool?)null,
						VotingMultiple = (decimal?)null,
					}));

			if (macType.In(SecurityMacTypes.Warrant, SecurityMacTypes.All, SecurityMacTypes.OptionWarrantStockAppreciationRight))
				specData.AddRange(
					ClientData.v_cc_security_series_with_proposedData
						.Join(
							ClientData.morphWarrantData,
							s => s.SecuritySeriesID,
							w => w.SecuritySeriesID,
							(s, w) => new
							{
								w.SecuritySeriesID,
								AllowExercisePostExpiration = false,
								w.ExerciseExpiration,
								DaysAfterTermination = (short?)0,
								AllowExerciseBeforeVested = false,
								ExerciseType = (byte)0,
								OptionGrantTypeID = (byte?)0,
								PlanTerminationDate = (DateTime?)null,
								ExpireType = (ExpireTypes?)null,
								ExpireTime = (short?)null,
								ExercisePrice = (decimal?)w.ExercisePrice,
								ConvertsIntoSeriesID = w.ConvertsIntoSeriesID,
								ConvertsIntoSeriesGUID = (Guid?)null,
								ConvertsintoSeriesName = s.Name,
								PricePerUnit = (decimal?)null,
								HasVotingRights = (bool?)null,
								VotingMultiple = (decimal?)null,
							}));

			if (macType.In(SecurityMacTypes.StockAppreciationRight, SecurityMacTypes.All, SecurityMacTypes.OptionWarrantStockAppreciationRight))
				specData.AddRange(
					ClientData.v_cc_StockAppreciationRightWithProposedData.Select(sarwp => new
					{
						sarwp.SecuritySeriesID,
						AllowExercisePostExpiration = false,
						ExerciseExpiration = (short?)0,
						sarwp.DaysAfterTermination,
						AllowExerciseBeforeVested = false,
						ExerciseType = sarwp.ExerciseType,
						OptionGrantTypeID = (byte?)0,
						PlanTerminationDate = (DateTime?)sarwp.TerminationDate,
						ExpireType = (ExpireTypes?)sarwp.ExpireType,
						ExpireTime = (short?)sarwp.ExpireTime,
						ExercisePrice = (decimal?)null,
						ConvertsIntoSeriesID = commonStockSecId,
						ConvertsIntoSeriesGUID = (Guid?)commonStockSecGUID,
						ConvertsintoSeriesName = commonStockDesc,
						PricePerUnit = (decimal?)null,
						HasVotingRights = (bool?)null,
						VotingMultiple = (decimal?)null,
					}));

			//	Create look-up dictionaries for fast subqueries below
			var etlNewIds = ClientData.v_cc_ExerciseTransferLedgerData
				.Join(
					ClientData.morphSeriesIssueData,
					etl2 => etl2.OldIssueID,
					si2 => si2.IssueID,
					(etl2, si2) => new { etl2, si2 })
				.Join(
					seriesIssueInclusionDates,
					j => j.si2.IssueID,
					siid2 => siid2.IssueID,
					(j, siid2) => j.etl2.NewIssueID)
				.Distinct()
				.ToDictionary(k => k);

			var etlOldIds = ClientData.v_cc_ExerciseTransferLedgerData
				.Join(
					ClientData.morphSeriesIssueData,
					etl2 => etl2.NewIssueID,
					si2 => si2.IssueID,
					(etl2, si2) => etl2.OldIssueID)
				.Distinct()
				.ToDictionary(k => k);

			var data = seriesIssuePrefiltered
				.Join(
					gIssue,
					si => si.IssueID,
					gi => gi.IssueID,
					(si, gi) => new { si, gi })
				.Join(
					seriesIssueInclusionDates.Where(siid => !isActive || siid.SeriesIssueStatusID.In(SeriesIssueStatus.Active, SeriesIssueStatus.PartiallyExercised)),
					j => j.si.IssueID,
					siid => siid.IssueID,
					(j, siid) => new { j.si, j.gi, siid })
				.LeftJoin(
					vestedUnitsIssueLevel,
					j => j.si.IssueID,
					vu => vu.IssueID,
					(j, vu) => new { j.si, j.gi, j.siid, vu })
				.LeftJoin(
					ClientData.v_cc_client_affiliateData,
					j => j.si.AffiliateID,
					ca => ca.AffiliateID,
					(j, ca) => new { j.si, j.gi, j.siid, j.vu, ca })
				.LeftJoin(
					exerciseTransferLedger,
					j => j.si.IssueID,
					etl => etl.IssueID,
					(j, etl) => new { j.si, j.gi, j.siid, j.vu, j.ca, etl })
				.LeftJoin(
					ClientData.v_cc_employeeData,
					j => j.ca != null ? (int?)j.ca.AffiliateID : null,
					ce => ce.AffiliateID,
					(j, ce) => new { j.si, j.gi, j.siid, j.vu, j.ca, j.etl, ce })
				.Join(
					ClientData.v_cc_security_series_with_proposedData,
					j => j.si.SecuritySeriesID,
					ss => ss.SecuritySeriesID,
					(j, ss) => new { j.si, j.gi, j.siid, j.vu, j.ca, j.etl, j.ce, ss })
				.Join(
					specData,
					j => j.ss.SecuritySeriesID,
					spec => spec.SecuritySeriesID,
					(j, spec) => new { j.si, j.gi, j.siid, j.vu, j.ca, j.etl, j.ce, j.ss, spec })
				.LeftJoin(
					ClientData.ems_cc_SeriesIssueStatusData,
					j => j.siid.SeriesIssueStatusID,
					sis => (SeriesIssueStatus)sis.SeriesIssueStatusID,
					(j, sis) => new { j.si, j.gi, j.siid, j.vu, j.ca, j.etl, j.ce, j.ss, j.spec, sis })
				.Join(
					ClientData.ems_cc_security_issue_typeData,
					j => j.ss.SecurityIssueTypeID,
					sit => sit.SecurityIssueTypeID,
					(j, sit) => new { j.si, j.gi, j.siid, j.vu, j.ca, j.etl, j.ce, j.ss, j.spec, j.sis, sit })
				.LeftJoin(
					ClientData.morphSeriesIssueScheduleData,
					j => j.si.IssueID,
					siss => siss.IssueID,
					(j, siss) => new { j.si, j.gi, j.siid, j.vu, j.ca, j.etl, j.ce, j.ss, j.spec, j.sis, j.sit, siss })
				.LeftJoin(
					ClientData.v_cc_ScheduleData,
					j => j.siss != null ? j.siss.ScheduleID : null,
					s => s.ScheduleID,
					(j, s) => new { j.si, j.gi, j.siid, j.vu, j.ca, j.etl, j.ce, j.ss, j.spec, j.sis, j.sit, j.siss, s })
				.LeftJoin(
					ClientData.EMS_CC_OptionGrantTypeData,
					j => j.gi.OptionGrantTypeID,
					ogt => ogt.OptionGrantTypeID,
					(j, ogt) => new { j.si, j.gi, j.siid, j.vu, j.ca, j.etl, j.ce, j.ss, j.spec, j.sis, j.sit, j.siss, j.s, ogt })
				.LeftJoin(
					ClientData.v_cc_ConvertibleWithProposedData,
					j => j.si.SecuritySeriesID,
					c => c.SecuritySeriesID,
					(j, c) => new { j.si, j.gi, j.siid, j.vu, j.ca, j.etl, j.ce, j.ss, j.spec, j.sis, j.sit, j.siss, j.s, j.ogt, c })
				.Where(j =>
					 ((hideInclusion && j.siid.StartDate <= theCalcDate) || !hideInclusion) &&
					 ((SecurityMacTypes?)j.sit.SecurityIssueMacroTypeID == macType ||
						(macType == SecurityMacTypes.All && ((SecurityMacTypes)j.sit.SecurityIssueMacroTypeID).In(SecurityMacTypes.Equity, SecurityMacTypes.Option, SecurityMacTypes.Warrant, SecurityMacTypes.StockAppreciationRight)) ||
						(macType == SecurityMacTypes.OptionWarrantStockAppreciationRight && ((SecurityMacTypes)j.sit.SecurityIssueMacroTypeID).In(SecurityMacTypes.Option, SecurityMacTypes.Warrant, SecurityMacTypes.StockAppreciationRight))))
				.Select(j =>
				{
					string entityName = null;
					string firstName = null;
					string middleName = null;
					string lastName = null;
					string suffix = null;
					if (j.ca != null)
					{
						entityName = j.ca.EntityName;
						firstName = j.ca.FirstName;
						middleName = j.ca.MiddleName;
						lastName = j.ca.LastName;
						suffix = j.ca.Suffix;
					}

					var simt = (SecurityMacTypes)j.sit.SecurityIssueMacroTypeID;

					var vu = (j.vu != null ? (decimal?)j.vu.VestedUnits : null) ?? j.si.UnitsIssued;
					var uu = j.si.UnitsIssued - vu;
					var termDate = terminationDate ?? (j.ce != null ? j.ce.TerminationDate : null);
					var gotTermDate = CalcProcedures.fnGetTermDate(termDate, j.spec.DaysAfterTermination, j.si.DaysAfterTermination);
					bool passedOrOnTermDate = termDate.HasValue && theCalcDate >= gotTermDate;
					bool betweenTermDates = termDate.HasValue && theCalcDate >= termDate && theCalcDate <= gotTermDate;
					bool beforeTermDate = termDate.HasValue && theCalcDate < termDate;
					bool notWarrantOrEquity = !simt.In(SecurityMacTypes.Warrant, SecurityMacTypes.Equity);
					var ue = (j.etl != null ? j.etl.UnitsExercised : 0) - j.siid.UnitsExercised;
					if (theCalcDate >= j.siid.EndDate || (notWarrantOrEquity && passedOrOnTermDate))
					{
						vu = 0;
						uu = 0;
					}

					decimal? a2e;
					//	Check for cancellation
					if (theCalcDate >= j.siid.EndDate)  //	Cancellation overrides everything, per charles
						a2e = 0;
					//	Check for termination
					else if (notWarrantOrEquity && passedOrOnTermDate)
						a2e = 0;
					//	We are in the termination window so available needs to exclude unvested
					else if (notWarrantOrEquity && betweenTermDates)
						a2e = vu - ue;
					//	When they are not allowed to exercise before vesting
					else if (!j.spec.AllowExerciseBeforeVested)
						a2e = vu - ue;
					else if (j.spec.AllowExerciseBeforeVested && beforeTermDate)
						a2e = j.si.UnitsIssued - ue;
					//	When they are allowed to exercise before vesting and in the termination window
					else if (j.spec.AllowExerciseBeforeVested && betweenTermDates)
						a2e = j.si.UnitsIssued - ue;
					//	When they are allowed to exercise before vesting and NO Termination window (written seperate for readability)
					else if (j.spec.AllowExerciseBeforeVested && termDate == null)
						a2e = j.si.UnitsIssued - ue;
					else
						a2e = vu - ue;

					decimal? cu = 0;

					// Cancellation Date has passed
					if (theCalcDate >= j.siid.EndDate)
						cu = j.si.UnitsIssued - ue;
					// Termination date plus days has passed
					else if (notWarrantOrEquity && passedOrOnTermDate)
						cu = j.si.UnitsIssued - ue;
					// we are in the termination date window (termination date + days to exercise)
					else if (notWarrantOrEquity && betweenTermDates)
						if (j.si.UnitsIssued - ue >= vu)
							cu = j.si.UnitsIssued - vu;

					var expireTime = j.spec.ExpireTime;
					if (j.spec.ExpireType == ExpireTypes.Years)
						expireTime *= 12;

					const byte True = 1;
					const byte False = 0;
					byte? ee = null;

					if (simt.In(SecurityMacTypes.Option, SecurityMacTypes.Warrant))
						ee = (j.gi.ExpirationDate ?? j.si.OriginalIssueDate.AddMonths(j.spec.ExerciseExpiration)) <= theCalcDate ? True : False;
					else if (simt == SecurityMacTypes.StockAppreciationRight)
						ee = (j.gi.ExpirationDate ?? j.si.OriginalIssueDate.AddMonths(expireTime)) > theCalcDate ? False : True;

					DateTime? nged = null;
					if (simt.In(SecurityMacTypes.Option, SecurityMacTypes.Warrant))
						nged = j.si.OriginalIssueDate.AddMonths(j.spec.ExerciseExpiration);
					else if (simt == SecurityMacTypes.StockAppreciationRight)
						nged = j.si.OriginalIssueDate.AddMonths(expireTime);

					var dat = daysAfterTermination ?? j.si.DaysAfterTermination ?? j.spec.DaysAfterTermination;

					bool hoc = false;
					//	This issue has been transferred, exercised, or converted
					if (j.siid.SeriesIssueStatusID.In(SeriesIssueStatus.TransferredGifted,
														SeriesIssueStatus.PartiallyExercised, SeriesIssueStatus.FullyExercised,
														SeriesIssueStatus.ConvertedPreferred, SeriesIssueStatus.PartiallyConverted, SeriesIssueStatus.ConvertedDebt))
						hoc = true;
					//	This issue is the result of a transfer (the original issueID was transferred into this issue)
					else if (j.siid.SeriesIssueStatusID.In(SeriesIssueStatus.TransferredGifted, SeriesIssueStatus.Cancelled,
															SeriesIssueStatus.PartiallyExercised, SeriesIssueStatus.FullyExercised,
															SeriesIssueStatus.ConvertedPreferred, SeriesIssueStatus.PartiallyConverted, SeriesIssueStatus.ConvertedDebt) && etlNewIds.ContainsKey(j.si.IssueID))
						hoc = true;
					//	This issue is cancelled, but has child records
					//	It must have been transferred, exercised, or converted and then cancelled
					if (j.siid.SeriesIssueStatusID == SeriesIssueStatus.Cancelled && etlOldIds.ContainsKey(j.si.IssueID))
						hoc = true;

					bool? vr = false;
					var vmTimesUi = (j.spec.VotingMultiple * j.si.UnitsIssued);
					var sitId = (SecurityIssueTypes)j.ss.SecurityIssueTypeID;
					if (sitId.In(SecurityIssueTypes.Common, SecurityIssueTypes.RestrictedStock, SecurityIssueTypes.CommonUnits, SecurityIssueTypes.RestrictedUnits))
						vr = true;
					else if (sitId.In(SecurityIssueTypes.PreferredStock, SecurityIssueTypes.PreferredUnits) && j.spec.HasVotingRights.IsTrue())
						vr = vmTimesUi == null ? null : (bool?)(vmTimesUi > 0); // TODO: The Original Procedure tries to put SPEC.votingMultiple * SI.unitsIssued here.  I'm duplicating the effect, but we may want to address this

					int totAtt = j.si.AttachmentGroupID.HasValue ? ClientData.ClientAttachmentsData.Count(cat => cat.AttachmentGroupID == j.si.AttachmentGroupID) : 0;
					ExerciseConvertTypes? gext = ExerciseConvertTypes.ConvertsCash;
					if (simt == SecurityMacTypes.StockAppreciationRight)
						gext = j.gi.ExercisedType.HasValue ? (ExerciseConvertTypes?)j.gi.ExercisedType : null;

					//	Lefts: c, ca, ce, etl, ogt, s, sis, siss, vu
					return new LedgerDetails()
					{
						IssueID = j.si.IssueID,
						IssueGUID = j.si.IssueGUID,
						SecuritySeriesID = j.si.SecuritySeriesID,
						AffiliateID = j.si.AffiliateID,
						AffiliateGUID = j.ca != null ? (Guid?)j.ca.AffiliateGUID : null,
						SecurityIssueMacroTypeID = (byte)simt,
						SecurityIssueTypeID = j.ss.SecurityIssueTypeID,
						SeriesType = j.ss.Name,
						IssueStatus = j.sis != null ? j.sis.SeriesIssueStatusDesc : null,
						SeriesIssueStatusID = j.siid.SeriesIssueStatusID,
						IssueHolder = cp.fnGetFullName(entityName, firstName, middleName, lastName, suffix),
						IssueNumber = j.si.ClientProvidedID ?? "",
						ExercisePrice = simt == SecurityMacTypes.Warrant ? j.spec.ExercisePrice : j.gi.ExercisePrice,
						UnitsIssued = j.si.UnitsIssued,
						VestedUnits = vu,
						UnvestedUnits = CalcProcedures.fnConvertNegativeToZero(uu),
						UnitsExercised = ue,
						UnitsUnexercised = j.si.UnitsIssued - ue,
						AvailableToExercise = CalcProcedures.fnConvertNegativeToZero(a2e),
						CancelledUnits = cu,
						ForfUnits = notWarrantOrEquity && passedOrOnTermDate ? j.si.UnitsIssued - ue : 0,
						IssueDate = j.si.OriginalIssueDate,
						ExpirationDate = j.gi.ExpirationDate,
						CancellationDate = j.si.CancellationDate,
						VestStartDate = j.si.VestStartDate,
						ExerciseExpired = ee,
						NewGrantExpirationDefault = nged,
						ScheduleID = j.siss != null ? j.siss.ScheduleID : null,
						ScheduleDesc = j.s != null ? j.s.ScheduleDesc : null,
						IsPublic = j.s != null ? (bool?)j.s.IsPublic : null,
						TerminationDate = termDate,
						DaysAfterTermination = dat,
						TerminationExpirationDate = termDate != null ? termDate.AddDays(dat) : null,
						NotAllowCancel = !j.siid.SeriesIssueStatusID.In(SeriesIssueStatus.Active, SeriesIssueStatus.PartiallyExercised) ? True : False,
						AttachmentGroupID = j.si.AttachmentGroupID,
						SeriesExerciseType = j.spec.ExerciseType,
						GrantExerciseType = gext,
						ClientProvidedID = j.si.ClientProvidedID,
						ConvertsIntoSeriesName = j.spec.ConvertsintoSeriesName,
						ConvertsIntoSeriesID = j.spec.ConvertsIntoSeriesID,
						ConvertsIntoSeriesGUID = j.spec.ConvertsIntoSeriesGUID,
						VestAccelerationVaries = j.ss.VestAccelerationVaries,
						VestAccelerationPercent = j.ss.VestAccelerationVaries ? j.si.VestAccelerationPercent ?? j.ss.VestAccelerationPercent : null,
						HasOwnershipChain = hoc,
						NotCancelCode = j.siid.SeriesIssueStatusID,
						PlanTerminationDate = j.gi.TerminationDate ?? j.spec.PlanTerminationDate,
						AllowExerciseBeforeVested = j.spec.AllowExerciseBeforeVested,
						OptionGrantTypeID = j.gi.OptionGrantTypeID,
						OptionGrantTypeDesc = (j.ogt != null ? j.ogt.OptionGrantTypeDesc : null) ?? "Not Specified",
						HasSchedule = j.siss != null,
						TotalAtt = totAtt,
						UnitsIssuedPercent = j.si.UnitsIssued / 100m,
						CostBasis = j.gi.CostBasis,
						PaperValue = j.si.UnitsIssued * (j.spec.PricePerUnit ?? 0),
						VestedUnitsPercent = theCalcDate >= j.siid.EndDate ? 0 : j.si.UnitsIssued / 100m,
						IsConvertible = j.c != null,
						VotingRights = vr,
						IssueName = j.gi.LegalName,
						IsLeadInvestor = j.si.IsLeadInvestor ? "Yes" : "No",
						AwardType = j.si.AwardType,
						IsAPFApplied = j.si.IsAPFApplied,
						VestTriggerMultiple = j.gi.VestTriggerMultiple,
						PIUGrantPrice = j.gi.PIUGrantPrice
					};
					//	Lefts: c, ca, ce, etl, ogt, s, sis, siss, vu
				})
				.OrderBy(j => j.IssueDate)
				.ToList();

			return data;
		}
	}
	public class LedgerDetails
	{
		public string IssueID { get; set; }   // 0
		public Guid? IssueGUID { get; set; }    // 1
		public string SecuritySeriesID { get; set; }  // 2
		public int? AffiliateID { get; set; }   // 3
		public Guid? AffiliateGUID { get; set; }    // 4
		public byte? SecurityIssueMacroTypeID { get; set; } // 5
		public byte? SecurityIssueTypeID { get; set; }  // 6
		public string SeriesType { get; set; }  // 7
		public string IssueStatus { get; set; } // 8
		public SeriesIssueStatus SeriesIssueStatusID { get; set; }  // 9
		public string IssueHolder { get; set; } // 10
		public string IssueNumber { get; set; } // 11
		public decimal? ExercisePrice { get; set; } // 12
		public decimal? UnitsIssued { get; set; }   // 13
		public decimal? VestedUnits { get; set; }   // 14
		public decimal? UnvestedUnits { get; set; } // 15
		public decimal? UnitsExercised { get; set; }    // 16
		public decimal? UnitsUnexercised { get; set; }  // 17
		public decimal? AvailableToExercise { get; set; }   // 18
		public decimal? CancelledUnits { get; set; }    // 19
		public decimal? ForfUnits { get; set; } // 20
		public DateTime? IssueDate { get; set; }    // 21
		public DateTime? ExpirationDate { get; set; }   // 22
		public DateTime? CancellationDate { get; set; } // 23
		public DateTime? VestStartDate { get; set; }    // 24
		public byte? ExerciseExpired { get; set; }  // 25
		public DateTime? NewGrantExpirationDefault { get; set; }    // 26
		public string ScheduleID { get; set; }    // 27
		public string ScheduleDesc { get; set; }    // 28
		public bool? IsPublic { get; set; } // 29
		public DateTime? TerminationDate { get; set; }  // 30
		public int? DaysAfterTermination { get; set; }  // 31
		public DateTime? TerminationExpirationDate { get; set; }    // 32
		public byte? NotAllowCancel { get; set; }   // 33
		public Guid? AttachmentGroupID { get; set; }    // 34
		public byte? SeriesExerciseType { get; set; }   // 35
		public ExerciseConvertTypes? GrantExerciseType { get; set; }    // 36
		public string ClientProvidedID { get; set; }    // 37
		public string ConvertsIntoSeriesName { get; set; }  // 38
		public string ConvertsIntoSeriesID { get; set; }  // 39
		public Guid? ConvertsIntoSeriesGUID { get; set; }   // 40
		public bool? VestAccelerationVaries { get; set; }   // 41
		public decimal? VestAccelerationPercent { get; set; }   // 42
		public bool HasOwnershipChain { get; set; } // 43
		public SeriesIssueStatus NotCancelCode { get; set; }    // 44
		public DateTime? PlanTerminationDate { get; set; }  // 45
		public bool? AllowExerciseBeforeVested { get; set; }    // 46
		public byte? OptionGrantTypeID { get; set; }    // 47
		public string OptionGrantTypeDesc { get; set; } // 48
		public bool HasSchedule { get; set; }   // 49
		public int TotalAtt { get; set; }   // 50
		public decimal? UnitsIssuedPercent { get; set; }    // 51
		public decimal? CostBasis { get; set; } // 52
		public decimal? PaperValue { get; set; }    // 53
		public decimal? VestedUnitsPercent { get; set; }    // 54
		public bool? IsConvertible { get; set; }    // 55
		public bool? VotingRights { get; set; } // 56
		public string IssueName { get; set; }   // 57
		public string IsLeadInvestor { get; set; } // 58
		public string AwardType { get; set; }
        public bool? IsAPFApplied { get; set; }
		public decimal? VestTriggerMultiple { get; set; }
		public decimal? PIUGrantPrice { get; set; }

		[Transaction]
		public override string ToString()
		{
			string d12 = Utility.DecimalFormat(12);
			var d12List = new int[] { 12, 13, 14, 15, 16, 17, 18, 19, 20, 42, 51, 52, 53, 54 }
				.Select(id => new SpecialFormat(id, d12)).ToArray();
			string format = Utility.BuildFormatString(59, d12List);
			return string.Format(format,
				IssueID, IssueGUID, SecuritySeriesID, AffiliateID, AffiliateGUID, SecurityIssueMacroTypeID, SecurityIssueTypeID,
				SeriesType, IssueStatus, (byte)SeriesIssueStatusID, IssueHolder, IssueNumber, ExercisePrice, UnitsIssued, VestedUnits,
				UnvestedUnits, UnitsExercised, UnitsUnexercised, AvailableToExercise, CancelledUnits, ForfUnits, IssueDate,
				ExpirationDate, CancellationDate, VestStartDate, ExerciseExpired, NewGrantExpirationDefault, ScheduleID, ScheduleDesc,
				IsPublic, TerminationDate, DaysAfterTermination, TerminationExpirationDate, NotAllowCancel, AttachmentGroupID,
				SeriesExerciseType, (byte?)GrantExerciseType, ClientProvidedID, ConvertsIntoSeriesName, ConvertsIntoSeriesID, ConvertsIntoSeriesGUID,
				VestAccelerationVaries, VestAccelerationPercent, HasOwnershipChain, (byte)NotCancelCode, PlanTerminationDate, AllowExerciseBeforeVested,
				OptionGrantTypeID, OptionGrantTypeDesc, HasSchedule, TotalAtt, UnitsIssuedPercent, CostBasis, PaperValue, VestedUnitsPercent,
				IsConvertible, VotingRights, IssueName, IsLeadInvestor, AwardType, IsAPFApplied, VestTriggerMultiple, PIUGrantPrice);
		}
	}

	public class tempExerciseTransferLedger
	{
		public string IssueID { get; set; }
		public decimal UnitsExercised { get; set; }
	}


}