using EM.Utilities.Extensions;
using System.Collections.Generic;
using System.Linq;

namespace EM.BusinessLogic.Workflow
{
    public static class ImportLogsConverter
    {
        public static ImportStatusLog ConvertToStatusLog(ImportStatusQueryLog importStatusQueryLog)
        {
            return new ImportStatusLog
            {
                Id = importStatusQueryLog.Id.ToInt(),
                StartTime = importStatusQueryLog.StartTime,
                EndTime = importStatusQueryLog.EndTime,
                QueueTimeStamp = importStatusQueryLog.QueueTimeStamp,
                FileName = importStatusQueryLog.FileName,
                FileType = importStatusQueryLog.FileType,
                Source = importStatusQueryLog.Source,
                RecordsReadFromFile = importStatusQueryLog.RecordsReadFromFile.ToInt(),
                LoadingErrors = importStatusQueryLog.LoadingErrors.ToInt(),
                RecordsProcessed = importStatusQueryLog.RecordsProcessed.ToInt(),
                RecordsUploaded = importStatusQueryLog.RecordsUploaded.ToInt(),
                RecordsRejected = importStatusQueryLog.RecordsRejected.ToInt(),
                TotalErrors = importStatusQueryLog.TotalErrors.ToInt(),
                UploadedBy = importStatusQueryLog.UploadedBy,
                Status = importStatusQueryLog.Status,
                IsCustomImportFile = importStatusQueryLog.IsCustomImportFile,
                ErrorTypes = importStatusQueryLog.ErrorTypes
            };
        }

        public static List<ImportStatusLog> ConvertToStatusLogs(IEnumerable<ImportStatusQueryLog> importStatusQueryLogs)
        {
            return importStatusQueryLogs.Select(ConvertToStatusLog).ToList();
        }
    }
}
