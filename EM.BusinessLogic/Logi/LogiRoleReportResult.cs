using System.Collections.Generic;

namespace EM.BusinessLogic.Logi
{
    public class LogiRoleReportResult
    {
        public IList<LogiRoleReportPrivilegeSyncResult> LogiRoleReportPrivileges { get; set; }
        public string LogiReportId { get; set; }
        public decimal ReportId { get; set; }
    }
}
