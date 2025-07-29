using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Securities.Enums;
using FluentValidation;
using Datadog.Trace.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.BusinessLogic.Securities.Validation
{
    public class SecurityValidator : AbstractValidator<Security>
    {
        public SecurityValidator(ICompanyRepository companyRepository)
        {
            RuleFor(x => x.OriginalPrice).NotEmpty();
            RuleFor(x => x.GeneralBasis).NotNull();
            RuleFor(x => x)
                .Must(x => !string.IsNullOrEmpty(x.SecurityName) || !string.IsNullOrEmpty(x.TickerSymbol))
                .WithMessage("Ticker symbol or Security Name is required.");
            RuleFor(x => x.ConversionSecurityId).NotEmpty().When(x => x.SecurityType == SecurityType.ConvertibleDebt);
            RuleFor(x => x.PrinicipalSum).NotEmpty().GreaterThan(0).When(x => x.SecurityType == SecurityType.ConvertibleDebt);
            RuleFor(x => x.InterestRate).NotEmpty().GreaterThan(0).When(x => x.SecurityType == SecurityType.ConvertibleDebt);
            RuleFor(x => x.TermMonths).NotEmpty().GreaterThan(0).When(x => x.SecurityType == SecurityType.ConvertibleDebt);
            RuleForEach(x => x.AuthorizedShares).SetValidator(new AuthorizedSharesValidator());
            RuleForEach(x => x.StockSplits).SetValidator(new StockSplitValidator());
            RuleForEach(x => x.MarketPrices).SetValidator(new MarketPriceValidator());
            RuleFor(x => x.MarketPrices).Must(HaveNoDuplicateDates);
            RuleFor(x => x.SecurityName).MaximumLength(50);
            RuleFor(x => x.Series).MaximumLength(1);
            RuleFor(x => x.CertificatePrefix).MaximumLength(5);
            RuleFor(x => x.TickerSymbol).MaximumLength(20);

            Unless(x => string.IsNullOrEmpty(x.ISIN), () =>
            {
                RuleFor(x => x.ISIN).Isin();
                RuleFor(x => x.TickerSymbol).NotEmpty();
            });

            RuleFor(x => x.VotingMultiple).InclusiveBetween(0, 1000).When(x => x.VotingMultiple != null);
            RuleFor(x => x.Seniority).LessThanOrEqualTo(50);
            RuleFor(x => x.ParticipationCapBasis).NotEmpty().When(x => x.ParticipationCap);
            RuleFor(x => x.ParticipationCapMultiple).InclusiveBetween(0, 10000)
                .When(x => x.ParticipationCap && x.ParticipationCapBasis == ParticipationCapBasis.PercentageOfOriginalPrice);

            RuleFor(x => x.LiquidationRightsPreference).Empty().Unless(x => x.LiquidationPreference);
            RuleFor(x => x.LiquidationRightsPreference).NotEmpty().When(x => x.LiquidationPreference);

            RuleFor(x => x.LiquidationPrefPricePerShare).Empty()
                .When(x => !x.LiquidationPreference || x.LiquidationRightsPreference != LiquidationRightsPreference.FixedPricePerShare);
            RuleFor(x => x.LiquidationPrefPricePerShare).NotEmpty().When(
                x => x.LiquidationPreference && x.LiquidationRightsPreference == LiquidationRightsPreference.FixedPricePerShare);

            RuleFor(x => x.RedemptionOriginalIssuePercent).Empty().Unless(x => x.RedemptionRights);
            RuleFor(x => x.RedemptionOriginalIssuePercent).InclusiveBetween(0, 100).When(x => x.RedemptionRights);

            RuleFor(x => x.DividendRate).InclusiveBetween(0, 100).When(x => x.DividendRate != null);

            RuleFor(x => x.LiquidationRightsSchedules).Must(HaveNoGapsOrOverlaps);
            RuleFor(x => x.RedemptionRightsSchedules).Must(HaveNoGapsOrOverlaps);
            RuleFor(x => x.DividendRightsSchedules).Must(HaveNoGapsOrOverlaps);

            RuleForEach(x => x.LiquidationRightsSchedules).SetValidator(new SecurityScheduleValidator());
            RuleForEach(x => x.RedemptionRightsSchedules).SetValidator(new SecurityScheduleValidator());
            RuleForEach(x => x.DividendRightsSchedules).SetValidator(new SecurityScheduleValidator());

            RuleFor(x => x.LiquidationRightsSchedules).NotEmpty()
                .When(x => x.LiquidationPreference && x.LiquidationRightsPreference != LiquidationRightsPreference.FixedPricePerShare);
            RuleFor(x => x.LiquidationRightsSchedules).Empty().Unless(x => x.LiquidationPreference)
                .Unless(x => x.LiquidationRightsPreference == LiquidationRightsPreference.FixedPricePerShare);

            RuleFor(x => x.RedemptionRightsSchedules).Empty().Unless(x => x.RedemptionRights);
            RuleFor(x => x.RedemptionRightsSchedules).NotEmpty().When(x => x.RedemptionRights);

            RuleFor(x => x.DividendRightsSchedules).Empty().Unless(x => x.DividendRights);
            RuleFor(x => x.DividendRightsSchedules).NotEmpty().When(x => x.DividendRights);

            When(x => companyRepository.IsMulticurrencyEnabled(x.CompanyId), () =>
            {
                RuleFor(x => x.StockExchangeCurrency).NotEmpty()
                .WithMessage("Currency is required when Multicurrency is enabled.");

                RuleFor(x => x.StockExchangeCurrency)
                .Must((model, isoSymbol) => companyRepository.IsCompanyCurrency(model.CompanyId, isoSymbol))
                .WithMessage("Currency is not in the list of company currency.");
            });
        }

        [Trace]
        private bool HaveNoGapsOrOverlaps(IList<SecuritySchedule> x)
        {
            return x.Zip(x.Skip(1), (a, b) => new { a, b })
                .All(p =>
                {
                    return p.a.ExpirationDate.HasValue
                        && p.a.ExpirationDate < p.b.StartDate
                        && p.b.StartDate.Date - p.a.ExpirationDate.Value.Date == TimeSpan.FromDays(1);
                });
        }

        [Trace]
        private bool HaveNoDuplicateDates(List<MarketPrice> prices)
        {
            return prices.GroupBy(p => p.PriceDate.Date).All(g => g.Count() == 1);
        }
    }
}
