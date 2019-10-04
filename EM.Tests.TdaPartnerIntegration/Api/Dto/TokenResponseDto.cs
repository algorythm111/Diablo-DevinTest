using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;

namespace EM.Tests.TdaPartnerIntegration.Api.Dto
{
    public class TokenResponseDto
    {
        [Required]
        [JsonProperty("access_token")]
        public string AccessToken { get; set; }

        [Required]
        [JsonProperty("expires_in")]
        public string ExpiresIn { get; set; }

        [Required]
        [JsonProperty("token_type")]
        public string TokenType { get; set; }
    }
}
