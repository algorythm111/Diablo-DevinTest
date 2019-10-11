using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;

namespace EM.Tests.TdaPartnerIntegration.Api.Dto
{
    public class TokenRequestDto
    {
        [Required]
        [JsonProperty("client_id")]
        public string ClientId { get; set; }

        [Required]
        [JsonProperty("client_secret")]
        public string ClientSecret { get; set; }

        [Required]
        [JsonProperty("grant_type")]
        public string GrantType { get; set; }

        [Required]
        [JsonProperty("scope")]
        public string Scope { get; set; }
    }
}
