using System.Collections.Generic;
using FluentValidation.Internal;

namespace EM.BusinessLogic.Audits
{
    public class AuditParam
    {
        public string TableName { get; set; }
        //public int? CompanyId { get; set; }
        //public string[] Columns { get; set; }
        public List<AuditJoinInfo> JoinInfoList { get; set; }
        public Dictionary<string, List<string>> Filters { get; set; }
        //public Dictionary<string, string> DataTypes { get; set; }
    }

    public class AuditJoinInfo
    {
        public string TableName { get; set; }
        public string AuditTableName { get; set; }
        public string DefaultSelect { get; set; }
        public string Join { get; set; }
    }

}
