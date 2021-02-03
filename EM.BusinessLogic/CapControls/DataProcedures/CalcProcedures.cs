using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using EM.BusinessLogic.CapControls.ClientData;
using EM.BusinessLogic.CapControls.DataProcedures;
using EM.BusinessLogic.CapControls.Enum;
using EM.BusinessLogic.CapControls.Common;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.CapControls.AnalyticsCalculation
{
	public class CalcProcedures : DataProceduresBase
	{
		private DateTime _lastSiidDate;
		private VestedUnitsIssueCache _vestedUnitsIssueCache;
		private StepTimer _timer;

		public CalcProcedures(int clientId, int capTableVersionId) : this(clientId, null, null, capTableVersionId) { }
		public CalcProcedures(int clientId, StepTimer timer, int capTableVersionId) : this(clientId, null, timer, capTableVersionId) { }
		public CalcProcedures(int clientId, AllClientData data, int capTableVersionId) : this(clientId, data, null, capTableVersionId) { }
		private CalcProcedures(int clientId, AllClientData data, StepTimer timer, int capTableVersionId) : base(clientId, data, capTableVersionId)
		{
			_timer = timer;
			_lastSiidDate = DateTime.MinValue;
			_vestedUnitsIssueCache = new VestedUnitsIssueCache();
		}

		[Transaction]
		public void ResetToNoScenario()
		{
			spSetupIssueTables(null);
		}

		[Transaction]
		public static DateTime? fnGetScheduleStartDate(DateTime? startDate, short? startMonth, DateTime? issueDate)
		{
			DateTime? result = null;

			if (startDate.HasValue)
				result = startDate;
			else if (startMonth.HasValue && issueDate.HasValue)
				result = issueDate.Value.AddMonths(startMonth.Value - 1);
			else
				result = null;
			/*
			WHEN @dtStartDate IS NULL
			THEN DATEADD(MONTH, @nStartMonth - 1, @dtIssueDate)
			ELSE @dtStartDate
			*/
			return result;

		}

		[Transaction]
		public static DateTime? fnGetScheduleEndDate(DateTime? startDate, DateTime? endDate, short? endMonth, bool? isExpiring, bool? isOngoing, DateTime? issueDate)
		{
			DateTime? result = null;

			if ((endDate.HasValue && isExpiring.IsTrue()) || (endDate.HasValue && isExpiring.IsFalse() && isOngoing.IsFalse()))
				result = endDate;
			else if (startDate.HasValue && isOngoing.IsTrue())
				result = MaxDate;
			else if ((endMonth.HasValue && endMonth.Value != 0 && isExpiring.IsFalse() && isOngoing.IsFalse()) || (endMonth.HasValue && endMonth.Value != 0 && isExpiring.IsTrue() && isOngoing.IsFalse()))
				result = issueDate != null ? issueDate.Value.AddMonths(endMonth.Value).AddDays(-1) : (DateTime?)null;
			else if (endMonth.HasValue && endMonth.Value == 0 && isExpiring.IsFalse() && isOngoing.IsTrue())
				result = MaxDate;
			/*
			WHEN (@dtEndDate IS NOT NULL AND @bIsExpiring = 1) OR (@dtEndDate IS NOT NULL AND @bIsExpiring = 0 and @bIsOngoing = 0)
				THEN @dtEndDate
			WHEN @dtStartDate IS NOT NULL AND @bIsOngoing = 1
				THEN '12/31/9999'
			WHEN (@nEndMonth != 0 AND @bIsExpiring = 0 AND @bIsOngoing = 0) OR (@nEndMonth != 0 AND @bIsExpiring = 1 AND @bIsOngoing = 0)
				THEN	DATEADD (day, -1, DATEADD(MONTH, @nEndMonth, @dtIssueDate))
			WHEN (@nEndMonth = 0 AND @bIsExpiring = 0 AND @bIsOngoing = 1)
				THEN '12/31/9999'
			 */

			return result;

		}

		[Transaction]
		public static decimal fnConvertNegativeToZero(decimal? amt)
		{
			return amt > 0 ? amt.Value : 0;
		}

		[Transaction]
		public static DateTime? fnGetTermDate(DateTime? terminationDate, int? opDaysAfter, int? siDaysAfter)
		{
			if (terminationDate == null)
				return null;
			return terminationDate.Value.AddDays(siDaysAfter ?? opDaysAfter ?? 0);
		}

		[Transaction]
		public string fnGetFullName(string entityName, string firstName, string middleName, string lastName, string suffix)
		{
			ClientData.PullData(ProcedureNames.fnGetFullName);
			bool displayLastNameFirst = false; //ClientData.ClientConfigurationData.DisplayLastNameFirst;
			string fullName = entityName;

			if (entityName == null && firstName != null && lastName != null)
			{
				string middle = (middleName != null ? middleName + ' ' : "");
				if (!displayLastNameFirst)
					fullName = firstName + ' ' + middle + lastName + (suffix == null ? "" : " " + suffix);
				else
					fullName = lastName + ", " + firstName + " " + middle + (suffix == null ? "" : suffix);
			}

			/*
			WHEN @sEntityName IS NULL AND @bDisplayLastNameFirst = 0
				THEN @sFirstName + ' ' + ISNULL(@sMiddleName + ' ', '') + @sLastName + CASE WHEN @sSuffix IS NULL THEN '' ELSE ' ' + @sSuffix END
			WHEN @sEntityName IS NULL AND @bDisplayLastNameFirst = 1
				THEN @sLastName + ', ' + @sFirstName + ' ' + ISNULL(@sMiddleName + ' ', '') + CASE WHEN @sSuffix IS NULL THEN '' ELSE @sSuffix END
			ELSE @sEntityName
			*/

			if (fullName != null)
				fullName = fullName.TrimEnd();
			return fullName;
		}

		[Transaction]
		public string fnGetSortName(string entityName, string firstName, string middleName, string lastName, string suffix)
		{
			ClientData.PullData(ProcedureNames.fnGetSortName);
			bool sortBylastName = false; //ClientData.ClientConfigurationData.SortBylastName;
			string sortName = entityName;
			if (entityName == null && !sortBylastName)
				sortName = firstName + " " + (middleName + " " ?? "") + lastName + (suffix == null ? "" : " " + suffix);
			else if (entityName == null && sortBylastName)
				sortName = lastName + ", " + firstName + " " + (middleName + " " ?? "") + (suffix == null ? "" : " " + suffix);
			/*
			WHEN @sEntityName IS NULL AND @bSortBylastName = 0
				THEN @sFirstName + ' ' + ISNULL(@sMiddleName + ' ', '') + @sLastName + CASE WHEN @sSuffix IS NULL THEN '' ELSE ' ' + @sSuffix END
			WHEN @sEntityName IS NULL AND @bSortBylastName = 1
				THEN @sLastName + ', ' + @sFirstName + ' ' + ISNULL(@sMiddleName + ' ', '') + CASE WHEN @sSuffix IS NULL THEN '' ELSE ' ' + @sSuffix END
			ELSE @sEntityName
			*/
			return sortName;
		}

		[Transaction]
		public DataSet spGetAnalyticsAll(DateTime? calcDate = null, int? scenarioID = null)
		{
			ClientData.PullData(ProcedureNames.spGetAnalyticsAll);
			DateTime theCalcDate = (calcDate ?? DateTime.Now).Date;

			//	Clear any previously processed scenarios
			ResetToNoScenario();
			if (_timer != null) _timer.AddStep("Reset Scenario");

			spGetSeriesIssueInclusionDatesNew(theCalcDate);
			if (_timer != null) _timer.AddStep("spGetSeriesIssueInclusionDatesNew");
			spSetupIssueTables(scenarioID);
			if (_timer != null) _timer.AddStep("spSetupIssueTables");

			var outcomeBaseData = spGetCascadeOutcomeBaseData(endDate: theCalcDate, scenarioID: scenarioID);        // 0, 1
			if (_timer != null) _timer.AddStep("spGetCascadeOutcomeBaseData");
			var outcomeConvertWarrant = spGetCascadeOutcomeConvertWarrant(theCalcDate, scenarioID);                 // 1, 2
			if (_timer != null) _timer.AddStep("spGetCascadeOutcomeConvertWarrant");
			var cascadeOptionAnalysis = spGetCascadeOptionAnalysis(theCalcDate, scenarioID);                        // 2, 3
			if (_timer != null) _timer.AddStep("spGetCascadeOptionAnalysis");
			var cascadeOptionAnalysisDebt = spGetCascadeOptionAnalysisDebt(scenarioID, theCalcDate);                // 3, 4
			if (_timer != null) _timer.AddStep("spGetCascadeOptionAnalysisDebt");
			var cascadeOutcomeConvertDebt = spGetCascadeOutcomeConvertDebt(theCalcDate, scenarioID);                // 4, 5
			if (_timer != null) _timer.AddStep("spGetCascadeOutcomeConvertDebt");
			//	Formerly: spGetClientScenarioAdjustments @nClientID = @nClientID, @nScenarioID = @nScenarioID
			var csAdj = ClientData.v_cc_ClientScenarioAdjustmentsData.Where(d => d.ScenarioID == scenarioID).ToList();   // 5, 6
			if (_timer != null) _timer.AddStep("ClientScenarioAdjustmentsData");
			var seriesDebtDetail = spGetSeriesDebtDetail(scenarioID, null, theCalcDate);                            // 6, 7
			if (_timer != null) _timer.AddStep("spGetSeriesDebtDetail");
			var sswp = ClientData.v_cc_security_series_with_proposedData                                                   // 7, 8
				.Select(d => new SecuritySeriesMinimalTable() { SecuritySeriesID = d.SecuritySeriesID, Name = d.Name }).ToList();
			if (_timer != null) _timer.AddStep("vSecuritySeriesWithProposedData");

			var dataSet = new DataSet();
			dataSet.Tables.AddRange(new DataTable[]
			{
				ToDataTable<CascadeOutcomeBaseData>(outcomeBaseData),
				ToDataTable<CascadeOutcomeConvertWarrant>(outcomeConvertWarrant),
				ToDataTable<CascadeOptionAnalysis>(cascadeOptionAnalysis),
				ToDataTable<CascadeOptionAnalysisDebt>(cascadeOptionAnalysisDebt),
				ToDataTable<CascadeOutcomeConvertDebt>(cascadeOutcomeConvertDebt),
				ToDataTable<ClientScenarioAdjustmentsTable>(csAdj),
				ToDataTable<SeriesDebtDetail>(seriesDebtDetail),
				ToDataTable<SecuritySeriesMinimalTable>(sswp)
			});
			if (_timer != null) _timer.AddStep("Convert To DataTables");

			return dataSet;
		}

		[Transaction]
		public List<VestedUnits> spGetVestUnits(int? issueID, int? affiliateID, int? scheduleID)
		{
			ClientData.PullData(ProcedureNames.spGetVestUnits);
			bool trueUp = true; // ClientData.ClientConfigurationData.UnitDecimals <= 0; TODO: Clean up. Commenting this line since ClientConfigurationData

			var data = ClientData.morphSeriesIssueData
				.Join(ClientData.morphSeriesIssueScheduleData, si => si.IssueID, sis => sis.IssueID, (si, sis) => new
				{
					si,
					sis,
				})
				.Join(ClientData.v_cc_ScheduleDefinitionData, j1 => j1.sis.ScheduleID, sd => sd.ScheduleID, (j1, sd) => new VestedUnits()
				{
					IssueID = j1.si.IssueID,
					AffiliateID = j1.si.AffiliateID,
					ScheduleID = sd.ScheduleID,
					Ordinal = sd.Ordinal,
					UnitsVested = j1.si.UnitsIssued * sd.InputVariable
				})
				.Where(d =>
					(issueID == null || d.IssueID == issueID.Value) &&
					(affiliateID == null || d.AffiliateID == affiliateID.Value) &&
					(scheduleID == null || d.ScheduleID == scheduleID.Value))
				.OrderBy(d => d.IssueID).ThenBy(d => d.AffiliateID).ThenBy(d => d.ScheduleID).ThenBy(d => d.Ordinal)
				.ToList();

			if (trueUp)
			{
				decimal vestUnits;
				decimal tmpCumUnits = 0;
				decimal rndCumUnits = 0;
				bool round;

				data.ForEach(d =>
				{
					vestUnits = d.UnitsVested;
					tmpCumUnits += vestUnits;
					rndCumUnits += Math.Round(vestUnits, MidpointRounding.AwayFromZero);
					round = Math.Round(tmpCumUnits, MidpointRounding.AwayFromZero) != rndCumUnits;
					vestUnits = round ? Math.Round(Math.Round(vestUnits, MidpointRounding.AwayFromZero) - (rndCumUnits - Math.Round(tmpCumUnits, MidpointRounding.AwayFromZero)), MidpointRounding.AwayFromZero) : Math.Round(vestUnits, MidpointRounding.AwayFromZero);
					rndCumUnits = round ? rndCumUnits - (rndCumUnits - Math.Round(tmpCumUnits, MidpointRounding.AwayFromZero)) : rndCumUnits;
					d.UnitsVested = vestUnits;
				});
			}
			return data;
		}

		[Transaction]
		public List<VestedUnitsScheduleLevel> spGetVestingSchedule(int? issueID, int? affiliateID, DateTime? calcDate, int? scheduleID, DateTime? terminationDate)
		{
			ClientData.PullData(ProcedureNames.spGetVestingSchedule);
			var getVestedUnits = spGetVestUnits(issueID, affiliateID, scheduleID);

			DateTime theCalcDate = (calcDate ?? DateTime.Now).Date;

			var clientAffiliate = ClientData.v_cc_client_affiliateData
				.LeftJoin(
					ClientData.v_cc_employeeData,
					ca => ca.AffiliateID,
					e => e.AffiliateID,
					(ca, e) => new
					{
						ca.AffiliateID,
						ClientName = fnGetFullName(ca.EntityName, ca.FirstName, ca.MiddleName, ca.LastName, ca.Suffix),
						TerminationDate = e != null ? e.TerminationDate : null
					});

			var schedDef = ClientData.v_cc_ScheduleDefinitionData.Where(sd => ClientData.morphSeriesIssueScheduleData.Any(sis => sis.ScheduleID == sd.ScheduleID));

			#region getStartDate
			Func<DateTime?, bool?, DateTime?, byte?, short?, DateTime?> getStartDate = (startDate, isInstantlyVesting, vestStartDate, dayOfMonth, startMonth) =>
			{
				DateTime? val = null;
				if (startDate.HasValue)
					val = startDate;
				else if (isInstantlyVesting.IsTrue())
					val = vestStartDate;
				else if (dayOfMonth.HasValue)
				{
					//	Don't subtract 1 from the startMonth in the case of daily
					if (startMonth.HasValue && vestStartDate.HasValue)
						val = vestStartDate.Value.AddMonths(startMonth.Value).AddDays(dayOfMonth.Value);
				}
				else if (vestStartDate.HasValue && startMonth.HasValue)
					val = vestStartDate.Value.AddMonths(startMonth.Value - 1);
				return val;
				/*
				WHEN SD.startDate IS NOT NULL
					THEN SD.startDate
				WHEN SD.isInstantlyVesting = 1
					THEN SI.vestStartDate
				WHEN SD.dayOfMonth IS NOT NULL
					--- Don't subtract 1 from the startMonth in the case of daily
					THEN DATEADD(DAY, SD.dayOfMonth, DATEADD(MONTH, SD.startMonth, SI.vestStartDate))
				ELSE
					DATEADD(MONTH, SD.startMonth -1, SI.vestStartDate)
				 */
			};
			#endregion

			#region getEndDate
			Func<DateTime?, bool?, DateTime?, byte?, short?, DateTime?> getEndDate = (endDate, isInstantlyVesting, vestStartDate, dayOfMonth, endMonth) =>
			{
				DateTime? val = null;
				if (endDate.HasValue)
					val = endDate;
				else if (isInstantlyVesting.IsTrue())
					val = vestStartDate;
				else if (vestStartDate.HasValue && endMonth.HasValue)
					val = vestStartDate.Value.AddMonths(endMonth.Value).AddDays(dayOfMonth ?? 0);
				return val;
				/*
				WHEN SD.endDate IS NOT NULL
					THEN SD.endDate
				WHEN SD.isInstantlyVesting = 1
					THEN SI.vestStartDate
				ELSE
					DATEADD(DAY, ISNULL(SD.dayOfMonth,0), DATEADD(MONTH, SD.endMonth, SI.vestStartDate))
				*/
			};
			#endregion

			#region getAvailableToExercise
			Func<DateTime?, decimal, byte?, DateTime?, short?, bool?, short?, DateTime?, decimal> getAvailableToExercise = (termDate, unitsVested, dayOfMonth, endDate, endMonth, isInstantlyVesting, startMonth, vestStartDate) =>
			{
				decimal val = 0;

				//	ISNULL(@dtTerminationDate, CA.terminationDate)
				var td = terminationDate ?? termDate;
				if ((endDate ?? vestStartDate.AddMonths(endMonth)) > td && td.HasValue && isInstantlyVesting.IsFalse())
					val = 0;
				else if ((endDate.HasValue && endDate <= theCalcDate) ||
					(isInstantlyVesting.IsTrue() && startMonth == 0 && endMonth == 0) ||
					(vestStartDate.AddMonths(endMonth).AddDays(dayOfMonth ?? 0) <= theCalcDate && (startMonth != 0 || startMonth == null || dayOfMonth.HasValue) && (endMonth != 0 || endMonth == null || dayOfMonth.HasValue)))
					val = unitsVested;
				return val;
				/*
				--- Run this case when the employee has been terminated (E.EmployeeTermination IS NOT NULL)
				--- OR we're running a "what-if" scenario from the termination wizard (@dtTerminationDate IS NOT NULL)	WITH (NOLOCK)
				WHEN ((COALESCE(SD.endDate, DATEADD(MONTH, SD.endMonth, SI.vestStartDate)) > ISNULL(@dtTerminationDate, CA.terminationDate)) AND ISNULL(@dtTerminationDate, CA.terminationDate) IS NOT NULL) AND SD.isInstantlyVesting = 0
					THEN 0 --If latest vesting date is greater than termination date for terminated employee, then vesting halts.
				WHEN (SD.endDate IS NOT NULL AND SD.endDate <= @dtCalcDate)
					OR(SD.isInstantlyVesting = 1 AND SD.startMonth = 0 AND SD.endMonth = 0)
					OR (DATEADD(DAY, ISNULL(SD.dayOfMonth, 0), DATEADD(MONTH, SD.endMonth, SI.vestStartDate)) <= @dtCalcDate
						AND (SD.startMonth != 0 OR SD.startMonth IS NULL OR SD.dayOfMonth IS NOT NULL)
						AND (SD.endMonth != 0 OR SD.endMonth IS NULL OR SD.dayOfMonth IS NOT NULL) )
					THEN GVU.UnitsVested -- If falls within vesting period, then use the units for that period
				ELSE 0		-- Else use zero
				*/
			};
			#endregion

			return ClientData.morphSeriesIssueData
				.Join(
					ClientData.morphSeriesIssueScheduleData,
					si => si.IssueID,
					sis => sis.IssueID,
					(si, sis) => new { si, sis })
				.Join(
					schedDef,
					j1 => j1.sis.ScheduleID,
					sd => sd.ScheduleID,
					(j1, sd) => new { j1.si, j1.sis, sd })
				.Join(
					getVestedUnits,
					j2 => new { j2.si.IssueID, j2.si.AffiliateID, j2.sd.ScheduleID, j2.sd.Ordinal },
					gvu => new { gvu.IssueID, gvu.AffiliateID, gvu.ScheduleID, gvu.Ordinal },
					(j2, gvu) => new { j2.si, j2.sis, j2.sd, gvu })
				.LeftJoin(
					clientAffiliate,
					j3 => j3.si.AffiliateID,
					ca => ca.AffiliateID,
					(j3, ca) => new { j3.si, j3.sis, j3.sd, j3.gvu, ca })
				.Where(j =>
					(issueID == null || j.si.IssueID == issueID) &&
					(affiliateID == null || j.si.AffiliateID == affiliateID) &&
					(scheduleID == null || j.sd.ScheduleID == scheduleID))
				.Select(j =>
				{
					string cn = null;
					DateTime? td = null;
					int? ai = null;
					if (j.ca != null)
					{
						cn = j.ca.ClientName;
						td = j.ca.TerminationDate;
						ai = j.ca.AffiliateID;
					}
					return new VestedUnitsScheduleLevel()
					{
						Ordinal = j.sd.Ordinal,
						Name = cn,
						OriginalIssueDate = j.si.OriginalIssueDate,
						UnitsIssued = j.si.UnitsIssued,
						PercentAllowedToVest = j.sd.InputVariable,
						StartMonth = j.sd.StartMonth,
						EndMonth = j.sd.EndMonth,
						IsInstantlyVesting = j.sd.IsInstantlyVesting,
						StartDate = getStartDate(j.sd.StartDate, j.sd.IsInstantlyVesting, j.si.VestStartDate, j.sd.DayOfMonth, j.sd.StartMonth),
						EndDate = getEndDate(j.sd.EndDate, j.sd.IsInstantlyVesting, j.si.VestStartDate, j.sd.DayOfMonth, j.sd.EndMonth),
						UnitsToVest = j.gvu.UnitsVested,
						AvailableToExercise = getAvailableToExercise(td, j.gvu.UnitsVested, j.sd.DayOfMonth, j.sd.EndDate, j.sd.EndMonth, j.sd.IsInstantlyVesting, j.sd.StartMonth, j.si.VestStartDate),
						IssueID = j.si.IssueID,
						AffiliateID = ai,
						SecuritySeriesID = j.si.SecuritySeriesID
					};
				})
				.ToList();

		}
		public List<VestedUnitsIssueLevel> spGetVestedUnitsIssue(int? issueID, int? affiliateID, DateTime? calcDate, int? scenarioID, DateTime? terminationDate)
		{
			ClientData.PullData(ProcedureNames.spGetVestedUnitsIssue);
			int? scheduleId = null;

			var data = _vestedUnitsIssueCache.GetCache(issueID, affiliateID, calcDate, scenarioID, terminationDate);
			if (data == null)
			{
				data = spGetVestingSchedule(issueID, affiliateID, calcDate, scheduleId, terminationDate)
					.Where(d =>
						(issueID == null || d.IssueID == issueID) &&
						(affiliateID == null || d.AffiliateID == affiliateID)
					)
					.GroupBy(d => new { d.AffiliateID, d.IssueID })
					.Select(d => new VestedUnitsIssueLevel()
					{
						AffiliateID = d.Key.AffiliateID,
						IssueID = d.Key.IssueID.Value,
						//	Rounding is required to make it match SQL Server
						VestedUnits = d.Sum(g => Math.Round(g.AvailableToExercise ?? 0, 12, MidpointRounding.AwayFromZero))
					})
					.ToList();
				_vestedUnitsIssueCache.SetCache(issueID, affiliateID, calcDate, scenarioID, terminationDate, data);
			}

			return data;

		}
		public List<SeriesIssueInclusionDatesTable> spGetSeriesIssueInclusionDatesNew(DateTime? calcDate)
		{
			ClientData.PullData(ProcedureNames.spGetSeriesIssueInclusionDatesNew);
			var theCalcDate = (calcDate ?? DateTime.Now).Date;

			//	If this is the date we last processed, exit
			if (theCalcDate == _lastSiidDate)
				return ClientData.morphSeriesIssueInclusionDatesData;

			_lastSiidDate = theCalcDate;

			//	Get base series issue
			var incData = ClientData.v_cc_series_issueData.Select(si => new tempInclusionDates()
			{
				IssueID = si.IssueID,
				StartDate = si.OriginalIssueDate,
				EndDate = MaxDate,
				SeriesIssueStatusID = SeriesIssueStatus.Active,
				UnitsExercised = (decimal?)null,
				TotalUnits = si.UnitsIssued
			}).ToList();

			//	Calculate transfer and exercised values
			var tempTran = incData
				.Join(
					ClientData.v_cc_ExerciseTransferLedgerData,
					inc => inc.IssueID,
					etl => etl.OldIssueID,
					(inc, etl) => new { inc, etl })
				.Join(
					ClientData.v_cc_series_issueData,
					j1 => j1.etl.NewIssueID,
					si => si.IssueID,
					(j1, si) => new { j1.inc, j1.etl, si })
				.Join(
					ClientData.v_cc_series_issueData,
					j2 => j2.etl.OldIssueID,
					si1 => si1.IssueID,
					(j2, si1) => new { j2.inc, j2.etl, j2.si, si1 })
				.Join(
					ClientData.v_cc_SeriesIssueTransactionData
						.Where(sit => ((TransactionTypes)sit.TransactionTypeID).In(TransactionTypes.TransferEquity, TransactionTypes.ExerciseOption, TransactionTypes.ExerciseStockAppreciationRight, TransactionTypes.ExerciseWarrant, TransactionTypes.ConvertConvertibleDebt, TransactionTypes.ConvertConvertiblePreferred)),
					j3 => j3.etl.TransactionID,
					sit => sit.TransactionID,
					(j3, sit) => new { j3.inc, j3.etl, j3.si, j3.si1, sit })
				.GroupBy(j => j.inc.IssueID)
				.Select(g => new
				{
					IssueId = g.Key,
					EndDate = g.Min(a => a.si.OriginalIssueDate),
					UnitsExercised = g.Sum(a => a.si.OriginalIssueDate > theCalcDate && theCalcDate >= a.si1.OriginalIssueDate ? a.etl.UnitsExercised : 0),
					UnitsExercisedPF = g.Sum(a => a.si.OriginalIssueDate <= theCalcDate ? a.etl.UnitsExercised : 0),
					TransactionTypeID = (TransactionTypes)g.Max(a => a.sit.TransactionTypeID),
					TotalUnits = g.Max(a => a.inc.TotalUnits),
					NewIssueDate = g.Min(a => a.si.OriginalIssueDate)
				})
				//	Handle sars that convert to cash
				.Concat(ClientData.v_cc_series_issueData.Where(si => si.OriginalIssueDate <= theCalcDate)
				.Join(
					ClientData.v_cc_SAR_issueData.Where(sari => sari.ExercisedType.HasValue && (ExerciseConvertTypes)sari.ExercisedType == ExerciseConvertTypes.ConvertsCash),
					si => si.IssueID,
					sari => sari.IssueID,
					(si, sari) => new { si, sari })
				.GroupBy(j => new { j.si.IssueID, j.sari.ExercisedType })
				.Select(g =>
				{
					var ux = ClientData.v_cc_SAR_FMVData.Where(sfmv => sfmv.IssueID == g.Key.IssueID).Sum(sfmv => sfmv.RightsExercised);
					return new
					{
						IssueId = g.Key.IssueID,
						EndDate = (DateTime?)null,
						UnitsExercised = ux,
						UnitsExercisedPF = ux,
						TransactionTypeID = TransactionTypes.ExerciseStockAppreciationRight,
						TotalUnits = g.Sum(a => a.si.UnitsIssued),
						NewIssueDate = (DateTime?)null
					};
				}))
				.ToList();

			var optionSarWarrant = new TransactionTypes[] { TransactionTypes.ExerciseOption, TransactionTypes.ExerciseStockAppreciationRight, TransactionTypes.ExerciseWarrant };

			//	Set Transfered/exercised status
			incData.LeftJoin(
				tempTran,
				inc => inc.IssueID,
				tt => tt.IssueId,
				(inc, tt) => new { inc, tt })
				.ToList().ForEach(j =>
				{
					if (j.tt != null && j.tt.EndDate.HasValue && !(j.tt.TransactionTypeID.In(optionSarWarrant) && j.tt.TotalUnits > j.tt.UnitsExercisedPF))
						j.inc.EndDate = j.tt.EndDate;

					var sisId = SeriesIssueStatus.Active;
					if (j.tt != null)
					{
						if (j.tt.TransactionTypeID == TransactionTypes.TransferEquity && j.tt.NewIssueDate <= theCalcDate)
							sisId = SeriesIssueStatus.TransferredGifted;
						else if (j.tt.TransactionTypeID.In(optionSarWarrant) && j.tt.TotalUnits > j.tt.UnitsExercisedPF && j.tt.UnitsExercisedPF > 0 & j.inc.StartDate <= theCalcDate)
							sisId = SeriesIssueStatus.PartiallyExercised;
						else if (j.tt.TransactionTypeID.In(optionSarWarrant) && j.tt.TotalUnits == j.tt.UnitsExercisedPF && j.tt.UnitsExercisedPF > 0 && j.inc.StartDate <= theCalcDate)
							sisId = SeriesIssueStatus.FullyExercised;
						else if (j.tt.TransactionTypeID == TransactionTypes.ConvertConvertibleDebt && j.tt.NewIssueDate <= theCalcDate)
							sisId = SeriesIssueStatus.ConvertedDebt;
						else if (j.tt.TransactionTypeID == TransactionTypes.ConvertConvertiblePreferred && j.tt.NewIssueDate <= theCalcDate)
							sisId = SeriesIssueStatus.ConvertedPreferred;
					}
					j.inc.SeriesIssueStatusID = sisId;

					var unitsExercised = j.inc.TotalUnits;
					if (j.tt == null || j.tt.TransactionTypeID.In(TransactionTypes.ExerciseOption, TransactionTypes.ExerciseStockAppreciationRight, TransactionTypes.ExerciseWarrant, TransactionTypes.ConvertConvertibleDebt))
						unitsExercised = j.tt != null ? j.tt.UnitsExercised : 0;
					j.inc.UnitsExercised = unitsExercised;
				});

			//	Set cancelled status
			var tempTran2 = incData
				.Join(
					ClientData.v_cc_SeriesIssueLedgerData,
					inc => inc.IssueID,
					sil => sil.IssueID,
					(inc, sil) => new { inc, sil })
				.Join(
					ClientData.v_cc_SeriesIssueTransactionData
						.Where(sit => ((TransactionTypes)sit.TransactionTypeID)
							.In(TransactionTypes.CancelEquity, TransactionTypes.CancelOption, TransactionTypes.CancelWarrant, TransactionTypes.CancelStockAppreciationRight)),
					j1 => j1.sil.TransactionID,
					sit => sit.TransactionID,
					(j1, sit) => new { j1.inc, j1.sil, sit })
				.Join(
					ClientData.v_cc_series_issueData.Where(si => si.CancellationDate <= theCalcDate),
					j2 => j2.inc.IssueID,
					si => si.IssueID,
					(j2, si) => new { j2.inc.IssueID, EndDate = si.CancellationDate })
				.ToList();

			//	Set Transfered status
			incData
				.Join(
					tempTran2,
					inc => inc.IssueID,
					tt => tt.IssueID,
					(inc, tt) => new { inc, tt })
				.ToList().ForEach(j =>
				{
					j.inc.EndDate = j.tt.EndDate;
					j.inc.SeriesIssueStatusID = SeriesIssueStatus.Cancelled;
				});

			incData.Where(inc => inc.EndDate == MaxDate)
				.LeftJoin(
					ClientData.v_cc_grant_issueData,
					inc => inc.IssueID,
					gi => gi.IssueID,
					(inc, gi) => new { inc, giExpirationDate = gi != null ? gi.ExpirationDate : null })
				.LeftJoin(
					ClientData.v_cc_SAR_issueData,
					j1 => j1.inc.IssueID,
					sari => sari.IssueID,
					(j1, sari) => new { j1.inc, j1.giExpirationDate, sariExpirationDate = sari != null ? sari.ExpirationDate : null })
				.ToList().ForEach(j => j.inc.EndDate = j.giExpirationDate ?? j.sariExpirationDate ?? MaxDate);

			var ids = ClientData.v_cc_ExerciseTransferLedgerData.Select(etl => etl.OldIssueID).Distinct().ToDictionary(k => k);

			//	Set cancelled status
			incData
				.Join(
					ClientData.v_cc_series_issueData
						.Where(si => si.CancellationDate.HasValue && theCalcDate >= si.CancellationDate && !ids.ContainsKey(si.IssueID)),
					inc => inc.IssueID,
					si => si.IssueID,
					(inc, si) => new { inc, si.CancellationDate })
				.ToList().ForEach(j =>
				{
					j.inc.EndDate = j.CancellationDate;
					j.inc.SeriesIssueStatusID = SeriesIssueStatus.Cancelled;
				});

			//	Get Expiration/forfeit
			var gIssueSID = ClientData.v_cc_grant_issueData.Select(gi => new
			{
				gi.IssueID,
				gi.ExpirationDate,
				gi.TerminationDate
			}).Concat(
				ClientData.v_cc_SAR_issueData.Select(sari => new
				{
					sari.IssueID,
					sari.ExpirationDate,
					TerminationDate = (DateTime?)null
				}))
				.ToList();

			incData.Where(inc => !inc.SeriesIssueStatusID.In(SeriesIssueStatus.FullyExercised, SeriesIssueStatus.Cancelled))
				.Join(
					ClientData.v_cc_series_issueData,
					inc => inc.IssueID,
					si => si.IssueID,
					(inc, si) => new { inc, si })
				 .Join(
					ClientData.v_cc_securityseriesData,
					j1 => j1.si.SecuritySeriesID,
					ss => ss.SecuritySeriesID,
					(j1, ss) => new { j1.inc, j1.si, ss })
				.Join(
					ClientData.ems_cc_security_issue_typeData,
					j2 => j2.ss.SecurityIssueTypeID,
					sit => sit.SecurityIssueTypeID,
					(j2, sit) => new { j2.inc, j2.si, sit })
				.Join(
					gIssueSID,
					j3 => j3.inc.IssueID,
					gi => gi.IssueID,
					(j3, gi) => new { j3.inc, j3.si, j3.sit, gi })
				.Join(
					ClientData.v_cc_client_affiliateData,
					j4 => j4.si.AffiliateID,
					ca => ca.AffiliateID,
					(j4, ca) => new { j4.inc, j4.si, j4.sit, j4.gi, ca })
				.LeftJoin(
					ClientData.v_cc_OptionPlanData,
					j5 => j5.si.SecuritySeriesID,
					op => op.SecuritySeriesID,
					(j5, op) => new { j5.inc, j5.si, j5.sit, j5.gi, j5.ca, op })
				.LeftJoin(
					ClientData.v_cc_WarrantData,
					j6 => j6.si.SecuritySeriesID,
					w => w.SecuritySeriesID,
					(j6, w) => new { j6.inc, j6.si, j6.sit, j6.gi, j6.ca, j6.op, w })
				.LeftJoin(
					ClientData.v_cc_stock_appreciation_rightData,
					j7 => j7.si.SecuritySeriesID,
					sar => sar.SecuritySeriesID,
					(j7, sar) => new { j7.inc, j7.si, j7.sit, j7.gi, j7.ca, j7.op, j7.w, sar })
				.LeftJoin(
					ClientData.v_cc_employeeData,
					j8 => j8.ca.AffiliateID,
					ce => ce.AffiliateID,
					(j8, ce) => new { j8.inc, j8.si, j8.sit, j8.gi, j8.op, j8.w, j8.sar, ce })
				.ToList().ForEach(j =>
				{
					// Left Join: ce, op, sar, w
					var incSisId = j.inc.SeriesIssueStatusID;   // Default to current value
					var sitSimtId = (SecurityMacTypes)j.sit.SecurityIssueMacroTypeID;

					//	Assign Left Join items to nullable variables
					var ceTerminationDate = j.ce != null ? j.ce.TerminationDate : null;
					var opDaysAfterTermination = j.op != null ? (short?)j.op.DaysAfterTermination : null;
					var opExerciseExpiration = j.op != null ? (short?)j.op.ExerciseExpiration : null;
					var sarDaysAfterTermination = j.sar != null ? j.sar.DaysAfterTermination : null;
					var sarExpireTime = j.sar != null ? (short?)j.sar.ExpireTime : null;
					var sarExpireType = j.sar != null ? (byte?)j.sar.ExpireType : null;
					var wExerciseExpiration = j.w != null ? j.w.ExerciseExpiration : null;

					//	Handle the case statement
					if (sitSimtId == SecurityMacTypes.Option)
					{
						if ((j.gi.ExpirationDate ?? j.si.OriginalIssueDate.AddMonths(opExerciseExpiration)) <= theCalcDate)
							incSisId = SeriesIssueStatus.Expired;
						else if (ceTerminationDate.HasValue && theCalcDate >= fnGetTermDate(ceTerminationDate, opDaysAfterTermination, j.si.DaysAfterTermination))
							incSisId = SeriesIssueStatus.Forfeit;
					}
					else if (sitSimtId == SecurityMacTypes.Warrant)
					{
						if ((j.gi.ExpirationDate ?? j.si.OriginalIssueDate.AddMonths(wExerciseExpiration)) <= theCalcDate)
							incSisId = SeriesIssueStatus.Expired;
					}
					else if (sitSimtId == SecurityMacTypes.StockAppreciationRight)
					{
						int? months = null;
						if (sarExpireType.HasValue)
						{
							var expireType = (ExpireTypes)sarExpireType;
							if (expireType == ExpireTypes.Months)
								months = sarExpireTime;
							else if (expireType == ExpireTypes.Years)
								months = sarExpireTime * 12;
						}
						if (!((j.gi.ExpirationDate ?? j.si.OriginalIssueDate.AddMonths(months)) > theCalcDate))
						{
							if (ceTerminationDate.HasValue && theCalcDate >= fnGetTermDate(ceTerminationDate, sarDaysAfterTermination, j.si.DaysAfterTermination))
								incSisId = SeriesIssueStatus.Forfeit;
							else
								incSisId = SeriesIssueStatus.Expired;
						}
					}
					j.inc.SeriesIssueStatusID = incSisId;

					var incEndDate = j.inc.EndDate; // Default to current value
					if (sitSimtId == SecurityMacTypes.Option)
					{
						if (ceTerminationDate.HasValue)
							incEndDate = fnGetTermDate(ceTerminationDate, opDaysAfterTermination, j.si.DaysAfterTermination);
					}
					else if (sitSimtId == SecurityMacTypes.StockAppreciationRight)
					{
						if (ceTerminationDate.HasValue)
							incEndDate = fnGetTermDate(ceTerminationDate, sarDaysAfterTermination, j.si.DaysAfterTermination);
					}
					j.inc.EndDate = incEndDate;
				});

			ClientData.morphSeriesIssueInclusionDatesData = incData.Select(inc => new SeriesIssueInclusionDatesTable()
			{
				IssueID = inc.IssueID,
				StartDate = inc.StartDate,
				EndDate = inc.EndDate,
				SeriesIssueStatusID = inc.SeriesIssueStatusID,
				UnitsExercised = inc.UnitsExercised.Value
			}).OrderBy(inc => inc.IssueID).ToList();

			return ClientData.morphSeriesIssueInclusionDatesData;
		}

		[Transaction]
		public List<NewIssues> spSetupIssueTables(int? scenarioId)
		{
			ClientData.PullData(ProcedureNames.spSetupIssueTables);
			return ClientData.spSetupIssueTables(scenarioId, _timer);
		}

		[Transaction]
		public List<SeriesDebtDetail> spGetSeriesDebtDetail(int? scenarioID, int? affiliateID, DateTime? calcDate, bool showAll = false)
		{
			ClientData.PullData(ProcedureNames.spGetSeriesDebtDetail);
			DateTime theCalcDate = (calcDate ?? DateTime.Now).Date;

			spGetSeriesIssueInclusionDatesNew(theCalcDate);
			spSetupIssueTables(scenarioID);

			return ClientData.morphSeriesIssueData
				.LeftJoin(
					ClientData.morphDebtIssueData,
					si => si.IssueID,
					di => di.IssueID,
					(si, di) => new { si, di })
				.LeftJoin(
					ClientData.morphSeriesIssueInclusionDatesData.Where(siid => theCalcDate >= siid.StartDate && (showAll || (!showAll && theCalcDate < siid.EndDate))),
					j1 => j1.si.IssueID,
					siid => siid.IssueID,
					(j1, siid) => new { j1.si, j1.di, siid })
				.LeftJoin(
					ClientData.ems_cc_SeriesIssueStatusData,
					j2 => j2.siid != null ? (SeriesIssueStatus?)j2.siid.SeriesIssueStatusID : null,
					sis => (SeriesIssueStatus?)sis.SeriesIssueStatusID,
					(j2, sis) => new { j2.si, j2.di, j2.siid, sis })
				.Join(
					ClientData.morphDebtData,
					j3 => j3.si.SecuritySeriesID,
					d => d.SecuritySeriesID,
					(j3, d) => new { j3.si, j3.di, j3.siid, j3.sis, d })
				.Join(
					ClientData.v_cc_security_series_with_proposedData,
					j4 => j4.si.SecuritySeriesID,
					ss => ss.SecuritySeriesID,
					(j4, ss) => new { j4.si, j4.di, j4.siid, j4.d, j4.sis, ss })
				.LeftJoin(
					ClientData.v_cc_ExerciseTransferLedgerData,
					j5 => j5.si.IssueID,
					etl => etl.OldIssueID,
					(j5, etl) => new { j5.si, j5.di, j5.siid, j5.d, j5.sis, j5.ss, etl })
				.LeftJoin(
					ClientData.morphCertificateIssueData,
					j6 => j6.etl != null ? (int?)j6.etl.NewIssueID : null,
					ci => ci.IssueID,
					(j6, ci) => new { j6.si, j6.di, j6.siid, j6.d, j6.sis, j6.ss, j6.etl, ci })
				.Where(j => (j.si.AffiliateID == affiliateID || affiliateID == null) && ((showAll && j.siid != null && theCalcDate >= j.siid.StartDate) || j.siid != null))
				.Select(
					j =>
					{
						var debtConverted = j.siid == null || j.ci == null ? 0m : (j.ci.CostBasis - (j.d.ConvertPPS ?? 0m) * j.siid.UnitsExercised) ?? 0m;
						var debtUnconverted = j.siid == null ? (decimal?)null : j.di.DebtIssued - (theCalcDate < j.siid.EndDate ? 0m : j.di.DebtIssued);

						return new SeriesDebtDetail()
						{
							SecuritySeriesID = j.si.SecuritySeriesID,
							//SecuritySeriesGUID = j.ss.SecuritySeriesGUID,
							IssueID = j.si.IssueID,
							PaymentTypeID = (DebtPaymentType)j.d.PaymentTypeID,
							CalcTypeID = j.d.IsAmortized ? 0m : (DebtCalcType)j.d.CalcTypeID,
							Principal = j.ss.PoDebtIssued != null ? j.ss.PoDebtIssued.Value : j.di.DebtIssued ?? 0m,
							FrequencyID = (DebtFreqency)j.d.FrequencyID,
							IsAmortized = j.d.IsAmortized,
							DebtName = j.ss.Name,
							ConvertPPS = j.d.ConvertPPS ?? 0m,
							ConvertSeriesID = j.d.ConvertSeriesID,
							ConvertDiscount = j.d.ConvertDiscount ?? 0m,
							ConvertInterestCT = j.d.ConvertInterestCT,
							TotalUnits = 0m,
							SecurityIssueTypeID = (SecurityIssueTypes)j.ss.SecurityIssueTypeID,
							DebtConverted = debtConverted,
							DebtUnconverted = (SecurityIssueTypes)j.ss.SecurityIssueTypeID == SecurityIssueTypes.Debt ? null : debtUnconverted,
							UnitsIssued = 0m,
							Name = j.ss.Name,
							IsConvertible = 1,
							DebtIntoCommon = ClientData.v_cc_security_series_with_proposedData.Where(ss => ss.SecuritySeriesID == j.d.ConvertSeriesID && ss.IsCommon).Any(),
							ComDate = j.si.VestStartDate,
							MaturityDate = DateTime.Now.Date,
							AffiliateID = j.si.AffiliateID,
							ClientProvidedID = j.si.ClientProvidedID,
							OriginalIssueDate = j.si.OriginalIssueDate,
							SeriesIssueStatusDesc = j.sis != null ? j.sis.SeriesIssueStatusDesc : null,
							DaysInYear = (DebtDaysYears)j.d.DaysInYear
						};
					}
					)
				.OrderBy(j => j.SecuritySeriesID).ThenBy(j => j.IssueID)
				.ToList();

		}

		[Transaction]
		public List<CascadeOptionAnalysisDebt> spGetCascadeOptionAnalysisDebt(int? scenarioID, DateTime? calcDate)
		{
			ClientData.PullData(ProcedureNames.spGetCascadeOptionAnalysisDebt);
			DateTime theCalcDate = (calcDate ?? DateTime.Now).Date;

			//	Clear any previously processed scenarios
			ResetToNoScenario();

			spGetSeriesIssueInclusionDatesNew(theCalcDate);
			spSetupIssueTables(scenarioID);
			var vuil = spGetVestedUnitsIssue(null, null, theCalcDate, scenarioID, null);

			var t = ClientData.morphSeriesIssueData
				.LeftJoin(
					ClientData.morphSeriesIssueInclusionDatesData,
					si => si.IssueID,
					siid => siid.IssueID,
					(si, siid) => new { si, siid })
				.LeftJoin(
					ClientData.morphDebtIssueData,
					j1 => j1.si.IssueID,
					di => di.IssueID,
					(j1, di) => new { j1.si, j1.siid, di })
				.Join(
					ClientData.v_cc_security_series_with_proposedData,
					j2 => j2.si.SecuritySeriesID,
					ss => ss.SecuritySeriesID,
					(j2, ss) => new { j2.si, j2.siid, j2.di, ss })
				.LeftJoin(
					ClientData.morphDebtData,
					j3 => j3.si.SecuritySeriesID,
					d => d.SecuritySeriesID,
					(j3, d) => new { j3.si, j3.siid, j3.di, j3.ss, d })
				.Join(
					ClientData.ems_cc_security_issue_typeData,
					j4 => j4.ss.SecurityIssueTypeID,
					sit => sit.SecurityIssueTypeID,
					(j4, sit) => new { j4.si, j4.siid, j4.di, j4.ss, j4.d, sit })
				.LeftJoin(
					ClientData.v_cc_ExerciseTransferLedgerData,
					j5 => j5.si.IssueID,
					etl => etl.OldIssueID,
					(j5, etl) => new { j5.si, j5.siid, j5.di, j5.ss, j5.d, j5.sit, etl })
				.LeftJoin(
					ClientData.morphCertificateIssueData,
					j6 => j6.etl != null ? (int?)j6.etl.NewIssueID : null,
					ci => ci.IssueID,
					(j6, ci) => new { j6.si, j6.siid, j6.di, j6.ss, j6.d, j6.sit, j6.etl, ci })
				.Where(j => j.siid.SeriesIssueStatusID.In(SeriesIssueStatus.Active, SeriesIssueStatus.PartiallyConverted) &&
							(SecurityIssueTypes)j.ss.SecurityIssueTypeID == SecurityIssueTypes.ConDebt &&
							((j.siid != null) ? j.siid.StartDate : null) <= theCalcDate)
				.Select(
					j =>
					{
						var debtConverted = j.ci == null ? 0m : j.ci.CostBasis ?? 0m;

						return new CascadeOptionAnalysisDebt
						{
							IssueID = j.si.IssueID,
							SecuritySeriesID = j.si.SecuritySeriesID,
							CalcTypeID = j.d.IsAmortized ? 0 : (DebtCalcType)j.d.CalcTypeID,
							ConvertPPS = j.d.ConvertPPS ?? 0m,
							PaymentTypeID = (DebtPaymentType)j.d.PaymentTypeID,
							InvestorID = j.si.AffiliateID,
							Principal = (SecurityIssueTypes)j.ss.SecurityIssueTypeID == SecurityIssueTypes.Debt ? j.d.Principal : j.di.DebtIssued ?? 0m,
							FrequencyID = (DebtFreqency)j.d.FrequencyID,
							IsAmortized = j.d.IsAmortized,
							ConvertSeriesID = j.d.ConvertSeriesID,
							ConvertDiscount = j.d.ConvertDiscount ?? 0m,
							ConvertIntersectCT = j.d.ConvertInterestCT,
							DebtConverted = debtConverted,
							DebtUnconverted = j.di.DebtIssued - (j.siid != null && j.siid.SeriesIssueStatusID != SeriesIssueStatus.ConvertedDebt ? 0m : j.di.DebtIssued),
							DebtIntoCommon = ClientData.v_cc_security_series_with_proposedData.Where(ss => ss.SecuritySeriesID == j.d.ConvertSeriesID && ss.IsCommon).Any(),
							DebtIntoSeniority = ClientData.v_cc_preferred_with_proposedData
													.LeftJoin(
														ClientData.v_cc_ClientOutcomeScenarioSeniorityWithProposedData.Where(coss => coss.ScenarioID == scenarioID),
														p => p.SecuritySeriesID,
														coss => coss.SecuritySeriesID,
														(p, coss) => new { p, coss })
													.Where(s => s.p.SecuritySeriesID == (int)j.d.ConvertSeriesID)
													.Select(s => (byte?)(s.coss != null ? s.coss.Seniority : s.p.Seniority)).FirstOrDefault(),
							DebtIntoSeriesName = ClientData.v_cc_security_series_with_proposedData.Where(p => p.SecuritySeriesID == (int)j.d.ConvertSeriesID).First().Name,
							OriginalIssueDate = j.si.OriginalIssueDate,
							SecuritySeriesName = j.ss.Name,
							ClientProvidedID = j.si.ClientProvidedID,
							UnitsIssued = j.si.UnitsIssued,
							ExPrevious = ClientData.v_cc_ExerciseTransferLedgerData.Where(s => s.OldIssueID == j.si.IssueID).Sum(s => s.UnitsExercised)
						};
					}
					)
				.OrderBy(j => j.ConvertPPS)
				.ToList();

			return t;

		}
		public List<CascadeOutcomeBaseData> spGetCascadeOutcomeBaseData(int? securitySeriesID = null, DateTime? endDate = null, int? issueID = null, int? affiliateID = null, bool? paysOnRedemption = null, bool? paysOnLiquidation = null, bool? paysOnConvert = null, decimal daysInYear = 365m, int? scenarioID = null)
		{
			ClientData.PullData(ProcedureNames.spGetCascadeOutcomeBaseData);
			DateTime theCalcDate = (endDate ?? DateTime.Now).Date;

			//	Clear any previously processed scenarios
			ResetToNoScenario();

			spGetSeriesIssueInclusionDatesNew(theCalcDate);
			spSetupIssueTables(scenarioID);
			var vestedUnitsIssueLevel = spGetVestedUnitsIssue(issueID, affiliateID, theCalcDate, scenarioID, null);

			//	These WHERE clauses are used throughout, so pre-filter
			var seriesIssueDataPrefiltered = ClientData.morphSeriesIssueData
				.Where(si =>
					(securitySeriesID == null || si.SecuritySeriesID == securitySeriesID) &&
					(issueID == null || si.IssueID == issueID) &&
					(affiliateID == null || si.AffiliateID == affiliateID))
				.ToList();
			var seriesIssueInclusionDatesDataPrefiltered = ClientData.morphSeriesIssueInclusionDatesData
				.Where(siid => siid.SeriesIssueStatusID == SeriesIssueStatus.Active && siid.StartDate <= theCalcDate)
				.ToList();

			var issueBaseData = seriesIssueDataPrefiltered
				.Join(
					ClientData.morphCertificateIssueData,
					si => si.IssueID,
					ci => ci.IssueID,
					(si, ci) => new { si, ci })
				.Join( // was a Left Join, but Where clause would exclude NULL
					seriesIssueInclusionDatesDataPrefiltered,
					j => j.si.IssueID,
					siid => siid.IssueID,
					(j, siid) => new { j.si, j.ci, siid })
				.Join(
					ClientData.v_cc_SecuritySeriesScheduleWithProposedData,
					j => j.si.SecuritySeriesID,
					sss => sss.SecuritySeriesID,
					(j, sss) => new { j.si, j.ci, j.siid, sss })
				.Join(
					ClientData.v_cc_ScheduleDefinitionData,
					j => j.sss.ScheduleID,
					sd => sd.ScheduleID,
					(j, sd) => new { j.si, j.ci, j.siid, j.sss, sd })
				.Join(
					ClientData.v_cc_ScheduleData,
					j => j.sss.ScheduleID,
					s => s.ScheduleID,
					(j, s) => new { j.si, j.ci, j.siid, j.sss, j.sd, s })
				.LeftJoin(
					ClientData.v_cc_client_affiliateData,
					j => j.si.AffiliateID,
					ca => ca.AffiliateID,
					(j, ca) => new { j.si, j.ci, j.siid, j.sss, j.sd, j.s, ca })
				.Join(
					ClientData.v_cc_preferred_with_proposedData,
					j => j.si.SecuritySeriesID,
					p => p.SecuritySeriesID,
					(j, p) => new { j.si, j.ci, j.siid, j.sss, j.sd, j.s, j.ca, p })
				.Select(j =>
				{
					string entityName = j.ca != null ? j.ca.EntityName : null;
					string firstName = j.ca != null ? j.ca.FirstName : null;
					string middleName = j.ca != null ? j.ca.MiddleName : null;
					string lastName = j.ca != null ? j.ca.LastName : null;
					string suffix = j.ca != null ? j.ca.Suffix : null;
					return new
					{
						j.sd.Ordinal,
						j.sd.ScheduleID,
						j.si.IssueID,
						j.si.AffiliateID,
						j.si.SecuritySeriesID,
						Name = fnGetFullName(entityName, firstName, middleName, lastName, suffix),
						OriginalIssueDate = j.ci.OriginalIssueDate ?? j.si.OriginalIssueDate,
						j.si.UnitsIssued,
						j.sd.InputVariable,
						j.p.PricePerUnit,
						sdStartDate = j.sd.StartDate,
						j.sd.StartMonth,
						siDate = j.si.OriginalIssueDate,
						ciDate = j.ci.OriginalIssueDate,
						StartDate = fnGetScheduleStartDate(j.sd.StartDate, j.sd.StartMonth, j.ci.OriginalIssueDate ?? j.si.OriginalIssueDate),
						EndDate = fnGetScheduleEndDate(j.sd.StartDate, j.sd.EndDate, j.sd.EndMonth, j.sd.IsExpiring, j.sd.IsOngoing, j.ci.OriginalIssueDate ?? j.si.OriginalIssueDate)
					};
				})
				.ToList();

			var preferenceDataDefinition = seriesIssueDataPrefiltered
				.Join(
					ClientData.v_cc_SecuritySeriesScheduleWithProposedData,
					si => si.SecuritySeriesID,
					sss => sss.SecuritySeriesID,
					(si, sss) => new { si, sss })
				.Join(  // was a Left Join, but Where clause would exclude NULL
					seriesIssueInclusionDatesDataPrefiltered,
					j => j.si.IssueID,
					siid => siid.IssueID,
					(j, siid) => new { j.si, j.sss, siid })
				.Join(
					ClientData.v_cc_ScheduleDefinitionData,
					j => j.sss.ScheduleID,
					sd => sd.ScheduleID,
					(j, sd) => new { j.si, j.sss, j.siid, sd })
				.Join(
					ClientData.v_cc_ScheduleData.Where(s => (ScheduleTypes)s.ScheduleTypeID == ScheduleTypes.Preference),
					j => j.sss.ScheduleID,
					s => s.ScheduleID,
					(j, s) => new { j.si, j.sss, j.siid, j.sd, s })
				.Join(
					ClientData.v_cc_preferred_with_proposedData,
					j => j.si.SecuritySeriesID,
					p => p.SecuritySeriesID,
					(j, p) => new { j.si, j.sss, j.siid, j.sd, j.s, p })
				.Join(
					ClientData.v_cc_PreferenceWithProposedData,
					j => j.si.SecuritySeriesID,
					pre => pre.SecuritySeriesID,
					(j, pre) => new { j.si, j.sss, j.siid, j.sd, j.s, j.p, pre })
				.Join(
					issueBaseData.Where(isb => isb.StartDate <= theCalcDate && isb.EndDate >= theCalcDate),
					j => new { j.si.IssueID, j.sd.Ordinal, j.sd.ScheduleID, j.si.AffiliateID, j.si.SecuritySeriesID },
					isb => new { isb.IssueID, isb.Ordinal, isb.ScheduleID, isb.AffiliateID, isb.SecuritySeriesID },
					(j, isb) => new { j.si, j.sss, j.siid, j.sd, j.s, j.p, j.pre, isb })
				 .OrderBy(j => j.si.AffiliateID).ThenBy(j => j.si.IssueID).ThenBy(j => j.sd.Ordinal)
				.Select(j =>
				{
					decimal? bl = 0;
					if (j.pre.PreferencePrice == null)
						bl = j.p.PricePerUnit * j.si.UnitsIssued * j.sd.InputVariable;
					else if (j.pre.PreferencePrice.HasValue)
						bl = j.pre.PreferencePrice * j.si.UnitsIssued;

					decimal? cl = 0;
					if (j.pre.PreferencePrice == null && j.p.IsParticipating)
						cl = j.p.PricePerUnit * j.si.UnitsIssued * j.sd.InputVariable;
					else if (j.pre.PreferencePrice.HasValue && j.p.IsParticipating)
						cl = j.pre.PreferencePrice * j.si.UnitsIssued;
					return new
					{
						j.sd.Ordinal,
						j.sd.ScheduleID,
						j.si.IssueID,
						j.si.AffiliateID,
						j.si.SecuritySeriesID,
						BaseLiquidation = bl,
						ConvertedLiquidation = cl,
						j.sd.InputVariable
					};
				});
			//	No .ToList(), only used once

			var preferenceData = preferenceDataDefinition
				.GroupBy(pdd => new { pdd.SecuritySeriesID, pdd.IssueID })
				.Select(g => new
				{
					g.Key.SecuritySeriesID,
					g.Key.IssueID,
					BaseLiquidation = g.Sum(a => a.BaseLiquidation),
					ConvertedLiquidation = g.Sum(a => a.ConvertedLiquidation)
				});
			//	No .ToList(), only used once

			//	Get Liquidation and converted Dividend Data
			var dividendScheduleDefinition = seriesIssueDataPrefiltered
				.Join(
					ClientData.v_cc_SecuritySeriesScheduleWithProposedData,
					si => si.SecuritySeriesID,
					sss => sss.SecuritySeriesID,
					(si, sss) => new { si, sss })
				.Join(  // was a Left Join, but Where clause would exclude NULL
					seriesIssueInclusionDatesDataPrefiltered,
					j => j.si.IssueID,
					siid => siid.IssueID,
					(j, siid) => new { j.si, j.sss, siid })
				.Join(
					ClientData.v_cc_ScheduleDefinitionData,
					j => j.sss.ScheduleID,
					sd => sd.ScheduleID,
					(j, sd) => new { j.si, j.sss, j.siid, sd })
				.Join(
					ClientData.v_cc_ScheduleData.Where(s => (ScheduleTypes)s.ScheduleTypeID == ScheduleTypes.Dividend),
					j => j.sss.ScheduleID,
					s => s.ScheduleID,
					(j, s) => new { j.si, j.sss, j.siid, j.sd, s })
				.Join(
					ClientData.v_cc_preferred_with_proposedData,
					j => j.si.SecuritySeriesID,
					p => p.SecuritySeriesID,
					(j, p) => new { j.si, j.sss, j.siid, j.sd, j.s, p })
				.Join(
					ClientData.v_cc_DividendWithProposedData,
					j => j.si.SecuritySeriesID,
					d => d.SecuritySeriesID,
					(j, d) => new { j.si, j.sss, j.siid, j.sd, j.s, j.p, d })
				.Join(
					ClientData.EMS_CC_FrequencyData,
					j => j.d.DivFrequencyID,
					f => f.FrequencyID,
					(j, f) => new { j.si, j.sss, j.siid, j.sd, j.s, j.p, j.d, f })
				//	vRedemptionWithProposed (not used in query)
				//	vPreferenceWithProposed (not used in query)
				.LeftJoin(
					ClientData.v_cc_ConvertibleWithProposedData,
					j => j.si.SecuritySeriesID,
					conv => conv.SecuritySeriesID,
					(j, conv) => new { j.si, j.sss, j.siid, j.sd, j.s, j.p, j.d, j.f, conv })
				.Join(
					issueBaseData.Where(isb => theCalcDate > isb.StartDate),
					j => new { j.si.IssueID, j.sd.Ordinal, j.si.AffiliateID, j.si.SecuritySeriesID, j.sd.ScheduleID },
					isb => new { isb.IssueID, isb.Ordinal, isb.AffiliateID, isb.SecuritySeriesID, isb.ScheduleID },
					(j, isb) => new { j.si, j.sss, j.siid, j.sd, j.s, j.p, j.d, j.f, j.conv, isb })
				.Select(j =>
				{

					var dctId = (DebtCalcType)j.d.DivCalcTypeID;
					decimal? ldp = 0;
					if (dctId == DebtCalcType.NonCompound && j.d.PaysOnLiquidation)
						ldp = j.p.PricePerUnit * j.si.UnitsIssued;
					else if (dctId == DebtCalcType.Compound && j.d.PaysOnLiquidation)
						ldp = j.p.PricePerUnit * j.si.UnitsIssued;

					decimal? cdp = 0;
					if (dctId == DebtCalcType.NonCompound && j.conv != null && j.d.PaysOnConvert)
						cdp = j.p.PricePerUnit * j.si.UnitsIssued;
					else if (dctId == DebtCalcType.Compound && j.conv != null && j.d.PaysOnConvert)
						cdp = j.p.PricePerUnit * j.si.UnitsIssued;

					var sptId = j.d.StockPaymentTypeID.HasValue ? (DividendPaymentType)j.d.StockPaymentTypeID : unchecked((DividendPaymentType)(-1));
					decimal? spt = null;
					if (sptId == DividendPaymentType.NA)
						spt = -1;
					else if (sptId == DividendPaymentType.InterestAccrues)
						spt = j.d.FixedValuePaymentPrice;
					else if (sptId == DividendPaymentType.InterestPaid)
						spt = j.p.PricePerUnit;

					return new
					{
						j.sd.Ordinal,
						j.sd.ScheduleID,
						j.si.IssueID,
						j.si.AffiliateID,
						j.si.SecuritySeriesID,
						LiquidationDividend = -1m,
						LiquidationDividendPrin = ldp,
						DivCalcTypeID = dctId,
						CalcFrequency = j.f.FrequencyID,
						j.d.DivPaymentTypeID,
						DivStartDate = j.isb.StartDate,
						j.d.DaysInYear,
						ConvertedDividend = -1m,
						ConvertedDividendPrin = cdp,
						j.d.PaysInID,
						StockPaymentType = spt
					};
				});
			//	No .ToList(), only used once

			var dividendData = dividendScheduleDefinition
				.GroupBy(g => new { g.SecuritySeriesID, g.IssueID, g.PaysInID, g.StockPaymentType })
				.Select(g => new
				{
					g.Key.SecuritySeriesID,
					g.Key.IssueID,
					g.Key.PaysInID,
					g.Key.StockPaymentType,
					LiquidationDividend = g.Sum(a => a.LiquidationDividend),
					ConvertedDividend = g.Sum(a => a.ConvertedDividend),
					LiquidationDividendPrin = g.Max(a => a.LiquidationDividendPrin),
					ConvertedDividendPrin = g.Max(a => a.ConvertedDividendPrin),
					DivCalcTypeID = g.Max(a => a.DivCalcTypeID),
					CalcFrequency = g.Max(a => a.CalcFrequency),
					DivPaymentTypeID = g.Max(a => a.DivPaymentTypeID),
					DivStartDate = g.Min(a => a.DivStartDate),
					DaysInYear = g.Max(a => a.DaysInYear),
				});
			//	No .ToList(), only used once

			//	Get redemption Dividend
			var redemptionDividendScheduleDefinition = seriesIssueDataPrefiltered
				.Join(
					ClientData.v_cc_SecuritySeriesScheduleWithProposedData,
					si => si.SecuritySeriesID,
					sss => sss.SecuritySeriesID,
					(si, sss) => new { si, sss })
				.Join(
					seriesIssueInclusionDatesDataPrefiltered,
					j => j.si.IssueID,
					siid => siid.IssueID,
					(j, siid) => new { j.si, j.sss, siid })
				.Join(
					ClientData.morphCertificateIssueData,
					j => j.si.IssueID,
					ci => ci.IssueID,
					(j, ci) => new { j.si, j.sss, j.siid, ci })
				.Join(
					ClientData.v_cc_ScheduleDefinitionData,
					j => j.sss.ScheduleID,
					sd => sd.ScheduleID,
					(j, sd) => new { j.si, j.sss, j.siid, j.ci, sd })
				.Join(
					ClientData.v_cc_ScheduleData.Where(s => (ScheduleTypes)s.ScheduleTypeID == ScheduleTypes.Dividend),
					j => j.sss.ScheduleID,
					s => s.ScheduleID,
					(j, s) => new { j.si, j.sss, j.siid, j.ci, j.sd, s })
				.Join(
					ClientData.v_cc_SecuritySeriesScheduleWithProposedData,
					j => j.si.SecuritySeriesID,
					sss2 => sss2.SecuritySeriesID,
					(j, sss2) => new { j.si, j.sss, j.siid, j.ci, j.sd, j.s, sss2 })
				.Join(
					ClientData.v_cc_ScheduleDefinitionData,
					j => j.sss2.ScheduleID,
					sd2 => sd2.ScheduleID,
					(j, sd2) => new { j.si, j.sss, j.siid, j.ci, j.sd, j.s, j.sss2, sd2 })
				.Join(
					ClientData.v_cc_ScheduleData.Where(s2 => (ScheduleTypes)s2.ScheduleTypeID == ScheduleTypes.Redemption),
					j => j.sd2.ScheduleID,
					s2 => s2.ScheduleID,
					(j, s2) => new { j.si, j.sss, j.siid, j.ci, j.sd, j.s, j.sss2, j.sd2, s2 })
				.Join(
					ClientData.v_cc_preferred_with_proposedData,
					j => j.si.SecuritySeriesID,
					p => p.SecuritySeriesID,
					(j, p) => new { j.si, j.sss, j.siid, j.ci, j.sd, j.s, j.sss2, j.sd2, j.s2, p })
				.LeftJoin(
					ClientData.v_cc_RedemptionWithProposedData,
					j => j.si.SecuritySeriesID,
					r => r.SecuritySeriesID,
					(j, r) => new { j.si, j.sss, j.siid, j.ci, j.sd, j.s, j.sss2, j.sd2, j.s2, j.p, r })
				.Join(
					ClientData.v_cc_DividendWithProposedData.Where(d => d.PaysInID == 0),
					j => j.si.SecuritySeriesID,
					d => d.SecuritySeriesID,
					(j, d) => new { j.si, j.sss, j.siid, j.ci, j.sd, j.s, j.sss2, j.sd2, j.s2, j.p, j.r, d })
				.Join(
					ClientData.EMS_CC_FrequencyData,
					j => j.d.DivFrequencyID,
					f => f.FrequencyID,
					(j, f) => new { j.si, j.sss, j.siid, j.ci, j.sd, j.s, j.sss2, j.sd2, j.s2, j.p, j.r, j.d, f })
				.Join(
					issueBaseData,
					j => new { j.si.IssueID, j.sd.Ordinal, j.sd.ScheduleID, j.si.AffiliateID, j.si.SecuritySeriesID },
					isb => new { isb.IssueID, isb.Ordinal, isb.ScheduleID, isb.AffiliateID, isb.SecuritySeriesID },
					(j, isb) => new { j.si, j.sss, j.siid, j.ci, j.sd, j.s, j.sss2, j.sd2, j.s2, j.p, j.r, j.d, j.f, isb })
				 .Where(j =>
				 {
					 var oiDate = j.ci.OriginalIssueDate ?? j.si.OriginalIssueDate;
					 return theCalcDate >= (j.sd2.StartDate ?? oiDate.AddMonths(j.sd2.StartMonth - 1)) &&
						 theCalcDate >= fnGetScheduleStartDate(j.sd2.StartDate, j.sd2.StartMonth, oiDate) &&
						 theCalcDate <= fnGetScheduleEndDate(j.sd2.StartDate, j.sd2.EndDate, j.sd2.EndMonth, j.sd2.IsExpiring, j.sd2.IsOngoing, oiDate);
				 })
				 .Select(j =>
				 {
					 var dctId = (DebtCalcType)j.d.DivCalcTypeID;
					 decimal? rdp = null;
					 if (dctId == DebtCalcType.NonCompound && j.r != null && j.d.PaysOnRedemption)
						 rdp = j.p.PricePerUnit * j.si.UnitsIssued;
					 else if (dctId == DebtCalcType.Compound && j.r != null && j.d.PaysOnRedemption)
						 rdp = j.p.PricePerUnit * j.si.UnitsIssued;
					 return new
					 {
						 j.sd.Ordinal,
						 j.sd.ScheduleID,
						 j.si.IssueID,
						 j.si.AffiliateID,
						 j.si.SecuritySeriesID,
						 RedemptionDividend = -1m,
						 RedemptionDividendPrin = rdp,
						 ip1 = j.sd.InputVariable,
						 ip2 = j.sd2.InputVariable
					 };
				 })
				 .OrderBy(j => j.AffiliateID).ThenBy(j => j.IssueID).ThenBy(j => j.Ordinal);
			//	No .ToList(), only used once

			var redemptionDividendData = redemptionDividendScheduleDefinition.GroupBy(g => new { g.SecuritySeriesID, g.IssueID })
				.Select(g => new
				{
					g.Key.SecuritySeriesID,
					g.Key.IssueID,
					RedemptionDividend = g.Sum(a => a.RedemptionDividend),
					RedemptionDividendPrin = g.Max(a => a.RedemptionDividendPrin)
				});
			//	No .ToList(), only used once

			//	Get redemption value
			var redemptionDataDefinition = seriesIssueDataPrefiltered
				.Join(
					ClientData.morphCertificateIssueData,
					si => si.IssueID,
					ci => ci.IssueID,
					(si, ci) => new { si, ci })
				.Join(
					seriesIssueInclusionDatesDataPrefiltered,
					j => j.si.IssueID,
					siid => siid.IssueID,
					(j, siid) => new { j.si, j.ci, siid })
				.Join(
					ClientData.v_cc_SecuritySeriesScheduleWithProposedData,
					j => j.si.SecuritySeriesID,
					sss => sss.SecuritySeriesID,
					(j, sss) => new { j.si, j.ci, j.siid, sss })
				.Join(
					ClientData.v_cc_ScheduleDefinitionData,
					j => j.sss.ScheduleID,
					sd => sd.ScheduleID,
					(j, sd) => new { j.si, j.ci, j.siid, j.sss, sd })
				.Join(
					ClientData.v_cc_ScheduleData.Where(s => (ScheduleTypes)s.ScheduleTypeID == ScheduleTypes.Redemption),
					j => j.sss.ScheduleID,
					s => s.ScheduleID,
					(j, s) => new { j.si, j.ci, j.siid, j.sss, j.sd, s })
				.Join(
					ClientData.v_cc_preferred_with_proposedData,
					j => j.si.SecuritySeriesID,
					p => p.SecuritySeriesID,
					(j, p) => new { j.si, j.ci, j.siid, j.sss, j.sd, j.s, p })
				.LeftJoin(
					ClientData.v_cc_RedemptionWithProposedData,
					j => j.si.SecuritySeriesID,
					r => r.SecuritySeriesID,
					(j, r) => new { j.si, j.ci, j.siid, j.sss, j.sd, j.s, j.p, r })
				.Join(
					issueBaseData,
					j => new { j.si.IssueID, j.sd.Ordinal, j.sd.ScheduleID, j.si.AffiliateID, j.si.SecuritySeriesID },
					isb => new { isb.IssueID, isb.Ordinal, isb.ScheduleID, isb.AffiliateID, isb.SecuritySeriesID },
					(j, isb) => new { j.si, j.ci, j.siid, j.sss, j.sd, j.s, j.p, j.r, isb })
				.Where(j =>
				{
					var oiDate = j.ci.OriginalIssueDate ?? j.si.OriginalIssueDate;
					return theCalcDate >= (j.sd.StartDate ?? oiDate.AddMonths(j.sd.StartMonth - 1)) &&
						theCalcDate >= fnGetScheduleStartDate(j.sd.StartDate, j.sd.StartMonth, oiDate) &&
						theCalcDate <= fnGetScheduleEndDate(j.sd.StartDate, j.sd.EndDate, j.sd.EndMonth, j.sd.IsExpiring, j.sd.IsOngoing, oiDate);
				})
				.Select(j =>
				{
					decimal? redemptionPercentage = j.r != null ? (decimal?)j.r.RedemptionPercentage : null;
					decimal? rl = 0;
					decimal mult = j.sd.InputVariable == 0 ? 0 : 1 - j.sd.InputVariable;
					if (j.r != null && redemptionPercentage <= j.sd.InputVariable)
						rl = redemptionPercentage * j.p.PricePerUnit * j.si.UnitsIssued * j.sd.InputVariable;
					else if (j.r != null && redemptionPercentage > j.sd.InputVariable)
						rl = redemptionPercentage * j.p.PricePerUnit * j.si.UnitsIssued * j.sd.InputVariable + (mult * j.si.UnitsIssued * j.p.PricePerUnit);
					return new
					{
						j.sd.Ordinal,
						j.sd.ScheduleID,
						j.si.IssueID,
						j.si.AffiliateID,
						j.si.SecuritySeriesID,
						RedemptionLiquidation = rl,
						RedemptionPercentage = redemptionPercentage,
						j.p.PricePerUnit,
						j.si.UnitsIssued,
						j.sd.InputVariable
					};
				})
				.OrderBy(j => j.AffiliateID).ThenBy(j => j.IssueID).ThenBy(j => j.Ordinal);
			//	No .ToList(), only used once

			var redemptionData = redemptionDataDefinition.GroupBy(g => new { g.SecuritySeriesID, g.IssueID })
				.Select(g => new
				{
					g.Key.SecuritySeriesID,
					g.Key.IssueID,
					RedemptionLiquidation = g.Sum(a => a.RedemptionLiquidation)
				});
			//	No .ToList(), only used once

			//	Get total Preferred
			var preferredTotal = seriesIssueDataPrefiltered
				.Join(
					ClientData.v_cc_preferred_with_proposedData,
					si => si.SecuritySeriesID,
					p => p.SecuritySeriesID,
					(si, p) => new { si, p })
				.Join(
					seriesIssueInclusionDatesDataPrefiltered,
					j => j.si.IssueID,
					siid => siid.IssueID,
					(j, siid) => new { j.si, j.p, siid })
				.LeftJoin(
					ClientData.v_cc_ConvertibleWithProposedData,
					j => j.si.SecuritySeriesID,
					conv => conv.SecuritySeriesID,
					(j, conv) => new { j.si, j.p, j.siid, conv })
				 .Select(j => new
				 {
					 j.si.IssueID,
					 j.si.AffiliateID,
					 j.si.SecuritySeriesID,
					 NumberOfPreferred = j.conv == null ? 0 : j.si.UnitsIssued * j.conv.ConversionFactor,
					 UnconvertedNumberOfPreferred = j.conv == null ? 0 : j.si.UnitsIssued,
					 RedeemableShares = j.si.UnitsIssued
				 });
			//	No .ToList(), only used once

			#region getNumberOfUnits
			Func<VestedUnitsIssueLevel, SeriesIssueTable, SecuritySeriesTable, decimal?> getNumberOfUnits = (vu, si, ss) =>
			{
				// Acceleration Percentage Logic:
				//   units = VestedUnits + ( UnvestedUnits * Acceleration % )
				// Note: On 9/30/2010, DJC authorized development to return fractional units
				// for vesting acceleration.
				var units = vu != null ? vu.VestedUnits : si.UnitsIssued;
				decimal? nou;
				if (!ss.VestsUponControlChange)
					nou = units;
				else
					// Acceleration percentage varies at the issue level
					nou = units +
						((si.UnitsIssued - units) * (ss.VestAccelerationVaries ? (si.VestAccelerationPercent ?? ss.VestAccelerationPercent) : ss.VestAccelerationPercent));
				/*
				 ISNULL(VU.vestedUnits, SI.unitsIssued ) +
					( ( SI.unitsIssued - ISNULL(VU.vestedUnits, SI.unitsIssued) ) *
					CASE 
						WHEN SS.vestAccelerationVaries = 1 --- Acceleration percentage varies at the issue level
							THEN ISNULL(SI.vestAccelerationPercent, SS.vestAccelerationPercent)
						ELSE SS.vestAccelerationPercent
					END
					)
				*/
				return nou;
			};
			#endregion

			//	Get Total Common, based on vesting acceleration
			var commonTotal = seriesIssueDataPrefiltered
				.LeftJoin(
					vestedUnitsIssueLevel,
					si => si.IssueID,
					vu => vu.IssueID,
					(si, vu) => new { si, vu })
				.Join(
					seriesIssueInclusionDatesDataPrefiltered,
					j => j.si.IssueID,
					siid => siid.IssueID,
					(j, siid) => new { j.si, j.vu, siid })
				.Join(
					ClientData.v_cc_security_series_with_proposedData
						.Where(ss => ((SecurityIssueTypes)ss.SecurityIssueTypeID).In(SecurityIssueTypes.Common, SecurityIssueTypes.CommonUnits)),
					j => j.si.SecuritySeriesID,
					ss => ss.SecuritySeriesID,
					(j, ss) => new { j.si, j.vu, j.siid, ss })
				.Select(j => new
				{
					j.si.IssueID,
					j.si.AffiliateID,
					j.si.SecuritySeriesID,
					NumberOfCommon = getNumberOfUnits(j.vu, j.si, j.ss)
				});
			//	No .ToList(), only used once

			//	Get total restricted
			var restrictedTotal = seriesIssueDataPrefiltered
				.LeftJoin(
					vestedUnitsIssueLevel,
					si => si.IssueID,
					vu => vu.IssueID,
					(si, vu) => new { si, vu })
				.Join(
					seriesIssueInclusionDatesDataPrefiltered,
					j => j.si.IssueID,
					siid => siid.IssueID,
					(j, siid) => new { j.si, j.vu, siid })
				.Join(
					ClientData.v_cc_security_series_with_proposedData.Where(ss => ((SecurityIssueTypes)ss.SecurityIssueTypeID).In(SecurityIssueTypes.RestrictedStock, SecurityIssueTypes.RestrictedUnits)),
					j => j.si.SecuritySeriesID,
					ss => ss.SecuritySeriesID,
					(j, ss) => new { j.si, j.vu, j.siid, ss })
				.Select(j => new
				{
					j.si.IssueID,
					j.si.AffiliateID,
					j.si.SecuritySeriesID,
					NumberOfRestricted = getNumberOfUnits(j.vu, j.si, j.ss)
				});
			//	No .ToList(), only used once

			//	Aggregate
			var data = seriesIssueDataPrefiltered
				.Join(
					seriesIssueInclusionDatesDataPrefiltered,
					si => si.IssueID,
					siid => siid.IssueID,
					(si, siid) => new { si, siid })
				.LeftJoin(
					dividendData,
					j => j.si.IssueID,
					dsd => dsd.IssueID,
					(j, dsd) => new { j.si, j.siid, dsd })
				.LeftJoin(
					preferenceData,
					j => j.si.IssueID,
					pd => pd.IssueID,
					(j, pd) => new { j.si, j.siid, j.dsd, pd })
				.LeftJoin(
					preferredTotal,
					j => j.si.IssueID,
					pt => pt.IssueID,
					(j, pt) => new { j.si, j.siid, j.dsd, j.pd, pt })
				.LeftJoin(
					commonTotal,
					j => j.si.IssueID,
					ct => ct.IssueID,
					(j, ct) => new { j.si, j.siid, j.dsd, j.pd, j.pt, ct })
				.LeftJoin(
					restrictedTotal,
					j => j.si.IssueID,
					rt => rt.IssueID,
					(j, rt) => new { j.si, j.siid, j.dsd, j.pd, j.pt, j.ct, rt })
				.LeftJoin(
					redemptionData,
					j => j.si.IssueID,
					rd => rd.IssueID,
					(j, rd) => new { j.si, j.siid, j.dsd, j.pd, j.pt, j.ct, j.rt, rd })
				.LeftJoin(
					redemptionDividendData,
					j => j.si.IssueID,
					rdd => rdd.IssueID,
					(j, rdd) => new { j.si, j.siid, j.dsd, j.pd, j.pt, j.ct, j.rt, j.rd, rdd })
				.LeftJoin(
					ClientData.v_cc_preferred_with_proposedData,
					j => j.si.SecuritySeriesID,
					p => p.SecuritySeriesID,
					(j, p) => new { j.si, j.siid, j.dsd, j.pd, j.pt, j.ct, j.rt, j.rd, j.rdd, p })
				.LeftJoin(
					ClientData.v_cc_ConvertibleWithProposedData,
					j => j.si.SecuritySeriesID,
					conv => conv.SecuritySeriesID,
					(j, conv) => new { j.si, j.siid, j.dsd, j.pd, j.pt, j.ct, j.rt, j.rd, j.rdd, j.p, conv })
				.Join(
					ClientData.morphCertificateIssueData,
					j => j.si.IssueID,
					ci => ci.IssueID,
					(j, ci) => new { j.si, j.siid, j.dsd, j.pd, j.pt, j.ct, j.rt, j.rd, j.rdd, j.p, j.conv, ci })
				.LeftJoin(
					ClientData.v_cc_RedemptionWithProposedData,
					j => j.si.SecuritySeriesID,
					r => r.SecuritySeriesID,
					(j, r) => new { j.si, j.siid, j.dsd, j.pd, j.pt, j.ct, j.rt, j.rd, j.rdd, j.p, j.conv, j.ci, r })
				.LeftJoin(
					ClientData.v_cc_client_affiliateData,
					j => j.si.AffiliateID,
					ca => ca.AffiliateID,
					(j, ca) => new { j.si, j.siid, j.dsd, j.pd, j.pt, j.ct, j.rt, j.rd, j.rdd, j.p, j.conv, j.ci, j.r, ca })
				.Join(
					ClientData.v_cc_security_series_with_proposedData,
					j => j.si.SecuritySeriesID,
					ss => ss.SecuritySeriesID,
					(j, ss) => new { j.si, j.siid, j.dsd, j.pd, j.pt, j.ct, j.rt, j.rd, j.rdd, j.p, j.conv, j.ci, j.r, j.ca, ss })
				.Join(
					ClientData.ems_cc_security_issue_typeData,
					j => j.ss.SecurityIssueTypeID,
					sit => sit.SecurityIssueTypeID,
					(j, sit) => new { j.si, j.siid, j.dsd, j.pd, j.pt, j.ct, j.rt, j.rd, j.rdd, j.p, j.conv, j.ci, j.r, j.ca, j.ss, sit })
				.LeftJoin(
					ClientData.v_cc_ClientOutcomeScenarioSeniorityWithProposedData.Where(coss => coss.ScenarioID == scenarioID),
					j => j.si.SecuritySeriesID,
					coss => coss.SecuritySeriesID,
					(j, coss) => new { j.si, j.siid, j.dsd, j.pd, j.pt, j.ct, j.rt, j.rd, j.rdd, j.p, j.conv, j.ci, j.r, j.ca, j.ss, j.sit, coss })
				.Select(j =>
				{
					//	Left: ca, conv, coss, ct, dsd, p, pd, pt, r, rd, rdd, rt
					string issueName = null;

					var simt = (SecurityMacTypes)j.sit.SecurityIssueMacroTypeID;
					if (simt == SecurityMacTypes.Equity)
						issueName = j.ci.LegalName;
					else if (simt == SecurityMacTypes.Option && j.si.OriginalIssueDate.HasValue)
						issueName = "Option Grant issued on " + j.si.OriginalIssueDate.Value.ToString(DateFormat101);
					else if (simt == SecurityMacTypes.Warrant && j.si.OriginalIssueDate.HasValue)
						issueName = "Warrant issued on " + j.si.OriginalIssueDate.Value.ToString(DateFormat101);

					// Try to get the scenario-level seniority value for non-override series
					// Fall back to the series-level value if a scenario-level value is not found.
					byte? seniority = null;
					if (j.coss != null)
						seniority = j.coss.Seniority;
					else if (j.p != null)
						seniority = j.p.Seniority;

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

					decimal? seriesCap = null;
					if (j.p != null)
					{
						if (j.p.FixedCap.HasValue)
							seriesCap = (j.pt != null ? j.pt.UnconvertedNumberOfPreferred : 0) * j.p.FixedCap;
						else if (j.p.PercentCap.HasValue)
							seriesCap = (j.pt != null ? j.pt.UnconvertedNumberOfPreferred : 0) * (j.p.PricePerUnit * j.p.PercentCap);
					}

					return new CascadeOutcomeBaseData()
					{
						//	Left: ca, conv, coss, ct, dsd, p, pd, pt, r, rd, rdd, rt
						IssueID = j.si.IssueID,
						IssueName = issueName,
						InvestorID = j.si.AffiliateID,
						InvestorName = fnGetFullName(entityName, firstName, middleName, lastName, suffix),
						SecuritySeriesID = j.si.SecuritySeriesID,
						SecuritySeriesName = j.ss.Name,
						RedemptionDividend = j.rdd != null ? j.rdd.RedemptionDividend : 0,
						LiquidationDividend = j.dsd != null ? j.dsd.LiquidationDividend : 0,
						ConvertedDividend = j.dsd != null ? j.dsd.ConvertedDividend : 0,
						DivCalcTypeID = j.dsd != null ? (byte?)j.dsd.DivCalcTypeID : null,
						CalcFrequency = j.dsd != null ? j.dsd.CalcFrequency : (byte?)null,
						DivPaymentTypeID = j.dsd != null ? j.dsd.DivPaymentTypeID : (byte?)null,
						DivStartDate = j.dsd != null ? j.dsd.DivStartDate : null,
						DaysInYear = j.dsd != null ? j.dsd.DaysInYear : (byte?)null,
						RedemptionDividendPrin = j.rdd != null ? j.rdd.RedemptionDividendPrin ?? 0 : 0,
						LiquidationDividendPrin = j.dsd != null ? j.dsd.LiquidationDividendPrin ?? 0 : 0,
						ConvertedDividendPrin = j.dsd != null ? j.dsd.ConvertedDividendPrin ?? 0 : 0,
						RedemptionLiquidation = j.rd != null ? j.rd.RedemptionLiquidation ?? 0 : 0,
						BaseLiquidation = j.pd != null ? j.pd.BaseLiquidation ?? 0 : 0,
						ConvertedLiquidation = j.pd != null ? j.pd.ConvertedLiquidation ?? 0 : 0,
						NumberOfPreferred = j.pt != null ? j.pt.NumberOfPreferred : 0,
						NumberOfCommon = j.ct != null ? j.ct.NumberOfCommon ?? 0 : 0,
						NumberOfRestricted = j.rt != null ? j.rt.NumberOfRestricted ?? 0 : 0,
						IsPreferred = j.p != null,
						IsRestricted = j.rt != null,
						Seniority = seniority,
						IsParticipating = j.p != null ? j.p.IsParticipating : false,
						PercentCap = j.p != null ? j.p.PercentCap : null,
						FixedCap = j.p != null ? j.p.FixedCap : null,
						SeriesCap = seriesCap,
						IncludeDivCap = j.p != null ? j.p.IncludeDivCap : null,
						PaysInID = j.dsd != null ? j.dsd.PaysInID : (byte?)null,
						StockPaymentType = j.dsd != null ? j.dsd.StockPaymentType : null,
						OriginalIssueDate = j.si.OriginalIssueDate,
						SecurityIssueTypeID = (SecurityIssueTypes)j.sit.SecurityIssueTypeID,
						CostBasis = j.ci.CostBasis,
						ClientProvidedID = j.si.ClientProvidedID,
						PricePerUnit = j.p != null ? j.p.PricePerUnit : null,
						IsRedeemableOnly = j.conv == null && j.r != null,
						ConvFactor = j.conv != null ? j.conv.ConversionFactor : 1,
						RedeemableShares = j.pt != null ? j.pt.RedeemableShares : (decimal?)null
					};
				})
				.OrderBy(j => j.Seniority).ThenBy(j => j.SecuritySeriesID).ThenBy(j => j.InvestorID).ThenBy(j => j.IssueID).ThenBy(j => j.OriginalIssueDate)
				.ToList();

			return data;
		}

		[Transaction]
		public List<CascadeOutcomeConvertDebt> spGetCascadeOutcomeConvertDebt(DateTime? calcDate, int? scenarioID)
		{
			ClientData.PullData(ProcedureNames.spGetCascadeOutcomeConvertDebt);
			DateTime theCalcDate = (calcDate ?? DateTime.Now).Date;

			//	Clear any previously processed scenarios
			ResetToNoScenario();

			spGetSeriesIssueInclusionDatesNew(theCalcDate);
			spSetupIssueTables(scenarioID);

			// Get number of vested debts that convert into preferred
			var NumberConvertedPreferredWarrants =
					ClientData.morphSeriesIssueData
					.LeftJoin(
						ClientData.morphSeriesIssueInclusionDatesData,
						si => si.IssueID,
						siid => siid.IssueID,
						(si, siid) => new { si, siid })
					.Join(
						ClientData.v_cc_security_series_with_proposedData,
						j1 => j1.si.SecuritySeriesID,
						ss => ss.SecuritySeriesID,
						(j1, ss) => new { j1.si, j1.siid, ss })
					.Join(
						ClientData.morphDebtData,
						j2 => j2.si.SecuritySeriesID,
						d => d.SecuritySeriesID,
						(j2, d) => new { j2.si, j2.siid, j2.ss, d })
					.Where(
						w1 => w1.siid.StartDate <= theCalcDate &&
							ClientData.v_cc_security_series_with_proposedData
								.Where(w2 => ((SecurityIssueTypes)w2.SecurityIssueTypeID).In(SecurityIssueTypes.PreferredStock, SecurityIssueTypes.PreferredUnits) &&
										w2.SecuritySeriesID == w1.d.ConvertSeriesID).Any())
					.Select(
						s =>
						new {
							IssueID = s.si.IssueID,
							SecuritySeriesID = s.si.SecuritySeriesID,
							affiliateID = s.si.AffiliateID,
							NumberOfConvertDebt = 1.0m,
							SeriesIssuestatusID = s.siid.SeriesIssueStatusID,
							OriginalIssueDate = s.si.OriginalIssueDate,
							ConvertsIntoSeriesID = s.d.ConvertSeriesID,
							exercisePrice = s.d.ConvertPPS
						}
					).ToList();

			// Get liquidation preference and "if converted" preference for debts that convert into preferred
			var SDLiqDates = NumberConvertedPreferredWarrants
					.Join(
						ClientData.v_cc_security_series_with_proposedData,
						si => si.SecuritySeriesID,
						ss => ss.SecuritySeriesID,
						(si, ss) => new { si, ss })
					.Join(
						ClientData.morphDebtData,
						j1 => j1.ss.SecuritySeriesID,
						d => d.SecuritySeriesID,
						(j1, d) => new { j1.si, j1.ss, d })
					.Join(
						ClientData.v_cc_SecuritySeriesScheduleWithProposedData,
						j2 => j2.d.ConvertSeriesID,
						sss => sss.SecuritySeriesID,
						(j2, sss) => new { j2.si, j2.ss, j2.d, sss })
					.Join(
						ClientData.v_cc_ScheduleDefinitionData,
						j3 => j3.sss.ScheduleID,
						sd => sd.ScheduleID,
						(j3, sd) => new { j3.si, j3.ss, j3.d, j3.sss, sd })
					.Join(
						ClientData.v_cc_ScheduleData,
						j4 => j4.sd.ScheduleID,
						s => s.ScheduleID,
						(j4, s) => new { j4.si, j4.ss, j4.d, j4.sss, j4.sd, s })
					.Where(
							w => (ScheduleTypes)w.s.ScheduleTypeID == ScheduleTypes.Preference)
					.Select(
						s => new
						{
							IssueID = s.si.IssueID,
							StartDate = fnGetScheduleStartDate(s.sd.StartDate, s.sd.StartMonth, s.si.OriginalIssueDate),
							EndDate = fnGetScheduleEndDate(s.sd.StartDate, s.sd.EndDate, s.sd.EndMonth, s.sd.IsExpiring, s.sd.IsOngoing, s.si.OriginalIssueDate),
							InputVariable = s.sd.InputVariable,
							Ordinal = s.sd.Ordinal,
							ScheduleID = s.s.ScheduleID
						}).ToList();

			// Get redemption and "if converted" preference for debts that convert into preferred
			var SDRedDates = NumberConvertedPreferredWarrants
					.Join(
						ClientData.v_cc_security_series_with_proposedData,
						si => si.SecuritySeriesID,
						ss => ss.SecuritySeriesID,
						(si, ss) => new { si, ss })
					.Join(
						ClientData.morphDebtData,
						j1 => j1.ss.SecuritySeriesID,
						d => d.SecuritySeriesID,
						(j1, d) => new { j1.si, j1.ss, d })
					.Join(
						ClientData.v_cc_SecuritySeriesScheduleWithProposedData,
						j2 => j2.d.ConvertSeriesID,
						sss => sss.SecuritySeriesID,
						(j2, sss) => new { j2.si, j2.ss, j2.d, sss })
					.Join(
						ClientData.v_cc_ScheduleDefinitionData,
						j3 => j3.sss.ScheduleID,
						sd => sd.ScheduleID,
						(j3, sd) => new { j3.si, j3.ss, j3.d, j3.sss, sd })
					.Join(
						ClientData.v_cc_ScheduleData,
						j4 => j4.sd.ScheduleID,
						s => s.ScheduleID,
						(j4, s) => new { j4.si, j4.ss, j4.d, j4.sss, j4.sd, s })
					.Where(
							w => (ScheduleTypes)w.s.ScheduleTypeID == ScheduleTypes.Redemption)
					.Select(s =>
					{

						//	Non-function version
						/*	
						DateTime? endDate = null;
						if ((s.sd.EndDate.HasValue && s.sd.IsExpiring.IsTrue()) || (s.sd.EndDate.HasValue && s.sd.IsExpiring.IsFalse() && s.sd.IsOngoing.IsFalse()))
							endDate = s.sd.EndDate;
						else if (s.sd.StartDate.HasValue && s.sd.IsOngoing.IsTrue())
							endDate = MaxDate;
						else if ((s.sd.EndMonth != 0 && s.sd.IsExpiring.IsFalse() && s.sd.IsOngoing.IsFalse()) || (s.sd.EndMonth != 0 && s.sd.IsExpiring.IsTrue() && s.sd.IsOngoing.IsFalse()) || s.sd.DayOfMonth.HasValue)
							endDate = s.si.OriginalIssueDate.AddMonths(s.sd.EndMonth).AddDays(s.sd.DayOfMonth ?? 0);
						else if (s.sd.EndMonth == 0 && s.sd.IsExpiring.IsFalse() && s.sd.IsOngoing.IsTrue())
							endDate = MaxDate;
						*/

						return new
						{
							IssueID = s.si.IssueID,
							StartDate = fnGetScheduleStartDate(s.sd.StartDate, s.sd.StartMonth, s.si.OriginalIssueDate),
							EndDate = fnGetScheduleEndDate(s.sd.StartDate, s.sd.EndDate, s.sd.EndMonth, s.sd.IsExpiring, s.sd.IsOngoing, s.si.OriginalIssueDate),
							InputVariable = s.sd.InputVariable,
							Ordinal = s.sd.Ordinal,
							ScheduleID = s.s.ScheduleID
						};
					}).ToList();

			// Get convertible debt preferences
			var ConvertblePreferredWarrantPreference = NumberConvertedPreferredWarrants
				.Join(
					ClientData.v_cc_security_series_with_proposedData,
					si => si.SecuritySeriesID,
					ss => ss.SecuritySeriesID,
					(si, ss) => new { si, ss })
				.Join(
					ClientData.morphDebtData,
					j1 => j1.ss.SecuritySeriesID,
					d => d.SecuritySeriesID,
					(j1, d) => new { j1.si, j1.ss, d })
				.Join(
					ClientData.v_cc_preferred_with_proposedData,
					j2 => j2.d.ConvertSeriesID,
					p => p.SecuritySeriesID,
					(j2, p) => new { j2.si, j2.ss, j2.d, p })
				.Join(
					ClientData.v_cc_PreferenceWithProposedData,
					j3 => j3.p.SecuritySeriesID,
					pre => pre.SecuritySeriesID,
					(j3, pre) => new { j3.si, j3.ss, j3.d, j3.p, pre })
				.Join(
					ClientData.v_cc_SecuritySeriesScheduleWithProposedData,
					j4 => j4.p.SecuritySeriesID,
					sss => sss.SecuritySeriesID,
					(j4, sss) => new { j4.si, j4.ss, j4.d, j4.p, j4.pre, sss })
				.Join(
					ClientData.v_cc_ScheduleData,
					j5 => j5.sss.ScheduleID,
					s => s.ScheduleID,
					(j5, s) => new { j5.si, j5.ss, j5.d, j5.p, j5.pre, j5.sss, s })
				.Join(
					SDLiqDates,
					j6 => j6.si.IssueID,
					sdates => sdates.IssueID,
					(j6, sdates) => new { j6.si, j6.ss, j6.d, j6.p, j6.pre, j6.sss, j6.s, sdates })
				.Where(
					w => (ScheduleTypes)w.s.ScheduleTypeID == ScheduleTypes.Preference && theCalcDate >= w.sdates.StartDate && theCalcDate <= w.sdates.EndDate)
				.Select(
					s => {
						var bl = (s.pre.PreferencePrice == null ? s.p.PricePerUnit * s.si.NumberOfConvertDebt * s.sdates.InputVariable : s.pre.PreferencePrice * s.si.NumberOfConvertDebt);
						var bp = (s.pre.PreferencePrice == null ? s.p.PricePerUnit * s.sdates.InputVariable : s.pre.PreferencePrice);
						var cl = 0m;
						if (s.pre.PreferencePrice != null && s.p.IsParticipating)
							cl = (decimal)s.pre.PreferencePrice * s.si.NumberOfConvertDebt;
						else if (s.pre.PreferencePrice == null && s.p.IsParticipating)
							cl = (decimal)s.p.PricePerUnit * s.si.NumberOfConvertDebt * s.sdates.InputVariable;

						return new
						{
							Ordinal = s.sdates.Ordinal,
							IssueID = s.si.IssueID,
							AffiliateID = s.si.affiliateID,
							SecuritySeriesID = s.si.SecuritySeriesID,
							BaseLiquidation = bl,
							BasePrefprice = bp,
							ConvertedLiquidation = cl,
							StartDate = s.sdates.StartDate,
							EndDate = s.sdates.EndDate,
							CalcDate = theCalcDate
						};
					}
				).ToList();

			// Get redemption value for debts that convert into preferred
			var ConvertblePreferredWarrantRedemption = NumberConvertedPreferredWarrants
				.Join(
					ClientData.v_cc_security_series_with_proposedData,
					si => si.SecuritySeriesID,
					ss => ss.SecuritySeriesID,
					(si, ss) => new { si, ss })
				.Join(
					ClientData.morphDebtData,
					j1 => j1.ss.SecuritySeriesID,
					d => d.SecuritySeriesID,
					(j1, d) => new { j1.si, j1.ss, d })
				.Join(
					ClientData.v_cc_preferred_with_proposedData,
					j2 => j2.d.ConvertSeriesID,
					p => p.SecuritySeriesID,
					(j2, p) => new { j2.si, j2.ss, j2.d, p })
				.Join(
					ClientData.v_cc_RedemptionWithProposedData,
					j3 => j3.p.SecuritySeriesID,
					r => r.SecuritySeriesID,
					(j3, r) => new { j3.si, j3.ss, j3.d, j3.p, r })
				.Join(
					ClientData.v_cc_SecuritySeriesScheduleWithProposedData,
					j4 => j4.p.SecuritySeriesID,
					sss => sss.SecuritySeriesID,
					(j4, sss) => new { j4.si, j4.ss, j4.d, j4.p, j4.r, sss })
				.Join(
					ClientData.v_cc_ScheduleData,
					j5 => j5.sss.ScheduleID,
					s => s.ScheduleID,
					(j5, s) => new { j5.si, j5.ss, j5.d, j5.p, j5.r, j5.sss, s })
				.Join(
					SDRedDates,
					j6 => j6.si.IssueID,
					sdates => sdates.IssueID,
					(j6, sdates) => new { j6.si, j6.ss, j6.d, j6.p, j6.r, j6.sss, j6.s, sdates })
				.Where(
					w => (ScheduleTypes)w.s.ScheduleTypeID == ScheduleTypes.Redemption && theCalcDate >= w.sdates.StartDate && theCalcDate <= w.sdates.EndDate)
				.Select(
					s =>
					{
						var rl = 0m;
						if (s.r.RedemptionPercentage <= s.sdates.InputVariable)
							rl = (decimal)s.r.RedemptionPercentage * (decimal)s.p.PricePerUnit * s.si.NumberOfConvertDebt * s.sdates.InputVariable;
						else if (s.r.RedemptionPercentage > s.sdates.InputVariable)
							rl = ((decimal)s.r.RedemptionPercentage * (decimal)s.p.PricePerUnit * s.si.NumberOfConvertDebt * s.sdates.InputVariable) + ((s.sdates.InputVariable == 0 ? 0 : 1 - s.sdates.InputVariable) * (decimal)s.si.NumberOfConvertDebt * (decimal)s.p.PricePerUnit);

						return new
						{
							Ordinal = s.sdates.Ordinal,
							IssueID = s.si.IssueID,
							AffiliateID = s.si.affiliateID,
							SecuritySeriesID = s.si.SecuritySeriesID,
							RedemptionLiquidation = rl,
							BasePrefprice = s.p.PricePerUnit * s.sdates.InputVariable
						};
					}
				).ToList();

			// Aggregate results
			var t = NumberConvertedPreferredWarrants
				.LeftJoin(
					ConvertblePreferredWarrantPreference,
					ncpw => ncpw.IssueID,
					pd => pd.IssueID,
					(ncpw, pd) => new { ncpw, pd })
				.LeftJoin(
					ConvertblePreferredWarrantRedemption,
					j1 => j1.ncpw.IssueID,
					rd => rd.IssueID,
					(j1, rd) => new { j1.ncpw, j1.pd, rd })
				.LeftJoin(
					ClientData.v_cc_preferred_with_proposedData,
					j2 => j2.ncpw.ConvertsIntoSeriesID,
					p => p.SecuritySeriesID,
					(j2, p) => new { j2.ncpw, j2.pd, j2.rd, p })
				.LeftJoin(
					ClientData.v_cc_ConvertibleWithProposedData,
					j3 => j3.p.SecuritySeriesID,
					conv => conv.SecuritySeriesID,
					(j3, conv) => new { j3.ncpw, j3.pd, j3.rd, j3.p, conv })
				.Join(
					ClientData.morphDebtData,
					j4 => j4.ncpw.SecuritySeriesID,
					dt => dt.SecuritySeriesID,
					(j4, dt) => new { j4.ncpw, j4.pd, j4.rd, j4.p, j4.conv, dt })
				.LeftJoin(
					ClientData.v_cc_client_affiliateData,
					j5 => j5.ncpw.affiliateID,
					ca => ca.AffiliateID,
					(j5, ca) => new { j5.ncpw, j5.pd, j5.rd, j5.p, j5.conv, j5.dt, ca })
				.Join(
					ClientData.v_cc_security_series_with_proposedData,
					j6 => j6.ncpw.SecuritySeriesID,
					ss => ss.SecuritySeriesID,
					(j6, ss) => new { j6.ncpw, j6.pd, j6.rd, j6.p, j6.conv, j6.dt, j6.ca, ss })
				.Join(
					ClientData.ems_cc_security_issue_typeData,
					j7 => j7.ss.SecurityIssueTypeID,
					sit => sit.SecurityIssueTypeID,
					(j7, sit) => new { j7.ncpw, j7.pd, j7.rd, j7.p, j7.conv, j7.dt, j7.ca, j7.ss, sit })
				.LeftJoin(
					ClientData.v_cc_RedemptionWithProposedData,
					j8 => j8.ncpw.ConvertsIntoSeriesID,
					r => r.SecuritySeriesID,
					(j8, r) => new { j8.ncpw, j8.pd, j8.rd, j8.p, j8.conv, j8.dt, j8.ca, j8.ss, j8.sit, r })
				.LeftJoin(
					ClientData.v_cc_DividendWithProposedData,
					j9 => j9.ncpw.ConvertsIntoSeriesID,
					d => d.SecuritySeriesID,
					(j9, d) => new { j9.ncpw, j9.pd, j9.rd, j9.p, j9.conv, j9.dt, j9.ca, j9.ss, j9.sit, j9.r, d })
				.LeftJoin(
					ClientData.v_cc_ClientOutcomeScenarioSeniorityWithProposedData.Where(coss => coss.ScenarioID == scenarioID),
					j10 => j10.ncpw.ConvertsIntoSeriesID,
					coss => coss.SecuritySeriesID,
					(j10, coss) => new { j10.ncpw, j10.pd, j10.rd, j10.p, j10.conv, j10.dt, j10.ca, j10.ss, j10.sit, j10.r, j10.d, coss })
				.Where(
					w => w.ncpw.SeriesIssuestatusID == SeriesIssueStatus.Active
					)
				.OrderBy(w => w.p.Seniority).ThenBy(w => w.ncpw.SecuritySeriesID).ThenBy(w => w.ncpw.affiliateID).ThenBy(w => w.ncpw.IssueID)
				.Select(
					s =>
					{
						decimal? scap = null;
						if (s.p.FixedCap != null)
							scap = s.ncpw.NumberOfConvertDebt * s.p.FixedCap;
						else if (s.p.PercentCap != null)
							scap = s.ncpw.NumberOfConvertDebt * (s.p.PricePerUnit * s.p.PercentCap);

						var cd = ((decimal)s.ncpw.exercisePrice - ((decimal)s.ncpw.exercisePrice * (decimal)s.dt.ConvertDiscount));
						if (s.pd != null)
						{
							if (s.pd.BasePrefprice != null)
								cd -= (decimal)s.pd.BasePrefprice;
						}
						else
						{
							if (s.rd != null)
								if (s.rd.BasePrefprice != null)
									cd -= (decimal)s.rd.BasePrefprice;
						}

						decimal? spay = null;
						if (s.d != null)
						{
							if (s.d.StockPaymentTypeID == 0)
								spay = -1m;
							else if (s.d.StockPaymentTypeID == 1)
								spay = (decimal?)s.d.FixedValuePaymentPrice;
							else if (s.d.StockPaymentTypeID == 2)
								spay = (decimal)s.p.PricePerUnit;
						}

						decimal bp = 0m;

						if (s.pd != null)
						{
							if (s.pd.BasePrefprice != null)
								bp = (decimal)s.pd.BasePrefprice;
						}
						else if (s.rd != null)
						{
							if (s.rd.BasePrefprice != null)
								bp = (decimal)s.rd.BasePrefprice;
						}
						string eName = null;
						string fName = null;
						string mName = null;
						string lName = null;
						string suf = null;

						if (s.ca != null)
						{
							eName = s.ca.EntityName;
							fName = s.ca.FirstName;
							mName = s.ca.MiddleName;
							lName = s.ca.LastName;
							suf = s.ca.Suffix;
						}

						var sit = SecurityIssueTypes.PreferredStock;
						var ltid = ClientData.v_cc_clientData.First().LegalTypeID;
						if (ltid != null && ((LegalTypes)ltid).In(LegalTypes.LLC, LegalTypes.GP, LegalTypes.LP, LegalTypes.LLP))
							sit = SecurityIssueTypes.PreferredUnits;

						return new CascadeOutcomeConvertDebt
						{
							IssueID = s.ncpw.IssueID,
							InvestorID = s.ncpw.affiliateID,
							InvestorName = fnGetFullName(eName, fName, mName, lName, suf),
							PreferredSeriesID = (int)s.ncpw.ConvertsIntoSeriesID,
							DebtSeriesID = s.ncpw.SecuritySeriesID,
							SecuritySeriesName = s.ss.Name,
							RedemptionDividend = 0.0m,
							LiquidationDividend = 0.0m,
							ConvertedDividend = 0.0m,
							RedemptionLiquidation = s.rd != null ? s.rd.RedemptionLiquidation : 0.0m,
							BaseLiquidation = s.pd != null ? s.pd.BaseLiquidation ?? 0.0m : 0.0m,
							ConvertedLiquidation = s.pd != null ? s.pd.ConvertedLiquidation : 0.0m,
							NumberOfPreferred = s.conv == null ? 0.0m : s.ncpw.NumberOfConvertDebt * s.conv.ConversionFactor,
							NumberOfCommon = 0.0m,
							NumberOfRestricted = 0.0m,
							IsPreferred = true,
							IsRestricted = false,
							Seniority = s.coss != null ? s.coss.Seniority : (s.p != null ? s.p.Seniority : (byte)0),
							IsParticipating = s.p.IsParticipating,
							PercentCap = s.p.PercentCap,
							FixedCap = s.p.FixedCap,
							SeriesCap = scap,
							IncludeDivCap = s.p.IncludeDivCap,
							ExercisePrice = (decimal)s.ncpw.exercisePrice,
							BasePrefPrice = (decimal)bp,
							ConDelta = cd,
							PaysInID = s.d != null ? s.d.PaysInID : (byte?)null,
							StockPaymentType = spay,
							OriginalIssueDate = (DateTime)s.ncpw.OriginalIssueDate,
							IsRedeemableOnly = s.conv == null && s.r != null ? true : false,
							SeriesIssueType = sit,
							ConvFactor = s.conv != null ? s.conv.ConversionFactor : 1m,
							PricePerUnit = s.p.PricePerUnit ?? 0.0m
						};
					}
				).ToList();

			return t;

		}

		[Transaction]
		public List<CascadeOutcomeConvertWarrant> spGetCascadeOutcomeConvertWarrant(DateTime? calcDate, int? scenarioID)
		{
			ClientData.PullData(ProcedureNames.spGetCascadeOutcomeConvertWarrant);
			DateTime theCalcDate = (calcDate ?? DateTime.Now).Date;

			//	Clear any previously processed scenarios
			ResetToNoScenario();

			spGetSeriesIssueInclusionDatesNew(theCalcDate);
			spSetupIssueTables(scenarioID);
			var VestedUnitsIssueLevel = spGetVestedUnitsIssue(null, null, theCalcDate, scenarioID, null);

			var etlSub =
				ClientData.v_cc_grant_issueData
				.Join(
					ClientData.v_cc_series_issueData,
					gi => gi.IssueID,
					si => si.IssueID,
					(gi, si) => new { gi, si })
				.Join(
					ClientData.v_cc_WarrantData,
					j1 => j1.si.SecuritySeriesID,
					w => w.SecuritySeriesID,
					(j1, w) => new { j1.gi, j1.si, w }).ToList();

			// Get number of exercised warrants
			var exercisedIssueLevel =
				ClientData.v_cc_ExerciseTransferLedgerData
				.Join(
					ClientData.v_cc_SeriesIssueTransactionData,
					etl => etl.TransactionID,
					sit => sit.TransactionID,
					(etl, sit) => new { etl, sit })
				.Where(w => ((TransactionTypes)w.sit.TransactionTypeID).In(TransactionTypes.ExerciseOption, TransactionTypes.ExerciseWarrant) &&
					   etlSub.Where(w2 => w2.gi.IssueID == w.etl.OldIssueID).Any())
				.GroupBy(d => d.etl.OldIssueID)
				.Select(
					s =>
					new
					{
						issueID = s.Key,
						unitsExercised = s.Sum(a => a.etl.UnitsExercised)
					}
				).ToList();

			// Get number of vested debts that convert into preferred
			var NumberConvertedPreferredWarrants =
					ClientData.morphSeriesIssueData
					.LeftJoin(
						ClientData.morphSeriesIssueInclusionDatesData,
						si => si.IssueID,
						siid => siid.IssueID,
						(si, siid) => new { si, siid })
					.Join(
						ClientData.v_cc_security_series_with_proposedData,
						j1 => j1.si.SecuritySeriesID,
						ss => ss.SecuritySeriesID,
						(j1, ss) => new { j1.si, j1.siid, ss })
					.Join(
						ClientData.morphWarrantData,
						j2 => j2.si.SecuritySeriesID,
						w => w.SecuritySeriesID,
						(j2, w) => new { j2.si, j2.siid, j2.ss, w })
					.LeftJoin(
						VestedUnitsIssueLevel,
						j3 => j3.si.IssueID,
						vu => vu.IssueID,
						(j3, vu) => new { j3.si, j3.siid, j3.ss, j3.w, vu })
					.LeftJoin(
						exercisedIssueLevel,
						j4 => j4.si.IssueID,
						etl => etl.issueID,
						(j4, etl) => new { j4.si, j4.siid, j4.ss, j4.w, j4.vu, etl })
					.Where(
						w1 => w1.siid.StartDate <= theCalcDate && 
							ClientData.v_cc_security_series_with_proposedData
								.Where(w2 => ((SecurityIssueTypes)w2.SecurityIssueTypeID).In(SecurityIssueTypes.PreferredStock, SecurityIssueTypes.PreferredUnits) &&
										w2.SecuritySeriesID == w1.w.ConvertsIntoSeriesID).Any())
					.Select(
						s =>
						{
							decimal? numW = 0;
							if (!s.ss.VestsUponControlChange)
								numW = fnConvertNegativeToZero((s.vu != null ? s.vu.VestedUnits : s.si.UnitsIssued) - (s.etl != null ? s.etl.unitsExercised : 0m));
							else
							{
								numW = (decimal?)(s.vu != null ? s.vu.VestedUnits : s.si.UnitsIssued) +
										(fnConvertNegativeToZero(s.si.UnitsIssued - (s.vu != null ? s.vu.VestedUnits : s.si.UnitsIssued) - (s.etl != null ? s.etl.unitsExercised : 0m)) *
										(s.ss.VestAccelerationVaries ? (s.si.VestAccelerationPercent ?? s.ss.VestAccelerationPercent) : s.ss.VestAccelerationPercent)
										);
							}
							return new
							{
                                s.si.IssueID,
								s.si.SecuritySeriesID,
								affiliateID = s.si.AffiliateID,
								NumberOfConvertWarrants = numW,
								SeriesIssuestatusID = s.siid.SeriesIssueStatusID, 
								s.si.OriginalIssueDate,
								s.w.ConvertsIntoSeriesID,
								exercisePrice = s.w.ExercisePrice
							};
						}
					).ToList();

			// Get liquidation preference and "if converted" preference for warrants that convert into preferred
			var SDLiqDates = NumberConvertedPreferredWarrants
					.Join(
						ClientData.morphWarrantData,
						si => si.SecuritySeriesID,
						w => w.SecuritySeriesID,
						(si, w) => new { si, w })
					.Join(
						ClientData.v_cc_SecuritySeriesScheduleWithProposedData,
						j1 => j1.w.ConvertsIntoSeriesID,
						sss => sss.SecuritySeriesID,
						(j1, sss) => new { j1.si, j1.w, sss })
					.Join(
						ClientData.v_cc_ScheduleDefinitionData,
						j2 => j2.sss.ScheduleID,
						sd => sd.ScheduleID,
						(j2, sd) => new { j2.si, j2.w, j2.sss, sd })
					.Join(
						ClientData.v_cc_ScheduleData,
						j3 => j3.sd.ScheduleID,
						s => s.ScheduleID,
						(j3, s) => new { j3.si, j3.w, j3.sss, j3.sd, s })
					.Where(
							w => (ScheduleTypes)w.s.ScheduleTypeID == ScheduleTypes.Preference)
					.Select(
						s => new
						{
							IssueID = s.si.IssueID,
							StartDate = fnGetScheduleStartDate(s.sd.StartDate, s.sd.StartMonth, s.si.OriginalIssueDate),
							EndDate = fnGetScheduleEndDate(s.sd.StartDate, s.sd.EndDate, s.sd.EndMonth, s.sd.IsExpiring, s.sd.IsOngoing, s.si.OriginalIssueDate),
							InputVariable = s.sd.InputVariable,
							Ordinal = s.sd.Ordinal,
							ScheduleID = s.s.ScheduleID,
							ScheduleTypeID = s.s.ScheduleTypeID
						}).ToList();

			// Get redemption and "if converted" preference for debts that convert into preferred
			var SDRedDates = NumberConvertedPreferredWarrants
					.Join(
						ClientData.morphWarrantData,
						si => si.SecuritySeriesID,
						w => w.SecuritySeriesID,
						(si, w) => new { si, w })
					.Join(
						ClientData.v_cc_SecuritySeriesScheduleWithProposedData,
						j1 => j1.w.ConvertsIntoSeriesID,
						sss => sss.SecuritySeriesID,
						(j1, sss) => new { j1.si, j1.w, sss })
					.Join(
						ClientData.v_cc_ScheduleDefinitionData,
						j2 => j2.sss.ScheduleID,
						sd => sd.ScheduleID,
						(j2, sd) => new { j2.si, j2.w, j2.sss, sd })
					.Join(
						ClientData.v_cc_ScheduleData,
						j3 => j3.sd.ScheduleID,
						s => s.ScheduleID,
						(j3, s) => new { j3.si, j3.w, j3.sss, j3.sd, s })
					.Where(
							w => (ScheduleTypes)w.s.ScheduleTypeID == ScheduleTypes.Redemption)
					.Select(
						s => new
						{
							IssueID = s.si.IssueID,
							StartDate = fnGetScheduleStartDate(s.sd.StartDate, s.sd.StartMonth, s.si.OriginalIssueDate),
							EndDate = fnGetScheduleEndDate(s.sd.StartDate, s.sd.EndDate, s.sd.EndMonth, s.sd.IsExpiring, s.sd.IsOngoing, s.si.OriginalIssueDate),
							InputVariable = s.sd.InputVariable,
							Ordinal = s.sd.Ordinal,
							ScheduleID = s.s.ScheduleID,
							ScheduleTypeID = s.s.ScheduleTypeID
						}).ToList();

			// Get convertible warrant preferences
			var ConvertblePreferredWarrantPreference = NumberConvertedPreferredWarrants
				.Join(
					ClientData.v_cc_security_series_with_proposedData,
					si => si.SecuritySeriesID,
					ss => ss.SecuritySeriesID,
					(si, ss) => new { si, ss })
				.Join(
					ClientData.morphWarrantData,
					j1 => j1.ss.SecuritySeriesID,
					w => w.SecuritySeriesID,
					(j1, w) => new { j1.si, j1.ss, w })
				.Join(
					ClientData.v_cc_preferred_with_proposedData,
					j2 => j2.w.ConvertsIntoSeriesID,
					p => p.SecuritySeriesID,
					(j2, p) => new { j2.si, j2.ss, j2.w, p })
				.Join(
					ClientData.v_cc_PreferenceWithProposedData,
					j3 => j3.p.SecuritySeriesID,
					pre => pre.SecuritySeriesID,
					(j3, pre) => new { j3.si, j3.ss, j3.w, j3.p, pre })
				.Join(
					ClientData.v_cc_SecuritySeriesScheduleWithProposedData,
					j4 => j4.p.SecuritySeriesID,
					sss => sss.SecuritySeriesID,
					(j4, sss) => new { j4.si, j4.ss, j4.w, j4.p, j4.pre, sss })
				.Join(
					ClientData.v_cc_ScheduleData,
					j5 => j5.sss.ScheduleID,
					s => s.ScheduleID,
					(j5, s) => new { j5.si, j5.ss, j5.w, j5.p, j5.pre, j5.sss, s })
				.Join(
					SDLiqDates,
					j6 => j6.si.IssueID,
					sdates => sdates.IssueID,
					(j6, sdates) => new { j6.si, j6.ss, j6.w, j6.p, j6.pre, j6.sss, j6.s, sdates })
				.Where(
					w => (ScheduleTypes)w.s.ScheduleTypeID == ScheduleTypes.Preference && theCalcDate >= w.sdates.StartDate && theCalcDate <= w.sdates.EndDate)
				.Select(
					s =>
					{
						var bl = (s.pre.PreferencePrice == null ? s.p.PricePerUnit * s.si.NumberOfConvertWarrants * s.sdates.InputVariable : s.pre.PreferencePrice * s.si.NumberOfConvertWarrants);
						var bp = (s.pre.PreferencePrice == null ? s.p.PricePerUnit * s.sdates.InputVariable : s.pre.PreferencePrice);
						var cl = 0m;
						if (s.pre.PreferencePrice != null && s.p.IsParticipating)
							cl = (decimal)s.pre.PreferencePrice * (decimal)s.si.NumberOfConvertWarrants;
						else if (s.pre.PreferencePrice == null && s.p.IsParticipating)
							cl = (decimal)s.p.PricePerUnit * (decimal)s.si.NumberOfConvertWarrants * s.sdates.InputVariable;

						return new
						{
							Ordinal = s.sdates.Ordinal,
							IssueID = s.si.IssueID,
							AffiliateID = s.si.affiliateID,
							SecuritySeriesID = s.si.SecuritySeriesID,
							BaseLiquidation = bl,
							BasePrefprice = bp,
							ConvertedLiquidation = cl,
							StartDate = s.sdates.StartDate,
							EndDate = s.sdates.EndDate,
							CalcDate = theCalcDate
						};
					}
				).ToList();

			// Get redemption value for warrants that convert into preferred
			var ConvertblePreferredWarrantRedemption = NumberConvertedPreferredWarrants
				.Join(
					ClientData.v_cc_security_series_with_proposedData,
					si => si.SecuritySeriesID,
					ss => ss.SecuritySeriesID,
					(si, ss) => new { si, ss })
				.Join(
					ClientData.morphWarrantData,
					j1 => j1.ss.SecuritySeriesID,
					w => w.SecuritySeriesID,
					(j1, w) => new { j1.si, j1.ss, w })
				.Join(
					ClientData.v_cc_preferred_with_proposedData,
					j2 => j2.w.ConvertsIntoSeriesID,
					p => p.SecuritySeriesID,
					(j2, p) => new { j2.si, j2.ss, j2.w, p })
				.Join(
					ClientData.v_cc_RedemptionWithProposedData,
					j3 => j3.p.SecuritySeriesID,
					r => r.SecuritySeriesID,
					(j3, r) => new { j3.si, j3.ss, j3.w, j3.p, r })
				.Join(
					ClientData.v_cc_SecuritySeriesScheduleWithProposedData,
					j4 => j4.p.SecuritySeriesID,
					sss => sss.SecuritySeriesID,
					(j4, sss) => new { j4.si, j4.ss, j4.w, j4.p, j4.r, sss })
				.Join(
					ClientData.v_cc_ScheduleData,
					j5 => j5.sss.ScheduleID,
					s => s.ScheduleID,
					(j5, s) => new { j5.si, j5.ss, j5.w, j5.p, j5.r, j5.sss, s })
				.Join(
					SDRedDates,
					j6 => j6.si.IssueID,
					sdates => sdates.IssueID,
					(j6, sdates) => new { j6.si, j6.ss, j6.w, j6.p, j6.r, j6.sss, j6.s, sdates })
				.Where(
					w => (ScheduleTypes)w.s.ScheduleTypeID == ScheduleTypes.Redemption && theCalcDate >= w.sdates.StartDate && theCalcDate <= w.sdates.EndDate)
				.Select(
					s =>
					{
						var rl = 0m;
						if (s.r.RedemptionPercentage <= s.sdates.InputVariable)
							rl = (decimal)s.r.RedemptionPercentage * (decimal)s.p.PricePerUnit * (decimal)s.si.NumberOfConvertWarrants * s.sdates.InputVariable;
						else if (s.r.RedemptionPercentage > s.sdates.InputVariable)
							rl = ((decimal)s.r.RedemptionPercentage * (decimal)s.p.PricePerUnit * (decimal)s.si.NumberOfConvertWarrants * s.sdates.InputVariable) + ((s.sdates.InputVariable == 0 ? 0 : 1 - s.sdates.InputVariable) * (decimal)s.si.NumberOfConvertWarrants * (decimal)s.p.PricePerUnit);

						return new
						{
							Ordinal = s.sdates.Ordinal,
							IssueID = s.si.IssueID,
							AffiliateID = s.si.affiliateID,
							SecuritySeriesID = s.si.SecuritySeriesID,
							RedemptionLiquidation = rl,
							BasePrefprice = s.p.PricePerUnit * s.sdates.InputVariable
						};
					}
				).ToList();

			// Aggregate results
			var t = NumberConvertedPreferredWarrants
				.LeftJoin(
					ConvertblePreferredWarrantPreference,
					ncpw => ncpw.IssueID,
					pd => pd.IssueID,
					(ncpw, pd) => new { ncpw, pd })
				.LeftJoin(
					ConvertblePreferredWarrantRedemption,
					j1 => j1.ncpw.IssueID,
					rd => rd.IssueID,
					(j1, rd) => new { j1.ncpw, j1.pd, rd })
				.LeftJoin(
					ClientData.v_cc_preferred_with_proposedData,
					j2 => j2.ncpw.ConvertsIntoSeriesID,
					p => p.SecuritySeriesID,
					(j2, p) => new { j2.ncpw, j2.pd, j2.rd, p })
				.LeftJoin(
					ClientData.v_cc_ConvertibleWithProposedData,
					j3 => j3.p.SecuritySeriesID,
					conv => conv.SecuritySeriesID,
					(j3, conv) => new { j3.ncpw, j3.pd, j3.rd, j3.p, conv })
				.Join(
					ClientData.morphWarrantData,
					j4 => j4.ncpw.SecuritySeriesID,
					wd => wd.SecuritySeriesID,
					(j4, wd) => new { j4.ncpw, j4.pd, j4.rd, j4.p, j4.conv, wd })
				.LeftJoin(
					ClientData.v_cc_client_affiliateData,
					j5 => j5.ncpw.affiliateID,
					ca => ca.AffiliateID,
					(j5, ca) => new { j5.ncpw, j5.pd, j5.rd, j5.p, j5.conv, j5.wd, ca })
				.Join(
					ClientData.v_cc_security_series_with_proposedData,
					j6 => j6.ncpw.ConvertsIntoSeriesID,
					ss => ss.SecuritySeriesID,
					(j6, ss) => new { j6.ncpw, j6.pd, j6.rd, j6.p, j6.conv, j6.wd, j6.ca, ss })
				.Join(
					ClientData.ems_cc_security_issue_typeData,
					j7 => j7.ss.SecurityIssueTypeID,
					sit => sit.SecurityIssueTypeID,
					(j7, sit) => new { j7.ncpw, j7.pd, j7.rd, j7.p, j7.conv, j7.wd, j7.ca, j7.ss, sit })
				.LeftJoin(
					ClientData.v_cc_RedemptionWithProposedData,
					j8 => j8.ncpw.ConvertsIntoSeriesID,
					r => r.SecuritySeriesID,
					(j8, r) => new { j8.ncpw, j8.pd, j8.rd, j8.p, j8.conv, j8.wd, j8.ca, j8.ss, j8.sit, r })
				.LeftJoin(
					ClientData.v_cc_DividendWithProposedData,
					j9 => j9.ncpw.ConvertsIntoSeriesID,
					d => d.SecuritySeriesID,
					(j9, d) => new { j9.ncpw, j9.pd, j9.rd, j9.p, j9.conv, j9.wd, j9.ca, j9.ss, j9.sit, j9.r, d })
				.LeftJoin(
					ClientData.v_cc_ClientOutcomeScenarioSeniorityWithProposedData.Where(coss => coss.ScenarioID == scenarioID),
					j10 => j10.ncpw.ConvertsIntoSeriesID,
					coss => coss.SecuritySeriesID,
					(j10, coss) => new { j10.ncpw, j10.pd, j10.rd, j10.p, j10.conv, j10.wd, j10.ca, j10.ss, j10.sit, j10.r, j10.d, coss })
				.Where(
					w => w.ncpw.SeriesIssuestatusID.In(SeriesIssueStatus.Active, SeriesIssueStatus.PartiallyExercised)
					)
				.OrderBy(w => w.p.Seniority).ThenBy(w => w.ncpw.SecuritySeriesID).ThenBy(w => w.ncpw.affiliateID).ThenBy(w => w.ncpw.IssueID)
				.Select(
					s =>
					{
						decimal? scap = null;
						if (s.p.FixedCap != null)
							scap = (s.ncpw.NumberOfConvertWarrants ?? 0.0m) * s.p.FixedCap;
						else if (s.p.PercentCap != null)
							scap = (s.ncpw.NumberOfConvertWarrants ?? 0.0m) * (s.p.PricePerUnit * s.p.PercentCap);

						var cd = (decimal)s.ncpw.exercisePrice;

						if (s.pd != null)
							cd -= s.pd.BasePrefprice ?? 0.0m;
						else if (s.rd != null)
							cd -= s.rd.BasePrefprice ?? 0.0m;

						decimal? spay = null;
						if (s.d != null)
						{
							if (s.d.StockPaymentTypeID == 0)
								spay = -1m;
							else if (s.d.StockPaymentTypeID == 1)
								spay = (decimal?)s.d.FixedValuePaymentPrice;
							else if (s.d.StockPaymentTypeID == 2)
								spay = (decimal)s.p.PricePerUnit;
						}

						decimal bp = 0m;

						if (s.pd != null)
						{
							if (s.pd.BasePrefprice != null)
								bp = (decimal)s.pd.BasePrefprice;
						}
						else if (s.rd != null)
						{
							if (s.rd.BasePrefprice != null)
								bp = (decimal)s.rd.BasePrefprice;
						}
						string eName = null;
						string fName = null;
						string mName = null;
						string lName = null;
						string suf = null;

						if (s.ca != null)
						{
							eName = s.ca.EntityName;
							fName = s.ca.FirstName;
							mName = s.ca.MiddleName;
							lName = s.ca.LastName;
							suf = s.ca.Suffix;
						}

						var sit = 2;
						var ltid = ClientData.v_cc_clientData.First().LegalTypeID;
						if (ltid != null && ((LegalTypes)ltid).In(LegalTypes.LLC, LegalTypes.GP, LegalTypes.LP, LegalTypes.LLP))
							sit = 5;

						return new CascadeOutcomeConvertWarrant
						{
							IssueID = s.ncpw.IssueID,
							InvestorID = s.ncpw.affiliateID,
							InvestorName = fnGetFullName(eName, fName, mName, lName, suf),
							PreferredSeriesID = (int)s.ncpw.ConvertsIntoSeriesID,
							WarrantSeriesID = s.ncpw.SecuritySeriesID,
							SecuritySeriesName = s.ss.Name,
							RedemptionDividend = 0.0m,
							LiquidationDividend = 0.0m,
							ConvertedDividend = 0.0m,
							RedemptionLiquidation = s.rd != null ? s.rd.RedemptionLiquidation : 0.0m,
							BaseLiquidation = s.pd != null ? s.pd.BaseLiquidation ?? 0.0m : 0.0m,
							ConvertedLiquidation = s.pd != null ? s.pd.ConvertedLiquidation : 0.0m,
							NumberOfPreferred = s.conv == null ? 0.0m : (s.ncpw.NumberOfConvertWarrants ?? 0.0m) * s.conv.ConversionFactor,
							NumberOfCommon = 0.0m,
							NumberOfRestricted = 0.0m,
							IsPreferred = true,
							IsRestricted = false,
							Seniority = s.coss != null ? s.coss.Seniority : (s.p != null ? s.p.Seniority : (byte)0),
							IsParticipating = s.p.IsParticipating,
							PercentCap = s.p.PercentCap,
							FixedCap = s.p.FixedCap,
							SeriesCap = scap,
							IncludeDivCap = s.p.IncludeDivCap,
							ExercisePrice = (decimal)s.ncpw.exercisePrice,
							BasePrefPrice = (decimal)bp,
							WarDelta = cd,
							PaysInID = s.d != null ? s.d.PaysInID : (byte?)null,
							StockPaymentType = spay,
							OriginalIssueDate = (DateTime)s.ncpw.OriginalIssueDate,
							IsRedeemableOnly = s.conv == null && s.r != null ? true : false,
							SeriesIssueStatusID = s.ncpw.SeriesIssuestatusID,
							SeriesIssueType = sit,
							ConvFactor = s.conv != null ? s.conv.ConversionFactor : 1m,
							PricePerUnit = s.p.PricePerUnit ?? 0.0m
						};
					}
				).ToList();

			return t;

		}

		[Transaction]
		public List<CascadeOptionAnalysis> spGetCascadeOptionAnalysis(DateTime? calcDate, int? scenarioID)
		{
			ClientData.PullData(ProcedureNames.spGetCascadeOptionAnalysis);
			DateTime theCalcDate = (calcDate ?? DateTime.Now).Date;

			//	Clear any previously processed scenarios
			ResetToNoScenario();

			spGetSeriesIssueInclusionDatesNew(theCalcDate);
			spSetupIssueTables(scenarioID);
			spGetVestedUnitsIssue(null, null, theCalcDate, scenarioID, null);

			var tlDetail = new LedgerDetailsProcData(ClientId, ClientData, CapTableVersionId).spGetLedgerDetails(SecurityMacTypes.OptionWarrantStockAppreciationRight, false, null, null, theCalcDate, null, null, null, false, scenarioID);

			// Aggregate results
			var t = tlDetail
				.Join(
					ClientData.v_cc_security_series_with_proposedData,
					tl => tl.SecuritySeriesID,
					ss => ss.SecuritySeriesID,
					(tl, ss) => new { tl, ss })
				.LeftJoin(
					ClientData.morphSeriesIssueData,
					j1 => j1.tl.IssueID,
					si => si.IssueID,
					(j1, si) => new { j1.tl, j1.ss, si })
				.Join(
					ClientData.morphSeriesIssueInclusionDatesData.Where(siid => siid.StartDate <= theCalcDate && siid.SeriesIssueStatusID.In(SeriesIssueStatus.Active, SeriesIssueStatus.PartiallyExercised)),
					j1 => j1.si.IssueID,
					siid => siid.IssueID,
					(j1, siid) => new { j1.tl, j1.ss, j1.si, siid })

				.OrderBy(w => w.tl.ExercisePrice).ThenBy(w => w.tl.AffiliateID).ThenBy(w => w.tl.IssueID)
				.Select(
					s =>
					{
						string name = "";
						if ((SecurityMacTypes)s.tl.SecurityIssueMacroTypeID == SecurityMacTypes.Option)
							name = "Option Grant issued on " + ((DateTime)s.tl.IssueDate).ToString(DateFormat101);
						else if ((SecurityMacTypes)s.tl.SecurityIssueMacroTypeID == SecurityMacTypes.Warrant)
							name = "Warrant issued on " + ((DateTime)s.tl.IssueDate).ToString(DateFormat101);
						else if ((SecurityMacTypes)s.tl.SecurityIssueMacroTypeID == SecurityMacTypes.StockAppreciationRight)
							name = "Stock Appreciation Rights issued on " + ((DateTime)s.tl.IssueDate).ToString(DateFormat101);

						decimal nop = 0;
						//	Acceleration Percent:
						decimal vap = !s.ss.VestsUponControlChange || s.tl.TerminationDate <= theCalcDate
							//	If there is no vesting on control change or termination date is on or BEFORE the calc date, set acceleration % to 0 to exclude unvested
							? 0
							//	Otherwise use series issue or security series or 1 (if null)
							: s.si.VestAccelerationPercent ?? s.ss.VestAccelerationPercent ?? 1;

						if (((SecurityIssueTypes)s.ss.SecurityIssueTypeID) == SecurityIssueTypes.StockAppreciationRight)
							nop = 0;
						else if (((SecurityIssueTypes)s.ss.SecurityIssueTypeID).In(SecurityIssueTypes.OptionPlan, SecurityIssueTypes.Warrant))
							nop = s.tl.VestedUnits.Value - s.tl.UnitsExercised.Value + s.tl.UnvestedUnits.Value * vap;
						else
							nop = (decimal)s.tl.UnitsUnexercised;

						nop = fnConvertNegativeToZero(nop);

						decimal nor = 0;
						if (((SecurityIssueTypes)s.ss.SecurityIssueTypeID) == SecurityIssueTypes.StockAppreciationRight && !s.ss.VestsUponControlChange)
							nor = (decimal)s.tl.VestedUnits - (decimal)s.tl.UnitsExercised - (decimal)s.tl.CancelledUnits;
						else if (((SecurityIssueTypes)s.ss.SecurityIssueTypeID) == SecurityIssueTypes.StockAppreciationRight && s.ss.VestsUponControlChange && (s.si.VestAccelerationPercent ?? s.ss.VestAccelerationPercent) == 1)
							nor = (decimal)s.tl.UnitsIssued - (decimal)s.tl.UnitsExercised - (decimal)s.tl.CancelledUnits;
						else if (((SecurityIssueTypes)s.ss.SecurityIssueTypeID) == SecurityIssueTypes.StockAppreciationRight && s.ss.VestsUponControlChange && (s.si.VestAccelerationPercent ?? s.ss.VestAccelerationPercent) != 1)
							nor = ((decimal)s.tl.UnitsIssued - (decimal)s.tl.UnitsExercised - (decimal)s.tl.CancelledUnits) * ((decimal)s.tl.UnvestedUnits * (decimal)(s.si.VestAccelerationPercent ?? s.ss.VestAccelerationPercent));
						else nor = 0;

						nor = fnConvertNegativeToZero(nor);

						byte? wsen = null;

						var wsenR = ClientData.v_cc_preferred_with_proposedData
									.LeftJoin(
										ClientData.v_cc_ClientOutcomeScenarioSeniorityWithProposedData.Where(w1 => w1.ScenarioID == scenarioID),
										p => p.SecuritySeriesID,
										coss => coss.SecuritySeriesID,
										(p, coss) => new { p, coss })
									 .Where(w => w.p.SecuritySeriesID == s.tl.ConvertsIntoSeriesID)
									 .Select(s2 => new { Seniority = (s2.coss != null ? s2.coss.Seniority : s2.p.Seniority) })
									 //.ToList ();
									 .FirstOrDefault();
						if (wsenR != null)
							wsen = wsenR.Seniority;

						return new CascadeOptionAnalysis
						{
							IssueID = s.tl.IssueID,
							IssueName = name,
							InvestorID = s.tl.AffiliateID,
							InvestorName = s.tl.IssueHolder,
							SecuritySeriesID = s.tl.SecuritySeriesID,
							SecuritySeriesName = s.tl.SeriesType,
							ExercisePrice = s.tl.ExercisePrice,
							NumberOfOptions = nop,
							GrantType = s.ss.SecurityIssueTypeID,
							NumberOfRights = nor,
							WarrantConvertsInto = s.tl.ConvertsIntoSeriesID,
							WarrantIntoCommon = (s.tl.ConvertsIntoSeriesID != null ? ClientData.v_cc_security_series_with_proposedData.Where(w => w.SecuritySeriesID == (int)s.tl.ConvertsIntoSeriesID && w.IsCommon).Any() : false),
							WarrantIntoSeniority = wsen,
							WarrantIntoSeriesName = (s.tl.ConvertsIntoSeriesID != null ? ClientData.v_cc_security_series_with_proposedData.Where(w => w.SecuritySeriesID == s.tl.ConvertsIntoSeriesID).First().Name : ""),
							OriginalIssueDate = s.tl.IssueDate,
							UnitsIssued = s.tl.UnitsIssued,
							ClientProvidedID = s.tl.ClientProvidedID,
							ExPrevious = s.tl.UnitsExercised
						};
					}
				).ToList();

			return t;

		}
	}
}
