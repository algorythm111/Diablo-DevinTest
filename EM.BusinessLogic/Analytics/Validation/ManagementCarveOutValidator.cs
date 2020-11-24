using EM.BusinessLogic.Analytics;
using EM.BusinessLogic.Analytics.Enums;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;
using NewRelic.Api.Agent;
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
                .WithMessage("Ending value on the row prior cannot be greater than the starting value on the next row");
            RuleFor(x => x.Details).Empty().When(IsFixedCarveOutBasis);
            RuleForEach(x => x.Details).SetValidator(x => new ManagementCarveOutDetailValidator(x));
        }

        [Trace]
        private bool IsMonotonicallyIncreasing(IList<ManagementCarveOutDetail> x)
        {
            return x.Zip(x.Skip(1), (a, b) => new { a, b }).All(p => p.a.EndValue < p.b.StartValue);
        }

        [Trace]
        private bool IsFixedCarveOutBasis(ManagementCarveOut x)
        {
            return x.CarveOutBasis == CarveOutBasis.FixedAmount ||
                x.CarveOutBasis == CarveOutBasis.FixedRate;
        }
    }
}
