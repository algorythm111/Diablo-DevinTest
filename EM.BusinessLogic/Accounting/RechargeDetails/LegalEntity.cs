using EM.BusinessLogic.Accounting.Validations;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using FluentValidation.Results;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Accounting.RechargeDetails
{
    public class LegalEntity
    {
        public int LookupId { get; set; }
        public string Description { get; set; }
        public bool RechargeEligible { get; set; }

        [Transaction]
        public ISaveResult Save(int companyId, IAccountingRepository repo)
        {
            var validationResult = Validate();
            if (validationResult.IsValid)
            {
                return repo.SaveLegalEntity(this);
            }
            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(validationResult);
        }

        [Transaction]
        public ValidationResult Validate()
        {
            var validator = new LegalEntityValidator();
            var validationResult = validator.Validate(this);
            return validationResult;
        }
    }
}
