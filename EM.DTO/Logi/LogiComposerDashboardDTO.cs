using System.Collections.Generic;

namespace EM.DTO.Logi
{
    /// <summary>
    /// Get Composer Dashboard
    /// </summary>
    public class LogiComposerDashboardDto
    {
        public List<LogiComposerDashboard> Content { get; set; }
    }
    public class LogiComposerDashboard
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Layout { get; set; }
        public bool ShowDescription { get; set; }
        public bool IsReportDashboard { get; set; }
        public string CreatorName { get; set; }
        public string CreatedByUserID { get; set; }
        public string LastModifiedByUserID { get; set; }
        public string CreatedDate { get; set; }
        public string LastModifiedDate { get; set; }
    }
}
