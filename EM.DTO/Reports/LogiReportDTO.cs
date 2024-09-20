using System.Collections.Generic;

namespace EM.DTO.Reports
{
    public class LogiReportDTO
    {
        public int ReportId { get; set; }
        public string ReportCode { get; set; }
        public string LogiReportId { get; set; }
        public string Category { get; set; }
        public string SubCategory { get; set; }
        public string Description { get; set; }
        public string Name { get; set; }
        public string CompanyName { get; set; }
        public string StoredProcedureName { get; set; }
        public string TempTable { get; set; }
        public bool CompanySpecific { get; set; }
        public string LogiLogonTokenId { get; set; }
        public long? CompanyId { get; set; }
        public bool IsFavorite { get; set; }
        public bool IsCustomizable { get; set; }
        public int UserId { get; set; }
        public int Role { get; set; }
        public string ReportBeginDate { get; set; }
        public string ReportEndDate { get; set; }
        public string LogiBaseUrl { get; set; }
        public string SessionId { get; set; }
        public bool IsSystemGenerated { get; set; }
        public bool IsAdhocReport { get; set; }
        public int LogiSessionTimeout { get; set; }
    }   
}
