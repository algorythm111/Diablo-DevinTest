using EM.BusinessLogic.CompanyContacts;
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
        int GetContactsCount(int companyID, Dictionary<string, List<string>> filters);
        List<CompanyContact> GetContacts(int companyID, int pageSize, int page, Dictionary<string, List<string>> filters, List<string> sorts);
    }
}
