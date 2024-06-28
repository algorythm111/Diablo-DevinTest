using System;

namespace EM.DTO.BatchStatus
{
    public class BatchStatusLogsDTO
    {
            public int BatchNumber { get; set; }
            public string BatchType { get; set; }
            public string TriggeredBy { get; set; }
            public string PlanName { get; set; }
            public int PlanId { get; set; }
            public DateTime StartTime { get; set; }
            public DateTime? EndTime { get; set; }
            public string Status { get; set; }
            public string StatusRemarks { get; set; }
    }
}

