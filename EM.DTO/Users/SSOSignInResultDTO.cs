using Newtonsoft.Json.Linq;

namespace EM.DTO.Users
{
    public class SSOSignInResultDTO
    {
        public string Message { get; set; }
        public string UnauthorizedURL { get; set; }
        public JObject TokenResponse { get; set; }
    }
}
