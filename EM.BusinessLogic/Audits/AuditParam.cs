using System.Collections.Generic;

namespace EM.BusinessLogic.Audits
{
    public class AuditParam
    {
        public string TableName { get; set; }
        public int? CompanyId { get; set; }
        public string[] Columns { get; set; }
        public string DefaultSelect { get; set; }
        public string DefaultParent { get; set; }
        public string DefaultAuditParent { get; set; }
        public string [] ParentColumns { get; set; }
        public string[] ParentJoins { get; set; }
        public string DefaultParentWhere { get; set; }
        public Dictionary<string, List<string>> Filters { get; set; }
        public Dictionary<string, string> DataTypes { get; set; }
    }
}
