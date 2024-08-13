using System.Collections.Generic;

namespace EM.DTO.Reports
{
    public class LogiReportDTO
    {
        public string ReportCode { get; set; }
        public string LogiReportId { get; set; }
        public string LogonToken { get; set; }
        public string SessionId { get; set; }
        public long CompanyId { get; set; }
        public string ReportBeginDate { get; set; }
        public string ReportEndDate { get; set; }
        public string LogiManagedUrl { get; set; }
    }   
}
