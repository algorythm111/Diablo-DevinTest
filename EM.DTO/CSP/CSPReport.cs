using Newtonsoft.Json;

namespace EM.DTO.CSP
{
    public class CSPReport
    {
        [JsonProperty("blocked-uri")]
        public string BlockedUri { get; set; }
        [JsonProperty("disposition")]
        public string Disposition { get; set; }
        [JsonProperty("document-uri")]
        public string DocumentUri { get; set; }
        [JsonProperty("effective-directive")]
        public string EffectiveDirective { get; set; }
        [JsonProperty("original-policy")]
        public string OriginalPolicy { get; set; }
        [JsonProperty("referrer")]
        public string Referrer { get; set; }
        [JsonProperty("status-code")]
        public int StatusCode { get; set; }
        [JsonProperty("violated-directive")]
        public string ViolatedDirective { get; set; }
        [JsonProperty("script-sample")]
        public string ScriptSample { get; set; }

    }
}
