using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.CapControls.Enum
{
	public enum ProcedureNames
	{
		AllData,
		NotFound,
		fnConvertNegativeToZero,
		fnGetFullName,
		fnGetScheduleEndDate,
		fnGetScheduleStartDate,
		fnGetSortName,
		fnGetTermDate,
		spGetAllControlledParties,
		spGetAnalyticsAll,
		spGetCapTableBaseData,
		spGetCapTableSummaryData,
		spGetCascadeOptionAnalysis,
		spGetCascadeOptionAnalysisDebt,
		spGetCascadeOutcomeBaseData,
		spGetCascadeOutcomeConvertDebt,
		spGetCascadeOutcomeConvertWarrant,
		spGetClientOutcomeScenario,
		spGetClientOutcomeScenarioCarveOut,
		spGetLedgerDetails,
		spGetLedgerInformation,
		spGetOptionHoldingsReportData,
		spGetOutcomeScenarioOverrides,
		spGetOutcomeScenarioSeries,
		spGetPreferredSeriesMultiEV,
		spGetSchedule,
		spGetScheduleDetail,
		spGetSecuritySeries,
		spGetSeries,
		spGetSeriesCarveOutAllocation,
		spGetSeriesDebt,
		spGetSeriesDebtDetail,
		spGetSeriesIssueInclusionDatesNew,
		spGetSeriesOptionPlan,
		spGetVestedUnitsIssue,
		spGetVestingSchedule,
		spGetVestUnits,
		spSetupIssueTables
	}
}
