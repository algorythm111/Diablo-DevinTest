using EM.BusinessLogic.Awards.Helpers;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;
using Datadog.Trace.Annotations;
using System;
using EM.BusinessLogic.Awards.Enums;
using System.Linq;
using EM.BusinessLogic.Awards.Overrides;
using System.Collections.Generic;

namespace EM.BusinessLogic.Awards.Validation
{
    public class RestrictedAwardValidator<T> : BaseAwardValidator<T> where T : RestrictedAward
    {
        public RestrictedAwardValidator(IAwardValidationRepository repo) : base(repo)
        {
            RuleFor(x => x.SharesGranted).GreaterThan(0);
            RuleFor(x => x.SharesGranted).LessThanOrEqualTo(999999999999);
            RuleFor(x => x.MarketPriceAtAward).GreaterThan(0).When(x => x.AwardType != AwardType.PIU);
            RuleFor(x => x.MarketPriceAtAward).LessThan(999999);

            RuleFor(x => x)
                .Must(x => ReleaseDateValidation(x.ReleaseDate, x.VestingStartDate))
                .When(x => x.AwardType.IsUnitType())
                .WithMessage("Release Date cannot be earlier than Vesting Start Date");

            RuleFor(x => x.FairValueOverrides).Must(HaveUniqueFairValueOverrides).WithMessage(DuplicateOverride);
            RuleForEach(x => x.FairValueOverrides).SetValidator(x => new AwardFairValueOverrideValidator(x.VestingSchedules.Last().VestingSegments, IsPerformanceHybridEnabled(x.CompanyId)));
        }

        [Trace]
        private bool ReleaseDateValidation(DateTime? releaseDate, DateTime vestingStart)
        {   
            if (releaseDate.HasValue)
            {
                if (releaseDate.Value < vestingStart) return false;
            }
            return true;
        }

        [Trace]
        private bool HaveUniqueFairValueOverrides(List<AwardFairValueOverride> servicePeriodOverrides)
        {
            if (servicePeriodOverrides == null || !servicePeriodOverrides.Any())
                return true;

            bool hasDuplicateRecords = servicePeriodOverrides
                .GroupBy(o => new
                {
                    o.AsOfDate,
                    o.TrancheDate,
                    PerformanceCycleId = o.PerformanceCycle?.Id,
                    PerformanceMetricId = o.PerformanceMetric?.Id
                })
                .Any(g => g.Count() > 1);

            return !hasDuplicateRecords;
        }
    }
}
