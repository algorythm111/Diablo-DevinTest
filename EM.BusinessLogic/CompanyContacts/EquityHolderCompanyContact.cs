using EM.BusinessLogic.CompanyContacts.Validators;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.Lookup;
using EM.DTO.Companies;
using FluentValidation.Results;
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

        [Transaction]
        public ValidationResult Validate(IEquityHolderRepository equityHolderRepository, ICompanyContactRepository companyContactRepository)
        {
            var validator = new EquityHolderCompanyContactValidator(equityHolderRepository, companyContactRepository);
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }
    }
}
