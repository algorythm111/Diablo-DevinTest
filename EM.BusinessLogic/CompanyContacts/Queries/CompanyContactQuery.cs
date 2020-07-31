using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Equityholders.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
