using System;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.ESPP.Enums;
using EM.BusinessLogic.ESPP.Validation;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation.Results;

namespace EM.BusinessLogic.ESPP
{
    public class ESPPContribution : BaseEntity
    {
        public EquityHolder EquityHolder { get; set; }
        public DateTime ContributionDate { get; set; }
        public int PurchasePeriodId { get; set; }
        public ESPPContributionType EsppContributionType { get; set; }
        public decimal Amount { get; set; }
        public ESPPEmployeeTransactionType TransactionType { get; set; }
        public string DisplayName { get; set; }
        public string EquityHolderCode { get; set; }
        public string PayrollSiteId { get; set; }
        public DateTime? LastModifiedDate { get; set; }
        public decimal ContributionAmountInput { get; set; }
        public decimal CurrencyExchangeRate { get; set; }
        public string ContributionCurrency { get; set; }
        public ISaveResult Save(IESPPOfferingPeriodsRepository repo, IESPPValidationRepository validationRepository, int companyId, int userId)
        {
            var validationResult = Validate(validationRepository, companyId);
            if (IsValid)
            {
                return repo.SavePurchasePeriodContribution(companyId, this, userId);
            }
            var errorFactor = new ResultErrorFactory();
            return errorFactor.GetErrorResult(validationResult);
        }

        private ValidationResult Validate(IESPPValidationRepository validationRepository, int companyId)
        {
            var validator = new ESPPContributionValidator(validationRepository, companyId);
            var validationResult = validator.Validate(this);
            IsValid = validationResult.IsValid;
            return validationResult;
        }
    }
}
