using System;
using System.Collections.Generic;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Dividends.Enums;
using EM.BusinessLogic.Dividends.Validations;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using FluentValidation.Results;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Dividends
{
    public class DEU : BaseEntity
    {
        public string Identifier { get; set; }
        public DateTime RecordDate { get; set; }
        public DateTime? PaymentDate { get; set; }
        public int StockOptionPlanId { get; set; }
        public string PlanName { get; set; }
        public AwardType? GrantType { get; set; }
        public int? AwardLabelsId { get; set; }
        public DateTime? GrantBeginDate { get; set; }
        public DateTime? GrantEndDate { get; set; }
        public bool CalculateCashDivEquivOnVestedOnly { get; set; }
        public bool CalculateBothUnvestedAndVested { get; set; }
        public DividendEquivalentType PaymentMethod { get; set; }
        public decimal? PaymentAmountPerUnit { get; set; }
        public decimal? InterestRate { get; set; }
        public int? Frequency { get; set; }
        public int? AccrualDays { get; set; }
        public decimal? FmvForRecordDate { get; set; }
        public DividendOrDividendEquivalent DividendOrDividendEquivalent { get; set; }
        public string AwardOrSecurityType { get; set; }
        public decimal? SharesPaid { get; set; }
        public decimal? UnvestedShares { get; set; }
        public decimal? TotalPayment { get; set; }
        public List<DividendTransaction> Transactions;
        public bool IsProcessed { get; set; }
        public string SecurityCurrency { get; set; }
        public bool? IsSavePreview { get; set; }
        public bool? IsPreviewDetail { get; set; }
        public DEU()
        {
            DividendOrDividendEquivalent = DividendOrDividendEquivalent.DividendEquivalent;
            Transactions = new List<DividendTransaction>();
        }

        [Trace]
        public ISaveResult SaveDividend(IDividendRepository dividendRepository)
        {
            var result = Validate();
            if (result.IsValid)
            {
                return dividendRepository.SaveDividendEquivalent(this);
            }
            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(result);
        }

        [Trace]
        public ISaveResult CreateNewDividendEquivalent(IDividendRepository dividendRepository, int companyId, int userId)
        {
            var result = Validate();
            if (result.IsValid)
            {
                return dividendRepository.CreateDividendEquivalent(this, companyId, userId);
            }
            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(result);
        }


        [Trace]
        private ValidationResult Validate()
        {
            var validator = new DEUValidator();
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }
    }
}
