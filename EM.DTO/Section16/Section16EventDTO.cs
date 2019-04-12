using System;

namespace EM.DTO.Section16
{
    public class Section16EventDTO
    {
        public int Id { get; set; }
        public string Participant { get; set; }
        public string FormType { get; set; }
        public DateTime TransactionDate { get; set; }
        public string TransactionType { get; set; } //TODO - handle this enum when it really becomes an enum
        public string TransactionId { get; set; }
        public int SharesTransacted { get; set; }
        public decimal TransactionPrice { get; set; }
        public DateTime? FilingDate { get; set; }
    }
}
