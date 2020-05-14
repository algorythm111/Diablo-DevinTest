using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.Lookup;
using EM.DTO.Companies;
using EM.Services.Services;

namespace EM.BusinessLogic.CompanyContacts
{
    interface ICompanyContact
    {
        CompanyContactDTO Create(ICompanyContactService companyContactService);
        CompanyContactDTO ToDto(ICompanyContactService companyContactService, LookupCategoryDomain companyTitles);
        CompanyContactDTO ToDto(ICompanyContactService companyContactService);
        CompanyContactDTO Update(ICompanyContactService companyContactService);
    }
}
