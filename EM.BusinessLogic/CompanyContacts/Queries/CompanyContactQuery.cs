using EM.BusinessLogic.Equityholders.Queries;
using EM.DTO.Documents.Enums;

namespace EM.BusinessLogic.CompanyContacts.Queries
{
    public class CompanyContactQuery
    {
        public RecipientAuth RecipientAuth { get; set; }
        public int Id { get; set; }
        public CompanyContactInfoQuery CompanyContactInfoQuery { get; set; }
        public EquityHolderQuery EquityHolderQuery { get; set; }
    }
}
