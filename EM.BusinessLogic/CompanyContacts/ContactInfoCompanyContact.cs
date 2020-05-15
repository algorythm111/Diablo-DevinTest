using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.Lookup;
using EM.DTO.Companies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
