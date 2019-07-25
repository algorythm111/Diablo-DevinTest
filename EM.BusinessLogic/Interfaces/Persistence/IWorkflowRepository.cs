using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Users;
using EM.BusinessLogic.Workflow;
using System;
using System.Collections.Generic;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IWorkflowRepository
    {
        List<ImportRunLog> GetUploadLogs(int roleId, int companyId, int pageSize, int pageNum, out int totalCount);

        ImportData GetUploadLogData(int companyId, int runlogId, int pageNum, int pageSize, out int totalRecords);
        ImportData GetUploadLogData(int companyId, int runlogId);
        ISaveResult DeleteUploadLogs(int companyId, int id);

        List<ImportError> GetUploadErrorLogs(int companyId, int importLogId);
        Dictionary<int, string> GetUploadErrorTypes(int companyId, int importLogId);
        void WriteExceptionToWorkflow(Exception ex, SessionValues sessionVars, Uri uri);

        string SendEmail(string toEmailAddress, string fromEmailAddress, string subject, string plainMessage,
            string htmlMessage, int? workflowQueueId, int? messageTypeId, int? companyId, int? userId, int? roleId);

        string SendLoginPasswordNotification(string fromEmailAddress, string subject, string plainMessage,
            string targetGroup, int? companyId);

        Tuple<int, List<WorkflowEmail>> GetWorkflowEmailHistory(int companyId, int pageSize, int pageNum, Dictionary<string, List<string>> filters = null, string sortColumn = "LASTMODDATETIME", bool sortDescending = false);

        int GetEsppAdminServicesRoleIdByName();
    }
}
