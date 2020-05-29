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
    public class EquityHolderCompanyContact : CompanyContact
    {
        public int EquityHolderId { get; set; }

        public override ISaveResultOfT<CompanyContactDTO> Create(ICompanyContactService companyContactService)
        {
            return companyContactService.CreateContact(this);
        }

        public override CompanyContactDTO ToDto(ICompanyContactService companyContactService, LookupCategoryDomain companyTitles)
        {
            return companyContactService.CreateContactDTO(this, companyTitles);
        }

        public override CompanyContactDTO ToDto(ICompanyContactService companyContactService)
        {
            return companyContactService.CreateContactDTO(this);
        }

        public override ISaveResultOfT<CompanyContactDTO> Update(ICompanyContactService companyContactService)
        {
            return companyContactService.UpdateContact(this);
        }
    }
}
