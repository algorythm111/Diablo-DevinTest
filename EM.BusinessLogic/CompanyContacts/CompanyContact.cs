using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.Lookup;
using EM.DTO.Companies;
using EM.DTO.Documents.Enums;
using System;
using System.Collections.Generic;

namespace EM.BusinessLogic.CompanyContacts
{
    public abstract class CompanyContact : BaseEntity, ICompanyContact
    {
        public int CompanyId { get; set; }
        public List<int> DistributionGroupIds { get; set; }
        public bool IsActive { get; set; }
        public DateTime LastModifiedDate { get; set; }
        public RecipientAuth AuthType { get; set; }
        public bool IsLinkedToPackageEnvelope { get; set; }

        public abstract ISaveResultOfT<CompanyContactDTO> Create(ICompanyContactService companyContactService);
        public abstract CompanyContactDTO ToDto(ICompanyContactService companyContactService, LookupCategoryDomain companyTitles);
        public abstract CompanyContactDTO ToDto(ICompanyContactService companyContactService);
        public abstract ISaveResultOfT<CompanyContactDTO> Update(ICompanyContactService companyContactService);
    }
}
