using EM.BusinessLogic.CompanyContacts.Queries;
using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Equityholders.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Documents.Queries
{
    public class RecipientQuery
    {
        public RecipientStatus Status { get; set; }
        public CompanyContactQuery CompanyContact { get; set; }
        public EquityHolderQuery EquityHolder { get; set; }
        public int DistributionGroupId { get; set; }
        public RecipientAuth AuthType { get; set; }
    }
}
