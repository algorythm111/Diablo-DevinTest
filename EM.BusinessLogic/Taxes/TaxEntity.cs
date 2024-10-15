using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Taxes.Validation;
using FluentValidation.Results;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Taxes
{
    public class TaxEntity : BaseEntity
    {
        public int companyId { get; set; }
        public string TaxEntityCode { get; set; }
        public string TaxEntityDescription { get; set; }
        public bool CorporateDefault { get; set; }
        public int LastModUserId { get; set; }

        [Trace]
        public ISaveResult Save(IAccountingRepository accountingRepository)
        {
            if (IsValid)
            {
                if (Id == 0)
                {
                    return accountingRepository.SaveTaxEntity(this, companyId, true);
                }
                return accountingRepository.SaveTaxEntity(this, companyId, false);
            }

            var result = Validate();
            if (result.IsValid)
            {
                return Save(accountingRepository);
            }

            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(result);
        }

        [Trace]
        private ValidationResult Validate()
        {
            var validator = new TaxEntityValidator();
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }
    }
}
