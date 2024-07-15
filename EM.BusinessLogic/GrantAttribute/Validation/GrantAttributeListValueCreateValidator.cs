using FluentValidation;
using System.Collections.Generic;

namespace EM.BusinessLogic.GrantAttribute.Validation
{
    public class GrantAttributeListValueCreateValidator : AbstractValidator<GrantAttributeListValueResult>
    {
        public GrantAttributeListValueCreateValidator() {
            RuleFor(x => x.Value).NotEmpty().MaximumLength(100);
        }
        
    }
}
