using System;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Awards.Validation
{
    public class StockOptionValidator<T> : BaseAwardValidator<T> where T : StockOption
    {
        public StockOptionValidator(IAwardValidationRepository repo) : base(repo)
        {
            RuleFor(x => x.SharesGranted).GreaterThan(0).When(x => x.Id == 0);
            RuleFor(x => x.SharesGranted).LessThanOrEqualTo(999999999999);
            RuleFor(x => x.OptionExpirationDate).NotEmpty().When(x => x.Id == 0 && x.GrantIdModified > 0); // specific for cancel/replace
            RuleFor(x => x.GrantPrice).GreaterThan(0).LessThanOrEqualTo(999999);
            RuleForEach(x => x.FairValueOverrides).SetValidator(new OptionFairValueOverrideValidator());

            When(x => HasGrantPriceInput(repo, x), () =>
            {
                RuleFor(x => x.GrantPriceInput)
                    .NotNull()
                    .SetValidator(x => new GrantPriceInputValidator(x.CompanyId, repo));

                RuleFor(x => x.GrantPrice)
                   .Must((e, x) => Math.Abs(x - (e.GrantPriceInput.Value * e.GrantPriceInput.ExchangeRate)) < 0.001M)
                   .Unless(x => x.GrantPriceInput == null || x.GrantPriceInput.Value <= 0 || x.GrantPriceInput.ExchangeRate <= 0)
                   .WithMessage("{PropertyName} should be the multiple of Grant Price Input & Exchange Rate.");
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
