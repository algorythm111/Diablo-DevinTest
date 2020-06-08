using EM.BusinessLogic.Equityholders.Queries;
using EM.BusinessLogic.Lookup.Qeries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.CompanyContacts.Queries
{
    public class CompanyContactQuery
    {
        public int Id { get; set; }
        public IEnumerable<LookupValueQuery> DistributionGroups { get; set; }
        public CompanyContactInfoQuery CompanyContactInfo { get; set; }
        public EquityHolderQuery EquityHolder { get; set; }
    }
}
