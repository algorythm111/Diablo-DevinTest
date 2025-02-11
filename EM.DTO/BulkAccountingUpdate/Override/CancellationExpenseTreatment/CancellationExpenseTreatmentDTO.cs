using System;
using static EM.DTO.BulkAccountingUpdate.Enum.BulkAccountingEnum;

namespace EM.DTO.BulkAccountingUpdate.Override
{
    /// <summary>
    /// This class represent all data-points for cancellation expense treatment
    /// </summary>
    public class CancellationExpenseTreatmentDTO : BaseBulkAccountingOverrideDTO
    {
        public decimal? CancellationId { get; set; }
        public string ClientSequenceNumber { get; set; }
        public DateTime? CancellationDate { get; set; }
        public decimal SharesCancelled { get; set; }
        public CancellationReason? CancellationReason { get; set; }
        public ExpenseTreatment? ExpenseTreatment { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public DateTime? SystemEntryDate { get; set; }
        public decimal TransanctionNumber { get; set; }
        public string Comment { get; set; }
        public DateTime? VestDateForCancelledShares { get; set; }
        public DateTime? VestDateAsOfDateForCancelledShares { get; set; }
        public decimal DEUsCancelled { get; set; }
    }
}
