using Newtonsoft.Json;
namespace EM.DTO.Logi.Datasource
{
    public class LogiDatasourceResponseSingleCollectionDTO
    {
        [JsonProperty("connectionId")]
        public string ConnectionId { get; set; }
        [JsonProperty("schema")]
        public string Schema { get; set; }
        [JsonProperty("collection")]
        public string Collection { get; set; }
        [JsonProperty("parameters")]
        public LogiDatasourceResponseParameterDTO Parameters { get; set; }
    }
}