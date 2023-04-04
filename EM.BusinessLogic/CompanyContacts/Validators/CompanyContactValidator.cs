using EM.BusinessLogic.Interfaces.Persistence;
using EM.DTO.Documents.Enums;
using EM.Utilities;
using FluentValidation;
using System.Linq;

namespace EM.BusinessLogic.CompanyContacts.Validators
{
    public class CompanyContactValidator : AbstractValidator<CompanyContact>
    {
        public CompanyContactValidator(ICompanyContactRepository companyContactRepo)
        {
            RuleFor(x => x.DistributionGroups)
                .Must((x, v) => companyContactRepo.IsValidDistributionGroupIds(x.CompanyId, v.Select(l => (int)l.Id).ToList()));

            When(x => x.EquityHolderId.HasValue, () =>
            {
                // If equity holder contact, verify equity holder exists. Everything else is derived from equity holder.
                RuleFor(x => x)
                    .Must(x => companyContactRepo.IsValidEquityHolderId(x.CompanyId, x.EquityHolderId.Value))
                    .WithMessage("Participant not found.");

                RuleFor(x => x)
                    .Must(x => !companyContactRepo.IsEquityHolderContactExists(x.CompanyId, x.EquityHolderId.Value))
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
                    .Must((x, v) => companyContactRepo.IsValidJobTitleId(x.CompanyId, v.Id))
                    .When(x => x.JobTitle != null);
            });

        }
    }
}
