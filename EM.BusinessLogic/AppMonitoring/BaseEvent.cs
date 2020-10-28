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
}
