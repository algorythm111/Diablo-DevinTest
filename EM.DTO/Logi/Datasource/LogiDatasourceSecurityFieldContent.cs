using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace EM.DTO.Logi.Datasource
{
    public class LogiDatasourceSecurityFieldContent
    {
        [JsonProperty("createdByUserID")]
        public string CreatedByUserID { get; set; }

        [JsonProperty("lastModifiedByUserID")]
        public string LastModifiedByUserID { get; set; }

        [JsonProperty("createdDate")]
        public DateTime CreatedDate { get; set; }

        [JsonProperty("lastModifiedDate")]
        public DateTime LastModifiedDate { get; set; }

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

        [JsonProperty("allowedValues")]
        public List<string> AllowedValues { get; set; }

        [JsonProperty("forbiddenValues")]
        public List<string> ForbiddenValues { get; set; }

        [JsonProperty("onCondition")]
        public string OnCondition { get; set; }
    }
}
