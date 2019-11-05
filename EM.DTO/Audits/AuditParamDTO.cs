using System.Collections.Generic;

namespace EM.DTO.Audits
{
    public class AuditParamDTO
    {
        public string TableName { get; set; }
        public string[] Columns { get; set; }
        public Dictionary<string, List<string>> JoinInfo { get; set; }
        public Dictionary<string, string> Alias { get; set; }
        public Dictionary<string, List<string>> Filters { get; set; }
        public Dictionary<string, string> DataTypes { get; set; }
    }
}
