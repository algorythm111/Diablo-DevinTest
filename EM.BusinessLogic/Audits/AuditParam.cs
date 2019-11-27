using System.Collections.Generic;
using EM.BusinessLogic.Interfaces;

namespace EM.BusinessLogic.Audits
{
    public class AuditParam
    {
        public string TableName { get; set; }
        public List<AuditJoinInfo> JoinInfoList { get; set; }
        public Dictionary<string, List<string>> Filters { get; set; }
        public bool IsCompnayfilter { get; set; }
    }

    public class AuditJoinInfo
    {
        public string Alias { get; set; }
        public string TableName { get; set; }
        public string AuditTableName { get; set; }
        public string DefaultSelect { get; set; }
        public string Join { get; set; }
    }

    public class AuditTabCount
    {
        public int NodeId { get; set; }
        public int Count { get; set; }
        public string Name { get; set; }
        public string TableName { get; set; }
    }

}
