using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace EM.DTO.Logi.Datasource
{
    public class LogiDatasourceSecurityFieldDto
    {
        [JsonProperty("content")]
        public List<LogiDatasourceSecurityFieldContent> Content { get; set; }
    }
}
