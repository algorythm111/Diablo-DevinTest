using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;
using Datadog.Trace.Annotations;
using System;
using System.Linq;

namespace EM.BusinessLogic.Awards.Validation
{
    public class StockOptionValidator<T> : BaseAwardValidator<T> where T : StockOption
    {
        public StockOptionValidator(IAwardValidationRepository repo) : base(repo)
        {
            RuleFor(x => x.SharesGranted).GreaterThan(0).When(x => x.Id == 0);
            RuleFor(x => x.SharesGranted).LessThanOrEqualTo(999999999999);
            RuleFor(x => x.OptionExpirationDate).NotEmpty().When(x => x.Id == 0 && x.GrantIdModified > 0); // specific for cancel/replace
            RuleFor(x => x.GrantPrice).NotEmpty().WithMessage("Grant price must be greater than zero");
            RuleFor(x => x.GrantPrice).LessThanOrEqualTo(999999);
            RuleForEach(x => x.FairValueOverrides)
                .SetValidator(x => new OptionFairValueOverrideValidator(x.VestingSchedules.Last().VestingSegments, IsPerformanceHybridEnabled(x.CompanyId)));

            When(x => HasGrantPriceInput(repo, x), () =>
            {
                RuleFor(x => x.GrantPriceInput)
                    .NotNull()
                    .SetValidator(x => new GrantPriceInputValidator(x.CompanyId, repo));
                RuleFor(x => x.GrantPrice)
                   .Must((e, x) => Math.Abs(x - (e.GrantPriceInput.Value * e.GrantPriceInput.ExchangeRate)) < 0.001M)
                   .Unless(x => x.GrantPriceInput == null)
                   .WithMessage("Grant Price should be the multiple of Grant Price Input & Exchange Rate");
            });

        }

        [Trace]
        private bool HasGrantPriceInput(IAwardValidationRepository repo, StockOption stockOption)
        {
            return stockOption.AwardType != AwardType.CSAR
                && stockOption.AwardType != AwardType.SSAR
                && repo.IsMulticurrencyEnabled(stockOption.CompanyId)
                && repo.HasSecurityCurrency(stockOption.CompanyId, stockOption.PlanId);
        }
    }
}
