using Newtonsoft.Json;
namespace EM.DTO.Logi.Datasource
{
    public class LogiDatasourceResponseParameterDTO
    {
        [JsonProperty("EntityID")]
        public string EntityId { get; set; }
        [JsonProperty("Path")]
        public string Path { get; set; }
    }
}