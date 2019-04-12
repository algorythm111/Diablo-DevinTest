using System;
using System.Collections.Generic;
using EM.BusinessLogic.Companies;
using EM.BusinessLogic.ESPP.Enums;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Securities;
using FluentValidation.Results;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.ESPP.Validation;
 
namespace EM.BusinessLogic.ESPP
{

    public class ESPPParticipantPortalConfig : BaseEntity
    {
        public decimal CompanyId { get; set; }
        public bool ShowEsppWizard { get; set; }
        public string EsppInitialEnrElecMsg { get; set; }
        public string EsppChangeElectionMsg { get; set; }
        public string EsppDeclineElectionMsg { get; set; }
        public ISaveResult Save(int companyId, int userId, IESPPValidationRepository validationRepo, IESPPParticipantPortalConfigRepository repo)
        {
            return repo.SaveEsppParticipantPortalConfig(companyId, userId, this);
        }
    }
}
