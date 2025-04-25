using Newtonsoft.Json;
using System.Collections.Generic;
namespace EM.DTO.Logi.Datasource
{

    public class LogiDatasourceResponseDataEntityDTO
    {

        [JsonProperty("id")]
        public string Id { get; set; }
        [JsonProperty("name")]
        public string Name { get; set; }
        [JsonProperty("type")]
        public string Type { get; set; }
        [JsonProperty("singleCollection")]
        public LogiDatasourceResponseSingleCollectionDTO SingleCollection { get; set; }
        [JsonProperty("nativeFields")]
        public List<LogiDatasourceResponseNativeFieldDTO> NativeFields { get; set; }
        [JsonProperty("cacheSettings")]
        public LogiDatasourceResponseCacheSettingsDTO CacheSettings { get; set; }
        [JsonProperty("forbiddenFeatures")]
        public List<string> ForbiddenFeatures { get; set; }
    }
}