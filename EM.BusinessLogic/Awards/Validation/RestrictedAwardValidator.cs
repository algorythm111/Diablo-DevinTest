using EM.BusinessLogic.Awards.Helpers;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;
using NewRelic.Api.Agent;
using System;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Features.Enums;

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

            RuleForEach(x => x.FairValueOverrides)
                .SetValidator((award, fvo) => new AwardFairValueOverrideValidator(repo.IsFeatureEnabled(FeatureCode.FAS_IFRS_EXPENSE_REWRITE, award.CompanyId)));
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
    }
}
