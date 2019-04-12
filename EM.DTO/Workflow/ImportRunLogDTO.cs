using System;

namespace EM.DTO.Workflow
{
    public class ImportRunLogDTO
    {
        public int Id { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public string FileName { get; set; }
        public string Source { get; set; }
        public int RecordsReadFromFile { get; set; }
        public int LoadingErrors { get; set; }
        public int RecordsProcessed { get; set; }
        public int RecordsUploaded { get; set; }
        public int RecordsRejected { get; set; }
        public int TotalErrors { get; set; }
        public string ErrorTypes { get; set; }
        public TimeSpan Duration => EndTime?.Subtract(StartTime ?? EndTime.Value) ?? new TimeSpan();
    }
}
