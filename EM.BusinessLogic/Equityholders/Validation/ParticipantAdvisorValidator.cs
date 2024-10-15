using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Equityholders.Validation
{
    public class ParticipantAdvisorValidator : AbstractValidator<ParticipantAdvisor>
    {
        public ParticipantAdvisorValidator(IEquityHolderValidationRepository repo, int companyId)
        {
            RuleFor(x => x.BrokerId).Must(x => x > 0);
            RuleFor(x => x.EquityHolderId).Must(x => x > 0);
            RuleFor(x => x)
                .Must(x => ValidateEquityHolderCompany(repo, companyId, x.EquityHolderId))
                .WithMessage("Participant ID must be associated to the company ID.");
        }

        [Trace]
        private bool ValidateEquityHolderCompany(IEquityHolderValidationRepository repo, int companyId, int equityHolderId)
        {
            return repo.Exists(equityHolderId, companyId);
        }
    }
}
