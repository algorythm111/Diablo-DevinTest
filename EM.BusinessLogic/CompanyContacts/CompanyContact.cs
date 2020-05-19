using EM.BusinessLogic.Common;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.Lookup;
using EM.DTO.Companies;
using EM.Services.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.CompanyContacts
{
    // TODO: This is should be pulled from Doc Management, which is in Jody's branch.
    public enum DocumentRecipientAuth
    {
        EmailTwoFactor = 1,
        None,
        ParticipantPortal,
        SMSTwoFactor
    }

    public abstract class CompanyContact : ICompanyContact
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public List<int> DistributionGroupIds { get; set; }
        public bool IsActive { get; set; }
        public DateTime LastModifiedDate { get; set; }
        public DocumentRecipientAuth AuthType { get; set; }

        public abstract ISaveResultOfT<CompanyContactDTO> Create(ICompanyContactService companyContactService);
        public abstract CompanyContactDTO ToDto(ICompanyContactService companyContactService, LookupCategoryDomain companyTitles);
        public abstract CompanyContactDTO ToDto(ICompanyContactService companyContactService);
        public abstract ISaveResultOfT<CompanyContactDTO> Update(ICompanyContactService companyContactService);
    }
}
