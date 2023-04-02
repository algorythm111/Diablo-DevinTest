using EM.BusinessLogic.Interfaces.Persistence;
using FluentValidation;

namespace EM.BusinessLogic.CompanyContacts.Validators
{
    public class EquityHolderCompanyContactValidator : AbstractValidator<EquityHolderCompanyContact>
    {
        public EquityHolderCompanyContactValidator(ICompanyContactRepository companyContactRepo)
        {
            // If equity holder contact, verify equity holder exists. Everything else is derived from equity holder.
            RuleFor(x => x)
                .Must(x => companyContactRepo.EquityHolderExists(x.CompanyId, x.EquityHolderId))
                .WithMessage("Participant not found.");

            RuleFor(x => x)
                .Must(x => !companyContactRepo.ContactExists(x.CompanyId, x.EquityHolderId))
                .When(x => x.Id == default)
                .WithMessage("Participant may not be linked to multiple company contacts.");
        }
    }
}
