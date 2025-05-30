using System;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Validation;
using EM.BusinessLogic.Interfaces;
using FluentValidation.Results;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Awards
{
    public class DividendEquivalent : BaseEntity
    {
        public int AwardId { get; set; }
        public int SequenceNumber { get; set; }
        public DateTime RecordDate { get; set; }
        public DateTime? PaymentDate { get; set; }
        public DividendEquivalentType PayoutType { get; set; }
        public decimal PaymentRate { get; set; }
        public decimal UnvestedAwardSharesOnRecordDate { get; set; }
        public decimal CashValue { get; set; }
        public decimal FairMarketValue { get; set; }
        public decimal SharesAwarded { get; set; }
        public decimal SharesCancelled { get; set; }
        public decimal? ResidualAmount { get; set; }
        public decimal? AccumulatedResidualAmount { get; set; }

        [Trace]
        public ValidationResult Validate()
        {
            var validator = new DividendEquivalentValidator();
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }
    }
}
