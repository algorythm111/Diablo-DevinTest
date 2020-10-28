using Certent.EM.AppMonitoring.NewRelic.Interfaces;
using EM.BusinessLogic.Documents.Enums;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;

namespace EM.BusinessLogic.AppMonitoring
{
    public enum DiabloEventCategory
    {
        DocumentManagementCompanyDataMigration,
        DocumentManagementDocumentMigration,
    }

    public abstract class BaseEvent : INewRelicEvent
    {
        public string EventType { get; } = "DiabloEvent";
        public abstract DiabloEventCategory DiabloEventCategory { get; }
        // Property required by new relic
        public virtual DateTimeOffset Timestamp { get; internal set; }
    }

    public class DocumentManagementMigrationEvent : BaseEvent
    {
        [JsonConverter(typeof(StringEnumConverter))]
        public override DiabloEventCategory DiabloEventCategory { get; } = DiabloEventCategory.DocumentManagementCompanyDataMigration;
        public int MigrationScheduleId { get; set; }
        public long DurationMs { get; set; }
        public bool MigrationSuccess { get; set; }
        public string CCID { get; set; }
        public int CompanyId { get; set; }
        public string CompanyName { get; set; }
        public int SourceDocumentCount { get; set; }
    }

    public class DocumentManagementDocumentMigrationEvent : BaseEvent
    {
        public override DiabloEventCategory DiabloEventCategory { get; } = DiabloEventCategory.DocumentManagementDocumentMigration;
        public int MigrationScheduleId { get; set; }
        public int DocId { get; set; }
        [JsonConverter(typeof(StringEnumConverter))]
        public PackageType? PackageType { get; set; }
        public bool Success { get; set; }
        public string CCID { get; set; }
        public int CompanyId { get; set; }
        public string CompanyName { get; set; }
        public string DocNumber { get; set; }
    }
}
