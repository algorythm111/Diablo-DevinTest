using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.Lookup;
using EM.DTO.Companies;
using EM.Services.Services;

namespace EM.BusinessLogic.CompanyContacts
{
    public interface ICompanyContact
    {
        ISaveResultOfT<CompanyContactDTO> Create(ICompanyContactService companyContactService);
        ISaveResultOfT<CompanyContactDTO> Update(ICompanyContactService companyContactService);
        CompanyContactDTO ToDto(ICompanyContactService companyContactService, LookupCategoryDomain companyTitles);
        CompanyContactDTO ToDto(ICompanyContactService companyContactService);
    }
}
