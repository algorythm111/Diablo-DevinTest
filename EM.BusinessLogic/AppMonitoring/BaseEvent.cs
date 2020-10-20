using Certent.EM.AppMonitoring.NewRelic.Interfaces;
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
        public virtual DateTimeOffset Timestamp { get; }
        public string EventType { get; } = "DiabloEvent";
        public abstract DiabloEventCategory DiabloEventCategory { get; }
    }

    public class DocumentManagementMigrationEvent : BaseEvent
    {
        public override DiabloEventCategory DiabloEventCategory { get; } = DiabloEventCategory.DocumentManagementDataMigration;
        public decimal MigrationScheduleId { get; set; }
    }
}
