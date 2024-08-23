using FluentValidation;

namespace EM.BusinessLogic.Companies.Validation
{
    public class DashboardSettingsValidator : AbstractValidator<DashboardSettings>
    {
        public DashboardSettingsValidator()
        {
            RuleFor(ds => ds.EstimatedPriceValue1)
                .NotEmpty()
                .GreaterThan(0)
                .When(ds => ds.ShowEstimatedPriceValue && !ds.EstimatedPriceValue2.HasValue)
                .WithMessage("At least one estimated price value must be specified when 'Show Estimated Price Value' is checked");
            RuleFor(ds => ds.EstimatedPriceValue2)
                .NotEmpty()
                .GreaterThan(0)
                .When(ds => ds.ShowEstimatedPriceValue && !ds.EstimatedPriceValue1.HasValue)
                .WithMessage("At least one estimated price value must be specified when 'Show Estimated Price Value' is checked");
        }
    }
}