using System;

namespace EM.BusinessLogic.Workflow
{
    public abstract class BaseImportLogQueryResult
    {
        public decimal Id { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public string FileName { get; set; }
        public decimal? RecordsReadFromFile { get; set; }
        public decimal? LoadingErrors { get; set; }
        public decimal? RecordsProcessed { get; set; }
        public decimal? RecordsUploaded { get; set; }
        public decimal? RecordsRejected { get; set; }
        public decimal? TotalErrors { get; set; }
        public string ErrorTypes { get; set; }
        public string Comments { get; set; }
    }
}
