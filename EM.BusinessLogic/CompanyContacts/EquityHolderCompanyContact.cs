using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.Lookup;
using EM.DTO.Companies;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.CompanyContacts
{
    public class EquityHolderCompanyContact : CompanyContact
    {
        public int EquityHolderId { get; set; }

        [Transaction]
        public override ISaveResultOfT<CompanyContactDTO> Create(ICompanyContactService companyContactService)
        {
            return companyContactService.CreateContact(this);
        }

        [Transaction]
        public override CompanyContactDTO ToDto(ICompanyContactService companyContactService, LookupCategoryDomain companyTitles)
        {
            return companyContactService.CreateContactDTO(this, companyTitles);
        }

        [Transaction]
        public override CompanyContactDTO ToDto(ICompanyContactService companyContactService)
        {
            return companyContactService.CreateContactDTO(this);
        }

        [Transaction]
        public override ISaveResultOfT<CompanyContactDTO> Update(ICompanyContactService companyContactService)
        {
            return companyContactService.UpdateContact(this);
        }
    }
}
