using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;
using NewRelic.Api.Agent;
using System;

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
            RuleForEach(x => x.FairValueOverrides).SetValidator(new OptionFairValueOverrideValidator());

            When(x => HasGrantPriceInput(repo, x), () =>
            {
                RuleFor(x => x.GrantPriceInput)
                    .NotNull()
                    .SetValidator(x => new GrantPriceInputValidator(x.CompanyId, repo));
            });
            RuleFor(x => x.GrantPriceInput)
                .Must((option, grantPriceInput) => ValidateGrantPriceInput(option.GrantPrice,grantPriceInput))
                .When(x => HasGrantPriceInput(repo, x))
                .WithMessage("Grant Price Input must equal Grant Price multiplied by Exchange Rate with corresponding rounding.");
        }
        [Trace]
        private bool ValidateGrantPriceInput(decimal grantPrice,CurrencyInput grantPriceInput)
        {
            decimal exchangeRate = grantPriceInput.ExchangeRate;
            return grantPrice == Math.Round(grantPriceInput.Value * exchangeRate, 4);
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
