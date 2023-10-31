using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Securities.Enums;
using FluentValidation;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.BusinessLogic.Securities.Validation
{
    public class SecurityValidator : AbstractValidator<Security>
    {
        public SecurityValidator(IFeatureRepository featureRepository, ICompanyRepository companyRepository)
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
            RuleFor(x => x.SecurityName.Length)
                .LessThanOrEqualTo(50)
                .Unless(x => string.IsNullOrEmpty(x.SecurityName))
                .WithMessage("Security Name cannot be more than 50 characters long.");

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


            RuleFor(x => x.StockExchangeCurrency).
                NotEmpty().When(x => ValidateSecurityCurrency(featureRepository, x.CompanyId, companyRepository))
                .WithMessage("Currency is required when Multicurrency is enabled.");

            RuleFor(x => x.StockExchangeCurrency)
                .Must((modal, curr)=> ValidateSecurityCurrencyInCompanycurrency(companyRepository, modal.CompanyId,curr))
                .When(x => ValidateSecurityCurrency(featureRepository, x.CompanyId, companyRepository))
                .WithMessage("Currency is not in the list of company currency.");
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
        private bool ValidateSecurityCurrency(IFeatureRepository featureRepository, int companyId, ICompanyRepository companyRepository)
        {
            var currencySettings = companyRepository.GetBasicCompanyById(companyId).CurrencySettings;
            return featureRepository.IsFeatureEnabled(Features.Enums.FeatureCode.EnableForeignExchangeRate, companyId).Enabled
                && currencySettings.AllowMultiCurrency
                && currencySettings.Currencies.Count > 0;
        }

        [Trace]
        private bool ValidateSecurityCurrencyInCompanycurrency(ICompanyRepository companyRepository, int companyId, string value)
        {
           return companyRepository.GetBasicCompanyById(companyId).CurrencySettings.Currencies.Any(curr => curr.IsoSymbol == value);
        }
    }
}
