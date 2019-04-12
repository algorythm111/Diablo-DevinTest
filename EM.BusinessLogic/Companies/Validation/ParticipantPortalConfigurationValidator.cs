using FluentValidation;

namespace EM.BusinessLogic.Companies.Validation
{
    public class ParticipantPortalConfigurationValidator : AbstractValidator<ParticipantPortalConfiguration>
    {
        public ParticipantPortalConfigurationValidator()
        {
            RuleFor(x => x.LegacyPortalOptions).SetValidator(new LegacyPortalOptionsValidator());
            RuleFor(x => x.DashboardSettings).SetValidator(new DashboardSettingsValidator());
            RuleFor(x => x.OtherSettings).SetValidator(new OtherSettingsValidator());
            RuleFor(x => x.TabsSettings).SetValidator(new TabsSettingsValidator());
            RuleFor(x => x.StatementsSettings).SetValidator(new StatementsSettingsValidator());
        }
    }
}
