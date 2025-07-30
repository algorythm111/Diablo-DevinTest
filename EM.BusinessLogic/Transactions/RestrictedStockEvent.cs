using System;
using System.Collections.Generic;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Taxes;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.BusinessLogic.Transactions.Validation;
using FluentValidation.Results;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.TransactionAttribute;

namespace EM.BusinessLogic.Transactions
{
    public class RestrictedStockEvent : BaseEntity
    {
        public int EquityholderId { get; set; }
        public int AwardId { get; set; }
        public DateTime? EventDate { get; set; }
        public TransactionType TransactionType { get; set; }
        public TaxEventType TaxEventType { get; set; }
        public DateTime? ProcessedEventDate { get; set; }
        public DateTime? ScheduledDate { get; set; }
        public decimal EventShares { get; set; }
        public decimal? REShares { get; set; }
        public decimal DividendEquivalentShares { get; set; }
        public decimal? RetirementEligibleDEShares { get; set; }
        public TaxPaymentMethod TaxPaymentMethod { get; set; }
        public ShareElectionMethod ShareElectionMethod { get; set; }
        public decimal FMVonEventDate { get; set; }
        public decimal OrdinaryIncome { get; set; }
        public decimal SalePrice { get; set; }
        public decimal SharesSold { get; set; }
        public decimal FeesAndCommissions { get; set; }
        public decimal CashDistributed { get; set; }
        public decimal SharesWithheldForTaxes { get; set; }
        public decimal SharesWithheldForTaxesApplied { get; set; }
        public decimal SharesWithheldFmvOverride { get; set; }
        public decimal CashDEUDistributions { get; set; }
        public List<ExerciseTaxItem> TaxItems { get; set; }
        public EquityHolder EquityHolder { get; set; }
        public IRestrictedAward RestrictedAward { get; set; }
        public List<TransactionAttributeMapping> TransactionAttributes { get; set; }

        public RestrictedStockEvent()
        {
            TaxItems = new List<ExerciseTaxItem>();
            EquityHolder = new EquityHolder();
            RestrictedAward = new RSA();
            TransactionAttributes = new List<TransactionAttributeMapping>();
        }

        [Trace]
        public ValidationResult Validate(ITransactionValidationRepository valRepo)
        {
            var validator = new RestrictedStockEventValidator(valRepo);
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }

        [Trace]
        public ISaveResult Update(ITransactionRepository repo, ITransactionValidationRepository valRepo, int companyId, int userId)
        {
            var errFac = new ResultErrorFactory();
            if (IsValid)
            {
                return repo.UpdateRestrictedStockEvent(companyId, userId, this);
            }

            var result = Validate(valRepo);
            if (result.IsValid)
            {
                var saveResult = Update(repo, valRepo, companyId, userId);
                return saveResult;
            }
            return errFac.GetErrorResult(result);
        }
    }
}
