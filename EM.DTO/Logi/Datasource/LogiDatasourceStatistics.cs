using Newtonsoft.Json;

namespace EM.DTO.Logi.Datasource
{
    public class Statistics
    {
        [JsonProperty("cacheEnabled")]
        public bool CacheEnabled { get; set; }

        [JsonProperty("refreshable")]
        public bool Refreshable { get; set; }

        [JsonProperty("cardinality")]
        public int Cardinality { get; set; }
    }
}
