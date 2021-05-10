using EM.BusinessLogic.CompanyContacts.Validators;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.Lookup;
using EM.DTO.Companies;
using FluentValidation.Results;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.CompanyContacts
{
    public class ContactInfoCompanyContact : CompanyContact
    {
        public int ContactInfoId { get; set; }
        public int? JobTitleId { get; set; }
        public string CompanyName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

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
        public ValidationResult Validate()
        {
            var validator = new ContactInfoCompanyContactValidator();
            var result = validator.Validate(this);
            return result;
        }
    }
}
