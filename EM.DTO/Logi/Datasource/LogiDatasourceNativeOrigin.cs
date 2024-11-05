using Newtonsoft.Json;
using System.Collections.Generic;

namespace EM.DTO.Logi.Datasource
{
    public class LogiDatasourceNativeOrigin
    {
        [JsonProperty("originalName")]
        public string OriginalName { get; set; }

        [JsonProperty("originalType")]
        public string OriginalType { get; set; }

        [JsonProperty("dataEntityId")]
        public string DataEntityId { get; set; }

        [JsonProperty("rawFormat")]
        public RawFormat RawFormat { get; set; }

        [JsonProperty("metaFlags")]
        public List<object> MetaFlags { get; set; }
    }

    public class RawFormat { }
}
