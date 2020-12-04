using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Companies.Validation
{
    public class OtherSettingsValidator : AbstractValidator<OtherSettings>
    {
        public OtherSettingsValidator(ICompanyValidationRepository repo, int companyId)
        {
            RuleFor(x => x).Must(x => !PlanLinkExists(repo, companyId, x.ExerciseAgreementType)).WithMessage("Detach Plans from existing Exercise Agreement packages before updating Exercise Agreement Type to \"Grant Package Code\"");
            RuleFor(x => x).Must(x => !GrantPackageLinkExists(repo, companyId, x.ExerciseAgreementType)).WithMessage("Detach Grant Package Codes from existing Exercise Agreement packages before updating Exercise Agreement Type to \"Plan\"");
        }

        [Transaction]
        public bool PlanLinkExists(ICompanyValidationRepository repo, int companyId, string agreementType)
        {
            if (agreementType == "Grant Package Code" && repo.IsExerciseAgreementTypeChanged(companyId, agreementType))
            {
                return repo.IsPlanLinked(companyId);
            }
            else
            {
                return false;
            }
        }

        [Transaction]
        public bool GrantPackageLinkExists(ICompanyValidationRepository repo, int companyId, string agreementType)
        {
            if (agreementType == "Plan" && repo.IsExerciseAgreementTypeChanged(companyId, agreementType))
            {
                return repo.IsGrantPackageLinked(companyId);
            }
            else
            {
                return false;
            }
        }
    }
}
