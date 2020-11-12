using System;
using System.Collections.Generic;
using System.ComponentModel;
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
		[Description("PKG_EMS_CAPCONTROLS.sp_GetClientOutcomeScenario")]
		spGetClientOutcomeScenario,
		[Description("PKG_EMS_CAPCONTROLS.sp_GetClientOutcomeScenarioCarveOut")]
		spGetClientOutcomeScenarioCarveOut,
		spGetLedgerDetails,
		spGetLedgerInformation,
		spGetOptionHoldingsReportData,
		spGetOutcomeScenarioOverrides,
		[Description("PKG_EMS_CAPCONTROLS.sp_GetOutcomeScenarioSeries")]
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
