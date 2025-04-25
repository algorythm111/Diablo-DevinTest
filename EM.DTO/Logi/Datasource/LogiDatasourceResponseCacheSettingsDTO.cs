using Newtonsoft.Json;
namespace EM.DTO.Logi.Datasource
{
    public class LogiDatasourceResponseCacheSettingsDTO
    {
        [JsonProperty("rawCacheEnabled")]
        public bool RawCacheEnabled { get; set; }
        [JsonProperty("rawCacheTtl")]
        public int RawCacheTtl { get; set; }
    }
}