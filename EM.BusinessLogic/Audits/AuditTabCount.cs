namespace EM.BusinessLogic.Audits
{
    public class AuditTabCount
    {
        public int NodeId { get; set; }
        public int Count { get; set; }
        public string Name { get; set; }
        public string TableName { get; set; }
        public string AuditTableName { get; set; }
    }
}