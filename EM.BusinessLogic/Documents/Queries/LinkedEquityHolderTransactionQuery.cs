using EM.BusinessLogic.Transactions.Queries;
using EM.DTO.Documents.Enums;

namespace EM.BusinessLogic.Documents.Queries
{
    public class LinkedEquityHolderTransactionQuery : TransactionQuery
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MiddleName { get; set; }
        public string EquityHolderCode { get; set; }
        public int EntityId { get;  set; }
        public RecipientLinkType LinkType { get;  set; }
        public EnvelopeStatus? EnvelopeStatus { get;  set; }
    }
}
