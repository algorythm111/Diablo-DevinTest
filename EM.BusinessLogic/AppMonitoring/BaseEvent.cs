using Certent.EM.AppMonitoring.NewRelic.Interfaces;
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
    public enum DiabloEventCategory
    {
        DocumentManagementDataMigration
    }

    public abstract class BaseEvent : INewRelicEvent
    {
        public virtual DateTimeOffset Timestamp { get; internal set; }
        public string EventType { get; } = "DiabloEvent";
        public abstract DiabloEventCategory DiabloEventCategory { get; }
    }

    public class DocumentManagementMigrationEvent : BaseEvent
    {
        [JsonConverter(typeof(StringEnumConverter))]
        public override DiabloEventCategory DiabloEventCategory { get; } = DiabloEventCategory.DocumentManagementDataMigration;
        public decimal MigrationScheduleId { get; set; }
        public int PackagesGenerated { get; set; }
        public int DistributionPackagesGenerated { get; set; }
        public int ExerciseAgreementPackagesGenerated { get; set; }
        public int GrantAcceptancePackagesGenerated { get; set; }
        public int CertificateRepresentationPackagesGenerated { get; set; }
        public int SeedCapitalPackagesGenerated { get; set; }
        public int SignaturePackagesGenerated { get; set; }
        public int StandAlonePackagesGenerated { get; set; }
        public long DurationMs { get; set; }
        public bool MigrationSuccess { get; set; }
        public string CCID { get; set; }
        public decimal CompanyId { get; set; }
        public string CompanyName { get; set; }
    }
}
