using System;

namespace EM.DTO.Connectors
{
    public class TransferJobDTO
    {
        public int Id { get; set; }
        public DateTime? ScheduleTime { get; set; }
        public string FileType { get; set; }
        public string FileTypeDiplayName { get; set; }
        public string TransferType { get; set; } // enum
        public string Status { get; set; } // enum
        public int Retries { get; set; }
        public DateTime? LastAttemptedTime { get; set; }
        public string Message { get; set; }
        public bool HasErrors { get; set; }
        public int RunId { get; set; }
        public int ConnectorCompanyFileId { get; set; }
        public int ConnectorFileId { get; set; }
        public bool IsApproved { get; set; }
    }
}
