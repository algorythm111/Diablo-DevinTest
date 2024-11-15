using Newtonsoft.Json;
using System.Collections.Generic;

namespace EM.DTO.Logi.Datasource
{
    public class LogiDatasourceRestriction
    {
        [JsonProperty("path")]
        public string Path { get; set; }

        [JsonProperty("operation")]
        public string Operation { get; set; }

        [JsonProperty("value")]
        public List<string> Value { get; set; }

        [JsonProperty("label")]
        public string Label { get; set; }
    }
}
