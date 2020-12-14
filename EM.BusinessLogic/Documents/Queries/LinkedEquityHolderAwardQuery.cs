using EM.DTO.Documents.Enums;
using System;

namespace EM.BusinessLogic.Documents.Queries
{
    public class LinkedEquityHolderAwardQuery : Awards.Queries.GrantQuery
    {
        public string GrantStatus { get; set; }
        public DateTime? GrantDate { get; set; }
        public int LinkId { get; set; }
        public EnvelopeStatus? EnvelopeStatus { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MiddleName { get; set; }
        public string EquityHolderCode { get; set; }
    }
}
