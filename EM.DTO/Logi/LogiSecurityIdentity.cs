using Newtonsoft.Json;

namespace EM.DTO.Logi
{
    public class LogiSecurityIdentity
    {
        [JsonProperty("id")]
        public string Id { get; set; }
        [JsonProperty("type")]
        public string Type { get; set; }
    }
}
