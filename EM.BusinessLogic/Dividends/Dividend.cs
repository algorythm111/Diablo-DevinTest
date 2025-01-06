using System;
using System.Collections.Generic;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Dividends.Enums;
using EM.BusinessLogic.Dividends.Validations;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Plans.Enums;
using FluentValidation.Results;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Dividends
{
    public class Dividend : BaseEntity
    {
        public int StockOptionPlanId { get; set; }
        public string PlanName { get; set; }
        public AwardType? RestrictedStockTypeCode { get; set; }
        public DateTime RecordDate { get; set; }
        public string Identifier { get; set; }
        public decimal? FmvForRecordDate { get; set; }
        public DateTime? PaymentDate { get; set; }
        public decimal? PaymentAmountPerUnit { get; set; }
        public decimal? TotalPayment { get; set; }
        public decimal? UnvestedShares { get; set; }
        public decimal? SharePaid { get; set; }
        public int SecurityId { get; set; }
        public string SecurityName { get; set; }
        public string AwardOrSecurityType { get; set; }
        public DividendAppliesTo AppliesTo { get; set; }
        public CalculationMethod CalculationMethod { get; set; }
        public CalculationPrice CalculationPrice { get; set; }
        public DateTime DeclarationDate { get; set; }
        public RoundingRule DividendRoundingRule { get; set; }
        public decimal? TaxableCompFMV { get; set; }
        public DividendEquivalentType PaymentMethod { get; set; }
        public decimal? DividendRate { get; set; }
        public List<DividendTransaction> Transactions;
        public DividendOrDividendEquivalent DividendOrDividendEquivalent { get; set; }
        public bool IsProcessed { get; set; }
        public string SecurityCurrency { get; set; }
        public bool? IsSavePreview { get; set; }
        public AwardType? GrantType { get; set; }
        public bool? IsPreviewDetail { get; set; }
        public Dividend()
        {
            Transactions = new List<DividendTransaction>();
            DividendOrDividendEquivalent = DividendOrDividendEquivalent.Dividend;
        }


        [Trace]
        public ISaveResult CreateNewDividend(IDividendRepository dividendRepository, int companyId, int userId)
        {
            var result = Validate();
            if (result.IsValid)
            {
                return dividendRepository.CreateDividend(this, companyId, userId);
            }
            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(result);
        }

        [Trace]
        private ValidationResult Validate()
        {
            var validator = new DividendValidator();
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }
    }
}
