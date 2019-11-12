using System.Collections.Generic;

namespace EM.DTO.Audits
{
    public class AuditParamDTO
    {
        public string TableName { get; set; }
        //public int? CompanyId { get; set; }
        //public string[] Columns { get; set; }
        public List<AuditJoinInfoDTO> JoinInfoList { get; set; }
        public Dictionary<string, List<string>> Filters { get; set; }
    }

    public class AuditJoinInfoDTO
    {
        public string TableName { get; set; }
        public string AuditTableName { get; set; }
        public string DefaultSelect { get; set; }
        public string Join { get; set; }
    }
}
