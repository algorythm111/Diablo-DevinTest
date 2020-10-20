using Certent.EM.AppMonitoring.NewRelic.Interfaces;
using EM.BusinessLogic.Documents.Enums;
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
        public override DiabloEventCategory DiabloEventCategory { get; } = DiabloEventCategory.DocumentManagementDataMigration;
        public decimal MigrationScheduleId { get; set; }
        public int PackagesGenerated { get; set; }
        public Dictionary<PackageType, int> PackagesByType { get; set; }
        public long DurationMs { get; set; }
    }
}
