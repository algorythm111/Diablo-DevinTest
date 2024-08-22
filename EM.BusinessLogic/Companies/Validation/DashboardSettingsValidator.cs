using FluentValidation;

namespace EM.BusinessLogic.Companies.Validation
{
    public class DashboardSettingsValidator : AbstractValidator<DashboardSettings>
    {
        public DashboardSettingsValidator()
        {
            When(ds => ds.ShowEstimatedValues, () =>
            {
                When(ds => !ds.EstimatedPriceValue1.HasValue, 
                    () => RuleFor(ds => ds.EstimatedPriceValue2).NotNull().GreaterThan(0));
                When(ds => !ds.EstimatedPriceValue2.HasValue, 
                    () => RuleFor(ds => ds.EstimatedPriceValue1).NotNull().GreaterThan(0));
            });
        }
    }
}