using EM.BusinessLogic.Transactions.Queries;
using EM.BusinessLogic.Transactions.SeedCapital;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Documents.Queries
{
    public class LinkedSeedCapitalIssueRecipientEnvelopeQuery : LinkedEquityHolderRecipientEnvelopeQuery
    {
        public SeedCapitalIssuanceQuery SeedCapitalIssuanceQuery { get; set; }
    }
}
