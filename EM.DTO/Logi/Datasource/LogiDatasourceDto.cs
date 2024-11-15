using Newtonsoft.Json;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace EM.DTO.Logi.Datasource
{
    public class LogiDatasourceDto
    {
        [JsonProperty("sid")]
        public LogiSecurityIdentity Sid { get; set; }
        [JsonProperty("permissions")]
        public List<string> Permissions { get; set; }
    }
}
