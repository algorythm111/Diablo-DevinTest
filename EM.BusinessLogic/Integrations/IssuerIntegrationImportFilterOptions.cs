using System.Collections.Generic;
using EM.BusinessLogic.Interfaces;

namespace EM.BusinessLogic.Integrations
{
    public class IssuerIntegrationImportFilterOptions : BaseEntity
    {
        public IssuerIntegrationImportFilterOptions()
        {
            Provider = new List<string>();
            Status = new List<string>();
        }
        public List<string> Provider { get; set; }
        public List<string> Status { get; set; }
    }
}