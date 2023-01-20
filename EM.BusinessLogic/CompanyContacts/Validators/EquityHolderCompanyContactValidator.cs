using EM.BusinessLogic.Interfaces.Persistence;
using FluentValidation;
using System;

namespace EM.BusinessLogic.CompanyContacts.Validators
{
    public class EquityHolderCompanyContactValidator : AbstractValidator<EquityHolderCompanyContact>
    {
        public EquityHolderCompanyContactValidator(IEquityHolderRepository equityHolderRepo, ICompanyContactRepository companyContactRepo)
        {
            // If equity holder contact, verify equity holder exists. Everything else is derived from equity holder.
            RuleFor(x => x)
                .Must(x => equityHolderRepo.FindById(x.EquityHolderId, x.CompanyId, DateTime.Now) != null)
                .WithMessage("Participant not found.");

            RuleFor(x => x)
                .Must(x => !companyContactRepo.ContactExists(x.CompanyId, x.EquityHolderId))
                .When(x => x.Id == default)
                .WithMessage("Participant may not be linked to multiple company contacts.");
        }
    }
}
