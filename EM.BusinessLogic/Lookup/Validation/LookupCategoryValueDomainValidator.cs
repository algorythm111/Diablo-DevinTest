using System.Collections.Generic;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;

namespace EM.BusinessLogic.Lookup.Validation
{
    public class LookupCategoryValueDomainValidator : AbstractValidator<LookupCategoryValueDomain>
    {
        public LookupCategoryValueDomainValidator(ILookupValidationRepository lookupValidationRepository, int companyId)
        {
            RuleFor(x => x.Value).NotEmpty();
            RuleFor(x => x).Must(x => lookupValidationRepository.IsNotDuplicate(x.LookupValueId, x.Value, x.Id, companyId)).WithMessage("Lookup value is unique for a category. Please enter a different lookup value.");
        }
    }
}
