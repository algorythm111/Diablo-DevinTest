using FluentValidation;

namespace EM.BusinessLogic.Common.Validation
{
    public class ContactInfoValidator : AbstractValidator<ContactInfo>
    {
        public ContactInfoValidator()
        {
            RuleFor(x => x.MiddleInitial).Length(1).Unless(x => string.IsNullOrEmpty(x.MiddleInitial));
        }
    }
}
