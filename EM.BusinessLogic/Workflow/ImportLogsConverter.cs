using EM.Utilities.Extensions;
using System.Collections.Generic;
using System.Linq;

namespace EM.BusinessLogic.Workflow
{
    public static class ImportLogsConverter
    {
        public static ImportStatusLog ConvertToStatusLog(ImportStatusLogQueryResult importStatusQueryLog)
        {
            string status = importStatusQueryLog.Status;

            if (string.Equals(status.Trim(), "Completed", System.StringComparison.OrdinalIgnoreCase))
            {
                status = importStatusQueryLog.TotalErrors.ToInt() == 0 ? "Completed" : "Completed With Errors";
            }

            return new ImportStatusLog
            {
                Id = importStatusQueryLog.Id.ToInt(),
                StartTime = importStatusQueryLog.StartTime,
                EndTime = importStatusQueryLog.EndTime,
                FileName = importStatusQueryLog.FileName,
                FileType = importStatusQueryLog.FileType,
                RecordsReadFromFile = importStatusQueryLog.RecordsReadFromFile.ToInt(),
                LoadingErrors = importStatusQueryLog.LoadingErrors.ToInt(),
                RecordsProcessed = importStatusQueryLog.RecordsProcessed.ToInt(),
                RecordsUploaded = importStatusQueryLog.RecordsUploaded.ToInt(),
                RecordsRejected = importStatusQueryLog.RecordsRejected.ToInt(),
                TotalErrors = importStatusQueryLog.TotalErrors.ToInt(),
                UploadedBy = importStatusQueryLog.UploadedBy,
                Status = status,
                IsCustomImportFile = importStatusQueryLog.IsCustomImportFile,
                ErrorTypes = importStatusQueryLog.ErrorTypes,
                Comments = importStatusQueryLog.Comments
            };
        }

        public static List<ImportStatusLog> ConvertToStatusLogs(IEnumerable<ImportStatusLogQueryResult> importStatusQueryLogs)
        {
            return importStatusQueryLogs.Select(ConvertToStatusLog).ToList();
        }

        public static ImportRunLog ConvertToRunLog(ImportRunLogQueryResult importRunQueryLog)
        {
            return new ImportRunLog
            {
                Id = importRunQueryLog.Id.ToInt(),
                StartTime = importRunQueryLog.StartTime,
                EndTime = importRunQueryLog.EndTime,
                FileName = importRunQueryLog.FileName,
                RecordsReadFromFile = importRunQueryLog.RecordsReadFromFile.ToInt(),
                LoadingErrors = importRunQueryLog.LoadingErrors.ToInt(),
                RecordsProcessed = importRunQueryLog.RecordsProcessed.ToInt(),
                RecordsUploaded = importRunQueryLog.RecordsUploaded.ToInt(),
                RecordsRejected = importRunQueryLog.RecordsRejected.ToInt(),
                TotalErrors = importRunQueryLog.TotalErrors.ToInt(),
                Source = importRunQueryLog.Source,
                ErrorTypes = importRunQueryLog.ErrorTypes,
                Comments = importRunQueryLog.Comments
            };
        }
        public static List<ImportRunLog> ConvertToRunLogs(IEnumerable<ImportRunLogQueryResult> importRunQueryLogs)
        {
            return importRunQueryLogs.Select(ConvertToRunLog).ToList();
        }
    }
}
