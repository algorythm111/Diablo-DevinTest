using System;

namespace EM.BusinessLogic.Workflow
{
    public class ImportStatusLog
    {
        public int Id { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public DateTime? QueueTimeStamp { get; set; }
        public string FileName { get; set; }
        public string FileType { get; set; }
        public string Source { get; set; }
        public int RecordsReadFromFile { get; set; }
        public int LoadingErrors { get; set; }
        public int RecordsProcessed { get; set; }
        public int RecordsUploaded { get; set; }
        public int RecordsRejected { get; set; }
        public int TotalErrors { get; set; }
        public string UploadedBy { get; set; }
        public string Status { get; set; }
        public bool IsCustomImportFile { get; set; }
        public string ErrorTypes { get; set; }
        public TimeSpan Duration => EndTime?.Subtract(StartTime ?? EndTime.Value) ?? new TimeSpan();
    }
}
