using System.Collections.Generic;

namespace EM.DTO.Audits
{
    public class AuditParamDTO
    {
        public string TableName { get; set; }
        public List<AuditJoinInfoDTO> JoinInfoList { get; set; }
        public Dictionary<string, List<string>> Filters { get; set; }
        public bool IsCompnayfilter { get; set; }
    }

    public class AuditJoinInfoDTO
    {
        public string Alias { get; set; }
        public string TableName { get; set; }
        public string AuditTableName { get; set; }
        public string DefaultSelect { get; set; }
        public string Join { get; set; }
    }

    public class AuditTabCountDTO
    {
        public int NodeId { get; set; }
        public int Count { get; set; }
        public string Name { get; set; }
        public string TableName { get; set; }
    }
}
