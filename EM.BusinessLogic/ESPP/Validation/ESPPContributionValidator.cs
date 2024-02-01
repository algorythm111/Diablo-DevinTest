using System;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.ESPP.Validation
{
    public class ESPPContributionValidator : AbstractValidator<ESPPContribution>
    {
        public ESPPContributionValidator(IESPPValidationRepository validationRepository, int companyId)
        {

            bool isMultiCurrencyEnabled = validationRepository.IsMultiCurrencyEnabled(companyId);

            RuleFor(x => x.Amount).GreaterThanOrEqualTo(0);
            RuleFor(x => x.EquityHolder.Id).NotEmpty();
            RuleFor(x => x.ContributionDate).NotEmpty();
            RuleFor(x => x.PurchasePeriodId).NotNull();
            RuleFor(x => x)
                .Must(
                    x =>
                        IsContributionDateWithinPurchasePeriod(x.ContributionDate, x.PurchasePeriodId,
                            validationRepository))
                .When(x => x.PurchasePeriodId != 0).WithMessage("The Contribution Date does not fall within an applicable Purchase Period for the Participant.");
            RuleFor(x => x)
                .Must(x => !HasContributionBeenUsedToPurchase(x.PurchasePeriodId, x.EquityHolder.Id, validationRepository))
                .When(x => x.PurchasePeriodId != 0 && x.EquityHolder.Id != 0 && x.Id != 0)
                .WithMessage("Cannot modify a contribution that has already been used in a purchase.");
            RuleFor(x => x)
                .Must(x => !IsContributiongreaterthanSingleContributionLimit(x.Amount, x.PurchasePeriodId, validationRepository))
                .When(x => x.PurchasePeriodId != 0 && x.Amount > 0)
                .WithMessage("Amount Cannot be greater than Single Cash Contribution Limit set in OP/Plan");
            RuleFor(x => x.ContributionAmountInput).GreaterThanOrEqualTo(0).When(x => isMultiCurrencyEnabled);
            RuleFor(x => x.CurrencyExchangeRate).GreaterThanOrEqualTo(0).When(x => isMultiCurrencyEnabled);
            RuleFor(x => x)
                .Must((x) => Math.Abs(x.Amount - (x.ContributionAmountInput * x.CurrencyExchangeRate)) < 0.01M)
                .When((x) => isMultiCurrencyEnabled)
                .WithMessage("Contribution Amount must be the multiple of Contribution Amount Input and Currency Exchange Rate");
            RuleFor(x => x.ContributionCurrency)
                .NotEmpty()
                .When(x => isMultiCurrencyEnabled);

        }

        [Trace]
        private bool HasContributionBeenUsedToPurchase(int purchasePeriodId, int equityHolderId, IESPPValidationRepository validationRepository)
        {
            return validationRepository.HasContributionBeenUsedToPurchase(purchasePeriodId, equityHolderId);
        }

        [Trace]
        private bool IsContributionDateWithinPurchasePeriod(DateTime contributionDate, int purchasePeriodId, IESPPValidationRepository validationRepo)
        {
            return validationRepo.IsContributionDateWithinPurchasePeriod(contributionDate, purchasePeriodId);
        }

        [Trace]
        private bool IsContributiongreaterthanSingleContributionLimit(decimal contributionAmount, int purchasePeriodId, IESPPValidationRepository validationRepo)
        {
            return validationRepo.IsContributiongreaterthanSingleContributionLimit(contributionAmount, purchasePeriodId);
        }
    }
}
