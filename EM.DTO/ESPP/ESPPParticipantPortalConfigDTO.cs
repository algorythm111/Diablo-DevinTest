using System;
using EM.DTO.Securities;
using System.Collections.Generic;
using EM.DTO.Companies;

namespace EM.DTO.ESPP
{
    public class ESPPParticipantPortalConfigDTO
    {
        public decimal CompanyId { get; set; }
        public bool ShowEsppWizard { get; set; }
        public string EsppInitialEnrElecMsg { get; set; }
        public string EsppChangeElectionMsg { get; set; }
        public string EsppDeclineElectionMsg { get; set; }
    }
}
