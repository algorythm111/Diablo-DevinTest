using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Validation;
using EM.DTO.Documents.Enums;
using EM.Utilities;
using FluentValidation;

namespace EM.BusinessLogic.CompanyContacts.Validators
{
    public class CompanyContactValidator : AbstractValidator<CompanyContact>
    {
        public CompanyContactValidator(IEquityHolderValidationRepository validationRepo)
        {
            RuleFor(x => x.DistributionGroups)
                .Must((x, v) => validationRepo.IsValidDistributionGroups(x.CompanyId, v));

            When(x => x.EquityHolderId.HasValue, () =>
            {
                // If equity holder contact, verify equity holder exists. Everything else is derived from equity holder.
                RuleFor(x => x)
                    .Must(x => validationRepo.Exists(x.EquityHolderId.Value, x.CompanyId))
                    .WithMessage("Participant not found.");

                RuleFor(x => x)
                    .Must(x => !validationRepo.IsEquityHolderContactExists(x.CompanyId, x.EquityHolderId.Value))
                    .When(x => x.Id == default)
                    .WithMessage("Participant may not be linked to multiple company contacts.");
            }).Otherwise(() =>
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

                RuleFor(x => x.JobTitle)
                    .Must((x, v) => validationRepo.IsValidJobTitle(x.CompanyId, v))
                    .When(x => x.JobTitle != null);
            });
        }
    }
}
