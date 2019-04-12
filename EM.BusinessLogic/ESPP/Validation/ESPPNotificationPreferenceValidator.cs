using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;


namespace EM.BusinessLogic.ESPP.Validation
{
    public class ESPPNotificationPreferenceValidator : AbstractValidator<ESPPNotificationPreference>
    {
        public ESPPNotificationPreferenceValidator(IESPPValidationRepository validationRepository, int currCompanyId)
        {
            RuleFor(x => x.DefaultFromAddress.Length <= 250);
            RuleFor(x => x.CompanyId == currCompanyId);
        }
    }
}
