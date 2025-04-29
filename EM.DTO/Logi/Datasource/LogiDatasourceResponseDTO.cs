using Newtonsoft.Json;
using System.Collections.Generic;
namespace EM.DTO.Logi.Datasource
{
    public class LogiDatasourceResponseDTO
    {
        [JsonProperty("id")]
        public string Id { get; set; }
        [JsonProperty("name")]
        public string Name { get; set; }
        [JsonProperty("description")]
        public string Description { get; set; }
        [JsonProperty("storage")]
        public LogiDatasourceResponseStorageDTO Storage { get; set; }
        [JsonProperty("tags")]
        public List<string> Tags { get; set; }
    }
}