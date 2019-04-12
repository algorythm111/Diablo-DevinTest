using System;

namespace EM.DTO.Reports
{
    public class BatchReportJobDTO : BaseDto
    {
        public int Id { get; set; }
        public int BatchReportId { get; set; }
        public string JobPriority { get; set; } // enum
        public string JobStatusCode { get; set; }
        public DateTime SubmitTimestamp { get; set; }
        public DateTime? StartTimestamp { get; set; }
        public DateTime? CompleteTimestamp { get; set; }
        public string JobName { get; set; }
        public string JobRequestor { get; set; }
        public int DependencyJobId { get; set; }
        public string ServiceName { get; set; }
        public string MachineName { get; set; }
    }
}
