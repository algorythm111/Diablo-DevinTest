using Newtonsoft.Json;

namespace EM.DTO.Logi.Datasource
{
    public class Format
    {
        [JsonProperty("time")]
        public Time Time { get; set; }
    }
}
