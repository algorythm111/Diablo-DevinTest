using EM.DTO.Documents.Enums;
using EM.Utilities;
using FluentValidation;

namespace EM.BusinessLogic.CompanyContacts.Validators
{
    public class ContactInfoCompanyContactValidator : AbstractValidator<ContactInfoCompanyContact>
    {
        public ContactInfoCompanyContactValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress()
                .MaximumLength(120); // DB and RFC: 254, eSign: 120

            RuleFor(x => x.FirstName)
                .NotEmpty()
                .MaximumLength(50);

            RuleFor(x => x.LastName)
                .NotEmpty()
                .MaximumLength(50);
            
            RuleFor(x => x.CompanyName)
                .MaximumLength(255);

            RuleFor(x => x.Phone)
                .MaximumLength(15) // BS__EMS_CONTACT_INFO.CELLPHONE VARCHAR2(15)
                .NotEmpty()
                .When(x => x.AuthType == RecipientAuth.SmsTwoFactor)
                .WithMessage("A valid phone number is required when SMS Two-Factor is selected.");

            RuleFor(x => x.Phone)
                .Must(x => new PhoneNumberUtilProxy().IsValidNumber(x))
                .Unless(x => string.IsNullOrEmpty(x.Phone))
                .WithMessage("Please provide valid US or international phone number.");

            RuleFor(x => x.AuthType)
                .NotEqual(RecipientAuth.Portal)
                .WithMessage("Participant Portal is not a valid selection for contact.");
        }
    }
}
