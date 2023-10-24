using EM.BusinessLogic.Common.Validation;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;

namespace EM.BusinessLogic.Companies.Validation
{
    public class CompanyValidator : AbstractValidator<Company>
    {
        public CompanyValidator(ICompanyValidationRepository repo)
        {
            RuleFor(x => x.Id).GreaterThan(0);
            RuleFor(x => x.CompanyName).NotEmpty();
            RuleFor(x => x.TaxId).Matches("[0-9]{2}-[0-9]{7}").Unless(x => string.IsNullOrEmpty(x.TaxId));
            RuleFor(x => x.CompanyAddress).SetValidator(new AddressValidator());
            RuleFor(x => x.CurrencySettings).SetValidator(x => new CurrencySettingsValidator(repo, x));
            RuleFor(x => x.PrimaryContactInfo).SetValidator(new ContactInfoValidator());
            RuleFor(x => x.SecondaryContactInfo).SetValidator(new ContactInfoValidator());
            RuleFor(x => x.FtpProfile).SetValidator(new FtpProfileValidator());
            RuleFor(x => x.ExecutiveCompDisclosureInfo).SetValidator(new ExecutiveCompDisclosureInfoValidator());
            RuleForEach(x => x.CompanyBrokers).SetValidator(new CompanyBrokerSettingsValidator());
            RuleFor(x => x.FixSettings).SetValidator(new FixSettingsValidator());
            RuleFor(x => x.FixExerciseSettings).SetValidator(new FixExerciseSettingsValidator());
            RuleFor(x => x.ParticipantPortalConfiguration).SetValidator(x => new ParticipantPortalConfigurationValidator(repo, x.Id));
            RuleFor(x => x.ParticipantLabelInfo).SetValidator(new LabelInfoValidator());
            RuleFor(x => x.GrantLabelInfo).SetValidator(new LabelInfoValidator());
            RuleFor(x => x.CUSIP.Length).InclusiveBetween(0, 9).When(x => !string.IsNullOrEmpty(x.CUSIP)).WithMessage("CUSIP cannot be more than 9 characters long.");

            //RuleForEach(x => x.TerminationConfigurations).SetValidator(new TerminationConfigurationValidator());

        }
    }
}
