using Newtonsoft.Json;
using System.Collections.Generic;

namespace EM.DTO.Logi.Datasource
{
    public class LogiDatasourceColumnFilterDto
    {
        [JsonProperty("content")]
        public List<LogiDatasourceSecurityFieldContent> Content { get; set; }
    }
}
