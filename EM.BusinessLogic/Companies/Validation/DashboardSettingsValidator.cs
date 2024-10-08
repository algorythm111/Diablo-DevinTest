using FluentValidation;

namespace EM.BusinessLogic.Companies.Validation
{
    public class DashboardSettingsValidator : AbstractValidator<DashboardSettings>
    {
        public DashboardSettingsValidator()
        {
            When(ds => ds.ShowEstimatedPriceValue, () =>
            {
                When(ds => ds.EstimatedPriceValue1.HasValue, () => 
                {
                    RuleFor(ds => ds.EstimatedPriceValue1)
                        .GreaterThan(0)
                        .WithMessage("At least one estimated price value greater than 0 must be specified");
                });
                When(ds => !ds.EstimatedPriceValue1.HasValue, () =>
                {
                    RuleFor(ds => ds.EstimatedPriceValue2)
                        .NotEmpty()
                        .WithMessage("At least one estimated price value must be specified when 'Show Estimated Price Value' is checked");
                });
                When(ds => ds.EstimatedPriceValue2.HasValue, () => 
                {
                    RuleFor(ds => ds.EstimatedPriceValue2)
                        .GreaterThan(0)
                        .WithMessage("At least one estimated price value greater than 0 must be specified");
                });
                When(ds => !ds.EstimatedPriceValue2.HasValue, () =>
                {
                    RuleFor(ds => ds.EstimatedPriceValue1)
                        .NotEmpty()
                        .WithMessage("At least one estimated price value must be specified when 'Show Estimated Price Value' is checked");
                });
            });
        }
    }
}