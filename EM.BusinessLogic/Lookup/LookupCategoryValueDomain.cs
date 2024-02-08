using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Lookup.Validation;
using FluentValidation.Results;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Lookup
{
    public class LookupCategoryValueDomain : BaseEntity
    {
        public string Category { get; set; }
        public int? LookupValueId { get; set; }
        public string Value { get; set; }
        public string Description { get; set; }
        public int? ParentLookupValueId { get; set; }
        public string ParentLookupValue { get; set; }
        public string CountryDescription { get; set; }

        [Transaction]
        public ISaveResult Save(ILookupRepository lookupRepository, ILookupValidationRepository lookupValidationRepository, int companyId, int userId, int roleId)
        {
            var result = Validate(lookupValidationRepository, companyId);
            if (IsValid)
            {
                return lookupRepository.SaveLookup(this, companyId, userId, roleId);
            }

            var errResult = new ResultErrorFactory();
            return errResult.GetErrorResult(result);
        }

        [Transaction]
        public ValidationResult Validate(ILookupValidationRepository lookupValidationRepository, int companyId)
        {
            var validator = new LookupCategoryValueDomainValidator(lookupValidationRepository, companyId);
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }
    }
}