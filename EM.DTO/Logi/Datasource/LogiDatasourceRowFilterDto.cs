using Newtonsoft.Json;
using System.Collections.Generic;

namespace EM.DTO.Logi.Datasource
{
    public class LogiDatasourceRowFilterDto
    {
        [JsonProperty("content")]
        public List<LogiDatasourceFilterContent> Content { get; set; }
    }
}
