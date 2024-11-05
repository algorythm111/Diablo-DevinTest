using Newtonsoft.Json;
using System.Collections.Generic;

namespace EM.DTO.Logi.Datasource
{
    public class LogiDatasourceFieldContent
    {
        [JsonProperty("origin")]
        public LogiDatasourceFieldOrigin Origin { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("label")]
        public string Label { get; set; }

        [JsonProperty("visible")]
        public bool Visible { get; set; }

        [JsonProperty("defaultMetric")]
        public string DefaultMetric { get; set; }

        [JsonProperty("dataType")]
        public string DataType { get; set; }

        [JsonProperty("statistics")]
        public Statistics Statistics { get; set; }

        [JsonProperty("disabledCapabilities")]
        public List<string> DisabledCapabilities { get; set; }

        [JsonProperty("rawFormatSupportTimeGroup")]
        public bool RawFormatSupportTimeGroup { get; set; }

        [JsonProperty("fieldName")]
        public string FieldName { get; set; }

        [JsonProperty("originalFieldName")]
        public string OriginalFieldName { get; set; }

        [JsonProperty("format")]
        public LogiDatasourceTimeFormat Format { get; set; }

        [JsonProperty("granularity")]
        public string Granularity { get; set; }
    }
}
