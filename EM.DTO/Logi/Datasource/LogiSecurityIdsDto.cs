using Newtonsoft.Json;

namespace EM.DTO.Logi.Datasource
{
    public class LogiSecurityIds
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("label")]
        public string Label { get; set; }
    }

   
}
