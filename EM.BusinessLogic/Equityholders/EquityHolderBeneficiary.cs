using EM.BusinessLogic.CompanyContacts;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Lookup;

namespace EM.BusinessLogic.Equityholders
{
    public class EquityHolderBeneficiary : BaseEntity
    {
        public LookupValueDomain Lookup { get; set; } = new LookupValueDomain();
        public ContactInfoCompanyContact Contact { get; set; } = new ContactInfoCompanyContact();
    }
}
