using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace EM.BusinessLogic.AppMonitoring
{
    public class DocumentManagementCompanyDataMigrationEvent : BaseEvent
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
}
