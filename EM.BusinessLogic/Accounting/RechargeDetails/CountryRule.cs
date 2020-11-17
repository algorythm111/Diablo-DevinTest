using EM.BusinessLogic.Accounting.Validations;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using FluentValidation.Results;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Accounting.RechargeDetails
{
    public class CountryRule
    {
        public string Description { get; set; }
        public string CountryCode { get; set; }
        public string Rule { get; set; }
        public string Basis { get; set; }
        public decimal AllocId { get; set; }
        public decimal RuleId { get; set; }

        [Transaction]
        public ISaveResult Save(int companyId, IAccountingRepository repo)
        {
            var validationResult = Validate();
            if (validationResult.IsValid)
            {
                return repo.SaveCountryRule(this, companyId);
            }
            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(validationResult);
        }

        [Transaction]
        public ValidationResult Validate()
        {
            var validator = new CountryRuleValidator();
            var validationResult = validator.Validate(this);
            return validationResult;
        }
    }
}
