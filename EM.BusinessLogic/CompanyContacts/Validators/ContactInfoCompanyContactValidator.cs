using EM.BusinessLogic.Common.Validation;
using EM.DTO.Documents.Enums;
using FluentValidation;

namespace EM.BusinessLogic.CompanyContacts.Validators
{
    public class ContactInfoCompanyContactValidator : AbstractValidator<ContactInfoCompanyContact>
    {
        public ContactInfoCompanyContactValidator()
        {
            RuleFor(x => x.Email).NotEmpty();
            RuleFor(x => x.FirstName).NotEmpty();
            RuleFor(x => x.LastName).NotEmpty();

            RuleFor(x => x.Phone)
                .SetValidator(new PhoneValidator())
                .When(x => x.AuthType == RecipientAuth.SmsTwoFactor)
                .WithMessage("A valid phone number is required when SMS Two-Factor is selected.");

            RuleFor(x => x.AuthType)
                .NotEqual(RecipientAuth.Portal)
                .WithMessage("Participant Portal is not a valid selection for contact.");
        }
    }
}
