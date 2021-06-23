using System.Collections.Generic;
using EM.BusinessLogic.CapControls;
using EM.BusinessLogic.InboundLogistics;
using EM.BusinessLogic.Interfaces.Results;
using System;
using System.Data;
using EM.BusinessLogic.Reports;
using EM.BusinessLogic.CapControls.OutcomeAnalysis;
using EM.BusinessLogic.CapControls.WaterfallAnalysis;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface ICapControlsRepository
    {
        string GetDeploymentContext(string keyName);
        CapTableInfo GetLastUpdateInfo(int companyId);
        ISaveResult UpdateCapAnalyticsRunDateTime(int companyId, int userId);

        List<InvestorDataObject> GetInvestorObjects(int companyId);
        //having trouble getting query to execute
        List<CommonSeriesData> GetCommonSeries(int companyId);
        List<CommonOwnershipData> GetCommonOwnership(int companyId);

        List<WarrantPlanSeriesData> GetWarrantSeries(int companyId);
        List<WarrantPlanOwnershipData> GetWarrantOwnership(int companyId);
        List<WarrantPlanExerciseData> GetWarrantExercise(int companyId);
        List<OptionPlanSeriesData> GetOptionPlanSeries(int companyId);
        List<OptionPlanOwnershipData> GetOptionPlanOwnership(int companyId);
        List<OptionPlanExerciseData> GetOptionPlanExercises(int companyId);
        List<PreferredConvertibleSeriesData> GetPreferredConvertibleSeries(int companyId);
        List<PreferredNonConvertibleSeriesData> GetPreferredNonConvertibleSeries(int companyId);
        List<PreferredOwnershipData> GetPreferredOwnership(int companyId);
        List<VestingScheduleObjectData> GetVestingScheduleObjects(int companyId);
        List<SharesNotSent> GetSharesNotSent(int companyId);
        void ClearValidationData(int companyId);
        List<BreakpointReport> GetBreakpointReport(int clientID, DateTime exitDate, string incProfitInterest = "Y");
        PersonalOutcome GetPersonalOutcomeReport(int clientID, int scenarioId, bool showAll = false, List<string> investor = null, string incProfitInterest = "Y");
        List<OutcomeAnalysisSelection> GetOutcomeAnalysisSelection(int clientID, Guid userID);
        List<WaterfallAnalysis> GetWaterfalAnalysis();
         string GetReportJsonData(string reportCode, int companyId, List<ReportFilter> filters);
        PIUExitReport GetPIUExitReport(int companyId, DateTime exitDate, string incProfitInterest, string incSeedCapital, bool summary);
        OutcomeScenarioReportResult GetOutcomeScenarioReport(int companyId, int scenarioId);
        OutcomeScenarioReportResult GetOutcomeScenarioForEVReport(int companyId, decimal enterpriseValue, DateTime exitDate);
        OutcomeScenarioReportResult GetOutcomeScenarioReport_HardcodedData();
        List<WaterfallAnalysis> GetWaterfallAnalysisReport(int companyId, decimal startEV, decimal endEV, DateTime exitDate, int scenarioId, string[] securityIds, string[] equityHolderIds, bool showProceeds, int numberOfNodes);
        DataSet ReturnCompanyData(int companyId, string tableNames, int? scenarioId, DateTime exitDateForReport, char includePIUFilterValue);
    }
}