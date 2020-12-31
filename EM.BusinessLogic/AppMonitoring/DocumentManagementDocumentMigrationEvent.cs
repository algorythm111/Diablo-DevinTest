using EM.DTO.Documents.Enums;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace EM.BusinessLogic.AppMonitoring
{
    public class DocumentManagementDocumentMigrationEvent : DocumentManagementMigrationEvent
    {
        public override DiabloEventCategory DiabloEventCategory { get; } = DiabloEventCategory.DocumentManagementDocumentMigration;
        [JsonConverter(typeof(StringEnumConverter))]
        public PackageType? PackageType { get; set; }
        public bool Success { get; set; }
    }
}
