using Newtonsoft.Json;

namespace EM.DTO.CSP
{
    public class CSPErrorReportDTO
    {
        [JsonProperty("csp-report")]
        public CSPReport CspReport { get; set; }
    }
}
