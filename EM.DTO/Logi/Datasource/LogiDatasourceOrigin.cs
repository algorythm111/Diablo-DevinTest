using Newtonsoft.Json;

namespace EM.DTO.Logi.Datasource
{
    public class Origin
    {
        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("nativeOrigin")]
        public NativeOrigin NativeOrigin { get; set; }
    }
}
