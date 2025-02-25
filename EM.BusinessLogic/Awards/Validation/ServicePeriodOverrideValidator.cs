using EM.BusinessLogic.Awards.Overrides;
using FluentValidation;

namespace EM.BusinessLogic.Awards.Validation
{
    public class ServicePeriodOverrideValidator : AbstractValidator<ServicePeriodOverride>
    {
        public ServicePeriodOverrideValidator()
        {
            Include(new BaseOverrideValidator());

            RuleFor(x => x.MetricNumber)
            .Must(x => x == null || (x >= 0 && x <= 99)) // Allow null or validate if within the range
            .WithMessage("Metric Number must be between 0 and 99 if provided.");

        }
    }
}
