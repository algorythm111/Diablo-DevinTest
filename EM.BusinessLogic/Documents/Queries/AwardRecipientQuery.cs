using EM.BusinessLogic.Awards.Queries;
using EM.BusinessLogic.Equityholders.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Documents.Queries
{
    public class AwardRecipientQuery : LinkedRecipientQuery
    {
        public EquityHolderQuery EquityHolder { get; set; }
        public AwardQuery AwardQuery { get; set; }
    }
}
