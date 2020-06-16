using System;
using System.Collections.Generic;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Transactions.Enums;
using FluentValidation.Results;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.ESPP.Validation;

namespace EM.BusinessLogic.ESPP
{
    public class ESPPPurchase : BaseEntity
    {
        public EquityHolder EquityHolder { get; set; }
        public int PurchasePeriodId { get; set; }
        public int OfferingPeriodId { get; set; }
        public int PlanId { get; set; }
        public int PurchaseId { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public decimal PurchaseAmount { get; set; }
        //public TransactionType TransactionType { get; set; }
        public decimal? TransactionShares { get; set; }
        public decimal PurchaseTotal { get; set; }
        public DateTime? GrantDate { get; set; }
        public decimal? PurchasePrice { get; set; }
        public decimal? GrantDateFairMarketValue { get; set; }
        public decimal? PurchaseDateFmv { get; set; }
        public decimal? LimitResidual { get; set; }
        public decimal? FractionResidual { get; set; }
        public decimal? TotalContributionsCollected { get; set; }
        public decimal? ValueAsOfGrantDate { get; set; }
        public string Approved { get; set; }
        public string DisplayName { get; set; }
        public decimal? RefundAmount { get; set; }
        public string Reason { get; set; }
        public string EquityholderCode { get; set; }
        public decimal? CarryForwardResidual { get; set; }
        public DateTime? SettlementDate { get; set; }
        public int? MasterPurchaseId { get; set; }

        public string Qualified423Plan { get; set; }
        public string PayrollSiteId { get; set; }
        public string PayrollLocation { get; set; }
        public int EquityholderId { get; set; }
        //public ISaveResult Save(IESPPOfferingPeriodsRepository repo, IESPPValidationRepository validationRepository, int companyId, int userId, int isTrial)
        //{
        //    var validationResult = Validate(validationRepository);
        //    if (IsValid)
        //    {
        //        return repo.SavePurchase(companyId, this, userId, isTrial);
        //    }
        //    var errorFactor = new ResultErrorFactory();
        //    return errorFactor.GetErrorResult(validationResult);
        //}

        private ValidationResult Validate(IESPPValidationRepository validationRepository)
        {
            var validator = new ESPPPurchaseValidator(validationRepository);
            var validationResult = validator.Validate(this);
            IsValid = validationResult.IsValid;
            return validationResult;
        }
    }
}
