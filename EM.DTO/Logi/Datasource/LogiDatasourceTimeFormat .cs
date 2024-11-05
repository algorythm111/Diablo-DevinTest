using Newtonsoft.Json;

namespace EM.DTO.Logi.Datasource
{
    public class LogiDatasourceTimeFormat
    {
        [JsonProperty("time")]
        public Time Time { get; set; }
    }
}
