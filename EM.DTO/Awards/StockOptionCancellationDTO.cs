using System;

namespace EM.DTO.Awards
{
    public class StockOptionCancellationDTO
    {
        public int Id { get; set; }
        public string ClientSequenceNumber { get; set; }
        public DateTime CancellationDate { get; set; }
        public decimal SharesCancelled { get; set; }
        public string CancellationReason { get; set; } // enum
        public string ExpenseTreatment { get; set; } // enum
        public DateTime? EffectiveDate { get; set; }
        public DateTime SystemEntryDate { get; set; }
        public decimal TransanctionNumber { get; set; }
        public string Comment { get; set; }
        public DateTime? VestDateForCancelledShares { get; set; }
        public DateTime? VestDateAsOfDateForCancelledShares { get; set; }
    }
}
