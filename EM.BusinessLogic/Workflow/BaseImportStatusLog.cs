using System;

namespace EM.BusinessLogic.Workflow
{
    public abstract class BaseImportStatusLog
    {
        public decimal Id { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public DateTime? QueueTimeStamp { get; set; }
        public string FileName { get; set; }
        public string FileType { get; set; }
        public string Source { get; set; }
        public decimal? RecordsReadFromFile { get; set; }
        public decimal? LoadingErrors { get; set; }
        public decimal? RecordsProcessed { get; set; }
        public decimal? RecordsUploaded { get; set; }
        public decimal? RecordsRejected { get; set; }
        public decimal? TotalErrors { get; set; }
        public string UploadedBy { get; set; }
        public string Status { get; set; }
        public bool IsCustomImportFile { get; set; }
        public string ErrorTypes { get; set; }
        public TimeSpan Duration => EndTime?.Subtract(StartTime ?? EndTime.Value) ?? new TimeSpan();
    }
}
