using System.Collections.Generic;

namespace EM.DTO.Integrations
{
    public class IssuerIntegrationImportFilterOptionsDTO
    {
        public IssuerIntegrationImportFilterOptionsDTO()
        {
            Provider = new List<string>();
            Status = new List<string>();
        }
        public List<string> Provider { get; set; }
        public List<string> Status { get; set; }
    }
}
