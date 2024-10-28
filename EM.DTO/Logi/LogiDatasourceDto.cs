using System.Collections.Generic;

namespace EM.DTO.Logi
{
    public class LogiDatasourceDto
    {
        public SecurityIdentity sid { get; set; }
        public List<string> permissions { get; set; }
    }
    public class SecurityIdentity
    {
        public string id { get; set; }
        public string type { get; set; }
    }

}
