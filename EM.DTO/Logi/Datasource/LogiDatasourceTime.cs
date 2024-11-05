using Newtonsoft.Json;

namespace EM.DTO.Logi.Datasource
{
    public class Time
    {
        [JsonProperty("granularity")]
        public string Granularity { get; set; }

        [JsonProperty("timeZone")]
        public string TimeZone { get; set; }

        [JsonProperty("options")]
        public LogiDatasourceTimeOptions Options { get; set; }
    }
}
