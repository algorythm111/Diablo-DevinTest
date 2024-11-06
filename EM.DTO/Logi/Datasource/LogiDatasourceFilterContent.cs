using Newtonsoft.Json;
using System.Collections.Generic;

namespace EM.DTO.Logi.Datasource
{
    public class LogiDatasourceFilterContent
    {
        [JsonProperty("createdByUserID")]
        public string CreatedByUserID { get; set; }

        [JsonProperty("lastModifiedByUserID")]
        public string LastModifiedByUserID { get; set; }

        [JsonProperty("createdDate")]
        public string CreatedDate { get; set; }

        [JsonProperty("lastModifiedDate")]
        public string LastModifiedDate { get; set; }

        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("sids")]
        public List<Sid> Sids { get; set; }

        [JsonProperty("sourceId")]
        public string SourceId { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("restrictions")]
        public List<LogiDatasourceRestriction> Restrictions { get; set; }
    }
}
