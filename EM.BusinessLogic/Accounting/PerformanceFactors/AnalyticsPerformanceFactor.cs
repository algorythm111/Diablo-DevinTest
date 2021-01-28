using EM.BusinessLogic.Accounting.Validations;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation.Results;
using NewRelic.Api.Agent;
using System;

namespace EM.BusinessLogic.Accounting.PerformanceFactors
{
    public class AnalyticsPerformanceFactor : BaseEntity, IFuncClass
    {
        public int CompanyId { get; set; }
        public AwardType AwardType { get; set; }
        public DateTime GrantDate { get; set; }
        public string AwardNumber { get; set; }
        public decimal AnalyticsPerfFactor { get; set; }
        public int Plan { get; set; }
        public string PlanName { get; set; }

        [Transaction]
        public ISaveResult Save(IAccountingRepository accountingRepository, IAccountingValidationRepository validationRepo)
        {
            if (IsValid)
            {
                return accountingRepository.SaveAnalyticsPerformanceFactor(this);
            }
            var result = Validate(validationRepo);
            if (result.IsValid)
            {
                return Save(accountingRepository, validationRepo);
            }

            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(result);
        }

        [Trace]
        private ValidationResult Validate(IAccountingValidationRepository validationRepo)
        {
            var validator = new AnalyticsPerformanceFactorValidator(validationRepo);
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }
    }
}
