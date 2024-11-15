using System;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Taxes.Validation;
using FluentValidation.Results;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Taxes
{
    public class TaxableEvent : BaseEntity
    {
        public TaxEventType TaxEventType { get; set; }
        public DateTime ProcessedEventDate { get; set; }
        public DateTime ScheduledDate { get; set; }
        public decimal SharesTaxed { get; set; }
        public decimal DEUSharesTaxed { get; set; }
        public decimal FairMarketValueAtEvent { get; set; }
        public decimal TradePrice { get; set; }
        public decimal PurchasePrice { get; set; }
        public decimal WithheldSharesForTaxes { get; set; }
        public decimal TaxableGain { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal AdditionalTax { get; set; }
        public decimal BrokerFees { get; set; }
        public decimal SharesSold { get; set; }
        public decimal ResidualCashPaid { get; set; }
        //public ShareElectionMethod ShareElectionMethod { get; set; }
        public TaxPaymentMethod TaxPaymentMethod { get; set; }
        public bool HasLongSharesLots { get; set; }

        [Trace]
        public ValidationResult Validate()
        {
            var validator = new TaxableEventValidator();
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }
    }
}
