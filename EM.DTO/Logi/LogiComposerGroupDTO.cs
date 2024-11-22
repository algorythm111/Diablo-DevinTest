
using Newtonsoft.Json;

namespace EM.DTO.Logi
{
    public class LogiComposerGroupDTO
    {
        [JsonProperty("group")]
        public LogiComposerGroup Group { get; set; }

        [JsonProperty("userIds")]
        public string[] UserIds { get; set; }

    }
}
