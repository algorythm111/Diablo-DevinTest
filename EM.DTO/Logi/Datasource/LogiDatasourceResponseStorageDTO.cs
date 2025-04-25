using Newtonsoft.Json;
using System.Collections.Generic;
namespace EM.DTO.Logi.Datasource
{
    public class LogiDatasourceResponseStorageDTO
    {
        [JsonProperty("dataEntities")]
        public List<LogiDatasourceResponseDataEntityDTO> DataEntities { get; set; }
    }
}