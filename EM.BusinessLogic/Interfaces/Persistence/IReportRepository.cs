using System;
using System.Collections.Generic;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Reports;
using EM.BusinessLogic.Communications;
using EM.BusinessLogic.Reports.Enums;
using EM.DTO.Reports;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IReportRepository
    {
        // Jobs (Queue)
        Task<(int totalCount, IList<BatchReportQueueEntry> pageData)> GetBatchQueue(int companyId, int roleId, int pageNum, int pageSize);
        
        List<BatchReportJob> GetAllBatchJobs(int company);
        
        List<BatchReportJob> GetBatchReportJobs(int companyId, DateTime startDate, DateTime endDate);

        //GetBatchReportJobByBatchId Method added by Shravan 29-Nov-18
        BatchReportJob GetBatchReportJobByBatchId(int companyId, int batchId);

        ISaveResult SaveBatchReportJob(int companyId, BatchReportQueueEntry batchReportJob);
        ISaveResult DeleteBatchReportJob(int batchReportJobId, int userId);
        ISaveResult CancelBatchReportJob(int batchReportJobId);

        //Batch Report
        List<BatchReport> GetAllBatchReports(int companyId, int roleId);
        BatchReport GetBatchReportById(int companyId, int batchReportId);
        ISaveResult PersistBatchReport(BatchReport batchReport);
        ISaveResult SaveBatchReportTypes(int batchReportId, BatchReportTypesDTO batchReportTypes, int companyId);
        ISaveResult DeleteBatchReport(int batchReportId, int userId);
        ISaveResult CopyBatchReport(int batchReportId, int companyId, int userId);
        List<Report> QueryReportsSimple(int companyId, int roleId, int userId);

        // Batch Report Entry
        BatchReportEntry GetBatchReportEntryDetails(int companyId, int batchReportEntryId);
        ISaveResult SaveBatchReportEntry(int companyId, int roleId, int userId, BatchReportEntry batchReport);
        ISaveResult AddBatchReportEntry(int batchReportId, string reportCode, bool includeCSV);
        ISaveResult DeleteBatchReportEntry(int batchReportId, string reportCode);

        //Schedule && Submit
        SubmitBatchOptions GetOptions(int companyId, int reportBatchId);
        ScheduleBatchOptions GetScheduleOptions(int companyId, int reportBatchId);
        ISaveResult SubmitBatch(SubmitBatch settings, int roleId, int userId, int companyId, int priority = 1);
        BatchReportSchedule GetBatchReportSchedule(int companyId, int batchReportId);
        ISaveResult SaveBatchReportSchedule(int companyId, int userId, int roleId, int batchReportId, BatchReportSchedule batchReportSchedule);
        ISaveResult UpdateScheduleState(int batchReportId, int scheduleId, int state);

        Document DownloadFile(int companyId, int jobId, int fileType);
        ISaveResult DeleteFile(int companyId, int jobId, int fileType);

        // Standard && Interactive Reports
        Report GetReport(int companyId, int roleId, int userId, string reportCode);
        List<Report> GetAllAvailableReports(int companyId, int roleId, int userId, bool capAnalyticsOnly = false);
        List<Report> GetFavoriteReports(int companyId, int roleId, int userId);
        List<Report> GetRecentReports(int companyId, int roleId, int userId);
        ReportFilterGraph GetFilters(int companyId, string reportCode, int roleId, int userId);
        FormReportFilter GetFormReportFilters(int companyId, int roleId, string reportCode);
        bool IsDeletedReport(int companyId, int roleId, int userId, string reportCode);

        List<ReportFilterItem> SearchFilterItems(int companyId, string filter, string value);
        Dictionary<string, string> LoadFilterItemsFromSQLWithSearch(string filterName, int companyId, string searchValue);
        Dictionary<string, string> LoadFiltersFromSQL(string sql, int companyId, string reportCode = "");
        Dictionary<string, string> LoadFiltersFromFunction(string functionName, string reportCode, int companyId, int roleId);
        ReportOptions GetCategorizationOptions(int companyId);
        ReportCriteria GetReportCriteriaByName(int companyId, string criteriaName);
        List<ReportCriteria> GetReportCriteria(int companyId, string reportCode);
        ISaveResult UpdateFavoriteReport(int companyId, int roleId, int userId, string reportCode, bool isFavorite);
        ISaveResult UpdateHideFormulasInExcel(int companyId, int roleId, int userId, string reportCode, bool IsHideFormulasInExcel);
        ISaveResult SaveReportCriteria(int companyId, string reportCode, string criteriaName, ReportFilterGraph filterGraph, bool useCamelcase = false);
        ISaveResult UpdateCategorizationOptions(int companyId, string reportCode, ReportOptions options);
        ISaveResult SaveCustomInteractiveReport(CustomInteractiveReport customReport, int companyId, int userId, int roleId);
        ISaveResult SaveCustomInteractiveReportV1(CustomInteractiveReport customReport, int companyId, int userId, int roleId);
        ISaveResult DeleteReport(Report report);

        //// Run Reports
        //ISaveResult RunReport(string sessionId, int roleId, int userId, int companyId, ReportType reportType, ReportFilterGraph filterGraph);

        ISaveResult RunStandardReport(string sessionId, int roleId, int userId, int companyId, ReportType reportType, ReportFilterGraph filterGraph, string responseFormat);

        //Standard Report - Actuate Version
        ISaveResult RunStandardReportV1(string sessionId, int roleId, int userId, int companyId, ReportType reportType, ReportFilterGraph filterGraph, string responseFormat);

        ISaveResult RunInteractiveReport(string sessionId, int roleId, int userId, int companyId, ReportType reportType, ReportFilterGraph filterGraph, List<string> formulaColumns);

        //Interactive Report - Actuate Version
        ISaveResult RunInteractiveReportV1(string sessionId, int roleId, int userId, int companyId, ReportType reportType, ReportFilterGraph filterGraph);

        ISaveResult RunHandsFreeReport(string sessionId, int roleId, int userId, int companyId, ReportType reportType, ReportFilterGraph filterGraph);

        ISaveResult RunFormReport(int sessionId, int roleId, int userId, int companyId, FormReportFilter formReportFilter);

        IEnumerable<ReportFilterItem> GetBuildableReports(int companyId, int roleId);

        ReportDetails GetReportDetails(int companyId, int roleId, string reportCode);
        string GenerateCapAnalyticsReportCode(string reportCode);
        bool GetParametersOnReport(int companyId, int jobId);

        /// <summary>
        /// Method to get count of Records processed by BRS.
        /// Added as part of CEM-28833 - View on Run time and Number of Records (1020)
        /// </summary>
        /// <param name="jobId"></param>
        /// <returns>Records count</returns>
        int GetRecordsProcessedCount(int jobId);

        /// <summary>
        /// Method to get Job Total Run Time.
        /// Added as part of CEM-28833 - View on Run time and Number of Records (1020)
        /// </summary>
        /// <param name="jobId"></param>
        /// <returns></returns>
        string GetJobRunTime(int jobId);

        ISaveResult RunDundasReport(string sessionId, int roleId, int userId, int companyId, ReportType reportType, ReportFilterGraph filterGraph, string responseFormat);
        List<Report> GetAllSymphonyReports(int companyId, int roleId, int userId);
    }
}
