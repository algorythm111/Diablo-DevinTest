using System.Collections.Generic;

namespace EM.DTO.Logi
{
    /// <summary>
    /// Logi Export Dashboard
    /// </summary>
    public class LogiComposerExportDashboard
    {
        public List<LogiComposerVisual> Visuals { get; set; }
    }
    public class LogiComposerColumn
    {
        public string Name { get; set; }
        public string Label { get; set; }
        public string Type { get; set; }
    }

    public class LogiComposerSource
    {
        public LogiComposerVariables Variables { get; set; }
        public string SourceId { get; set; }
        public string AccountId { get; set; }
        public string SourceName { get; set; }
    }

    public class LogiComposerVariables
    {
        public List<LogiComposerColumn> Columns { get; set; }
    }

    public class LogiComposerVisual
    {
        public string Id { get; set; }
        public string VisId { get; set; }
        public string VisualTypeId { get; set; }
        public string AccountId { get; set; }
        public string Type { get; set; }
        public string VisualName { get; set; }
        public LogiComposerSource Source { get; set; }
        public string CreatingUserName { get; set; }
        public string Level { get; set; }
        public string CreatedByUserID { get; set; }
        public string LastModifiedByUserID { get; set; }
        public string CreatedDate { get; set; }
        public string LastModifiedDate { get; set; }
    }
}
