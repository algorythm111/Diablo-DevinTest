using Newtonsoft.Json;
namespace EM.DTO.Logi.Datasource
{
    public class LogiDatasourceResponseNativeFieldDTO
    {
        [JsonProperty("originalFieldName")]
        public string OriginalFieldName { get; set; }
        [JsonProperty("fieldName")]
        public string FieldName { get; set; }
    }
}