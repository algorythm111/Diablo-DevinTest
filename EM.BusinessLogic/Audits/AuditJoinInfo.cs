namespace EM.BusinessLogic.Audits
{
    public class AuditJoinInfo
    {
        public string Alias { get; set; }
        public string TableName { get; set; }
        public string AuditTableName { get; set; }
        public string DefaultSelect { get; set; }
        public string Join { get; set; }
        public string OverrideAuditJoin { get; set; }
    }
}