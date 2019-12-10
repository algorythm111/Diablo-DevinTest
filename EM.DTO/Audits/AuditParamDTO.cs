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
}
