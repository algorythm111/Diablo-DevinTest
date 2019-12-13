
namespace EM.DTO.Audits
{
    public class AuditNodeDTO
    {
        public decimal NodeId { get; set; }
        public decimal TypeId { get; set; }
        public decimal? ParentNodeId { get; set; }
        public string Name { get; set; }
        public string TableName { get; set; }
        public string AuditTableName { get; set; }
        public string Filters { get; set; }
        public string Keys { get; set; }
    }
}
