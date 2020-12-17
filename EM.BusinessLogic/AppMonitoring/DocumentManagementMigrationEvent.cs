namespace EM.BusinessLogic.AppMonitoring
{
    public abstract class DocumentManagementMigrationEvent: BaseEvent
    {
        public int MigrationScheduleId { get; set; }
        public int DocId { get; set; }
        public string CCID { get; set; }
        public int CompanyId { get; set; }
        public string CompanyName { get; set; }
        public string DocNumber { get; set; }
    }

}
