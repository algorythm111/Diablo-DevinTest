using Newtonsoft.Json;
using System.Collections.Generic;

namespace EM.DTO.Logi.Datasource
{
    public class LogiSecurityIdsDto
    {
        [JsonProperty("content")]
        public List<LogiSecurityIds> Content { get; set; }
    }
}
