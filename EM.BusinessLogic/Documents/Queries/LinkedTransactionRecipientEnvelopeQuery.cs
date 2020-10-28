using EM.BusinessLogic.Transactions.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Documents.Queries
{
    public class LinkedTransactionRecipientEnvelopeQuery : LinkedEquityHolderRecipientEnvelopeQuery
    {
        public TransactionQuery TransactionQuery { get; set; }
    }
}
