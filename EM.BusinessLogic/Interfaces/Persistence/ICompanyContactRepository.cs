using EM.BusinessLogic.CompanyContacts;
using EM.DTO.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface ICompanyContactRepository
    {
        CompanyContact CreateCompanyContact(int companyId, CreateContactInfoContact companyContact);
        CompanyContact CreateCompanyContact(int companyId, CreateEquityHolderCompanyContact companyContact);
        (int totalCount, List<CompanyContact> pageData) GetContacts(int companyID, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sort);
        void DeleteContact(int companyId, int companyContactId);
        CompanyContact GetContact(int companyId, int id);
        CompanyContact UpdateContact(int companyID, UpdateContactInfoContact updateCompanyContact);
        CompanyContact UpdateContact(int companyID, UpdateEquityHolderCompanyContact updateCompanyContact);
    }
}
