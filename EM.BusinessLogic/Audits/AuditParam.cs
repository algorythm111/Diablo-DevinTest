using System.Collections.Generic;

namespace EM.BusinessLogic.Audits
{
    public class AuditParam
    {
        public string TableName { get; set; }
        public string AuditTableName { get; set; }
        public List<AuditJoinInfo> JoinInfoList { get; set; }
        public Dictionary<string, List<string>> Filters { get; set; }
        public string ParentJoin { get; set; }
        public bool IsCompnayfilter { get; set; }
    }
}
