using Newtonsoft.Json;
using System.Collections.Generic;

namespace EM.DTO.Logi.Datasource
{
    public class LogiDatasourceField
    {
        [JsonProperty("content")]
        public List<LogiDatasourceFieldContent> Content { get; set; }
    }
}
