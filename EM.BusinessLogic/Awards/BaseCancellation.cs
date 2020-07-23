using System;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Interfaces;

namespace EM.BusinessLogic.Awards
{
    public abstract class BaseCancellation : BaseEntity
    {
        public string ClientSequenceNumber { get; set; }
        public DateTime CancellationDate { get; set; }
        public decimal SharesCancelled { get; set; }
        public CancellationReason? CancellationReason { get; set; }
        public ExpenseTreatment? ExpenseTreatment { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public DateTime? SystemEntryDate { get; set; }
        public decimal TransanctionNumber { get; set; }
        public string Comment { get; set; }
        public DateTime? VestDateForCancelledShares { get; set; }
        public DateTime? VestDateAsOfDateForCancelledShares { get; set; }
    }
}
