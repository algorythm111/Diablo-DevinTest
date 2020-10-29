using EM.BusinessLogic.Documents.Enums;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.AppMonitoring
{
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
