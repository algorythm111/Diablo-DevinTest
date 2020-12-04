using System.Collections.Generic;
using EM.BusinessLogic.CapControls;
using EM.BusinessLogic.InboundLogistics;
using EM.BusinessLogic.Interfaces.Results;
using System;
using System.Data;
using EM.BusinessLogic.CapControls.PiuExitTableReport;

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
        List<BreakpointReport> GetBreakpointReport(int clientID, int capTableVersionID, DateTime exitDate);
        IList<PiuExitTableReportSummary> GetPiuExitTableReportSummary();
        IList<PiuExitTableReportDetail> GetPiuExitTableReportDetail();
        List<OutcomeAnalysisSelection> GetOutcomeAnalysisSelection(int clientID, Guid userID);
        OutcomeAnalysisReturn GetOutomeAnalysisReturn(int clientID, int scenarioID, int capTableVersionId);
        List<WaterfallAnalysis> GetWaterfalAnalysis();
        int ExecuteQuery(string procName, Dictionary<string, object> paramList, bool hasReturn, Dictionary<string, object> outParams = null);
        DataSet ReturnDataset(string procName, Dictionary<string, object> paramList, Dictionary<string, object> outParams = null);
        DataTable ReturnRecordset(string procName, Dictionary<string, object> paramList, Dictionary<string, object> outParams = null);
        string GetReportJsonData(string reportCode);
        PIUExitReport GetPIUExitReport(int companyId, DateTime exitDate, bool summary);
    }
}