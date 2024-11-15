using Newtonsoft.Json;

namespace EM.DTO.Logi.Datasource
{
    public class LogiDatasourceTimeOptions
    {
        [JsonProperty("second")]
        public string Second { get; set; }

        [JsonProperty("minute")]
        public string Minute { get; set; }

        [JsonProperty("hour")]
        public string Hour { get; set; }

        [JsonProperty("day")]
        public string Day { get; set; }

        [JsonProperty("week")]
        public string Week { get; set; }

        [JsonProperty("month")]
        public string Month { get; set; }

        [JsonProperty("quarter")]
        public string Quarter { get; set; }

        [JsonProperty("year")]
        public string Year { get; set; }
    }
}
