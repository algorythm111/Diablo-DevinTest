
namespace EM.BusinessLogic.AuditHistory
{
    public class AuditNode
    {
        public decimal nodeId { get; set; }
        public decimal typeId { get; set; }
        public decimal parentNodeId { get; set; }
        public string name { get; set; }
        public string tableName { get; set; }
        public string filters { get; set; }
    }
}
