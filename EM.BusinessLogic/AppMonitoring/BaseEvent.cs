using Certent.EM.AppMonitoring.NewRelic.Interfaces;
using EM.BusinessLogic.Documents.Enums;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.EnterpriseServices.Internal;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
        // Good to have properties that should be set for all events. Internal since 
        // AppMonitoringService should be source of truth
        public string MachineName { get; internal set; }
        public string Environment { get; internal set; }
    }

    public class DocumentManagementMigrationEvent : BaseEvent
    {
        [JsonConverter(typeof(StringEnumConverter))]
        public override DiabloEventCategory DiabloEventCategory { get; } = DiabloEventCategory.DocumentManagementCompanyDataMigration;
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
        public int SourceDocumentCount { get; set; }
    }

    public class DocumentManagementDocumentMigrationEvent : BaseEvent
    {
        public override DiabloEventCategory DiabloEventCategory { get; } = DiabloEventCategory.DocumentManagementDocumentMigration;
        public decimal MigrationScheduleId { get; set; }
        public decimal DocId { get; set; }
        [JsonConverter(typeof(StringEnumConverter))]
        public PackageType? PackageType { get; set; }
        public bool Success { get; set; }
        public string CCID { get; set; }
        public decimal CompanyId { get; set; }
        public string CompanyName { get; set; }
        public string DocNumber { get; set; }
    }
}
