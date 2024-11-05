using Newtonsoft.Json;

namespace EM.DTO.Logi.Datasource
{
    public class LogiDatasourceFieldOrigin
    {
        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("nativeOrigin")]
        public LogiDatasourceNativeOrigin NativeOrigin { get; set; }
    }
}
