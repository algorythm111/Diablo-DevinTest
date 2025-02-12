using System;
using EM.BusinessLogic.Awards.Enums;

namespace EM.BusinessLogic.BulkAccountingUpdate.Override.CancellationExpenseTreatment
{
    /// <summary>
    /// This class represent all data-points for cancellation expense treatment.
    /// </summary>
    public class CancellationExpenseTreatment : BaseBulkAccountingOverride
    {
        public decimal? CancellationId { get; set; }
        public string TransactionCode { get; set; }
        public string ClientSequenceNumber { get; set; }
        public DateTime? CancellationDate { get; set; }
        public decimal? SharesCancelled { get; set; }
        public string CancellationReason { get; set; }
        public ExpenseTreatment? ExpenseTreatment { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public DateTime? SystemEntryDate { get; set; }
        public decimal? TransanctionNumber { get; set; }
        public DateTime? VestDateForCancelledShares { get; set; }
        public DateTime? VestDateAsOfDateForCancelledShares { get; set; }
        public decimal DEUsCancelled { get; set; }
    }
}
