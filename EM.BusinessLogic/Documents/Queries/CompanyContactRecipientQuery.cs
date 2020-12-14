using EM.BusinessLogic.CompanyContacts.Queries;

namespace EM.BusinessLogic.Documents.Queries
{
    public class CompanyContactRecipientQuery : PackageRecipientQuery
    {
        public CompanyContactQuery CompanyContactQuery { get; set; }
    }
}
