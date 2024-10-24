using EM.BusinessLogic.Analytics;
using EM.BusinessLogic.Analytics.Enums;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;
using Datadog.Trace.Annotations;
using System.Collections.Generic;
using System.Linq;

namespace EM.BusinessLogic.Awards.Validation
{
    public class ManagementCarveOutValidator : AbstractValidator<ManagementCarveOut>
    {
        public ManagementCarveOutValidator(IAnalyticsValidationRepository repo)
        {
            RuleFor(x => x.CarveOutName).Length(1, 60)/*.Matches(@"^[0-9a-zA-Z ]+$")*/;
            RuleFor(x => x).Must(repo.IsUniqueCarveOutName)
                .WithMessage("A management carve-out already exists with this name. Please rename or modify the existing management carve-out.");

            RuleFor(x => x.IssueDate).NotEmpty();
            RuleFor(x => x.TotalAllocated).InclusiveBetween(0, 100);

            RuleFor(x => x.RateOrAmount).LessThanOrEqualTo(100).When(x => x.CarveOutBasis == CarveOutBasis.FixedRate);
            RuleFor(x => x.RateOrAmount).Empty().When(x => !IsFixedCarveOutBasis(x));
            RuleFor(x => x.RateOrAmount).GreaterThan(0).When(IsFixedCarveOutBasis);

            RuleFor(x => x.Details).Must(IsMonotonicallyIncreasing)
                .WithMessage("Start/End values must be arranged from lower to higher without gaps or overlaps.");
            RuleFor(x => x.Details).Empty().When(IsFixedCarveOutBasis);
            RuleFor(x => x.Details).NotEmpty().When(x => !IsFixedCarveOutBasis(x));

            RuleForEach(x => x.Details).SetValidator(x => new ManagementCarveOutDetailValidator(x));
        }

        [Trace]
        private bool IsMonotonicallyIncreasing(IList<ManagementCarveOutDetail> x)
        {
            return x.Zip(x.Skip(1), (a, b) => new { a, b })
                .All(p => p.a.EndValue < p.b.StartValue && p.b.StartValue - p.a.EndValue <= 1);
        }

        [Trace]
        private bool IsFixedCarveOutBasis(ManagementCarveOut x)
        {
            return x.CarveOutBasis == CarveOutBasis.FixedAmount ||
                x.CarveOutBasis == CarveOutBasis.FixedRate;
        }
    }
}
