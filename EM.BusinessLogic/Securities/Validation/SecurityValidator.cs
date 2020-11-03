using EM.BusinessLogic.Securities.Enums;
using FluentValidation;

namespace EM.BusinessLogic.Securities.Validation
{
    public class SecurityValidator : AbstractValidator<Security>
    {
        public SecurityValidator()
        {
            RuleFor(x => x.OriginalPrice).NotEmpty();
            RuleFor(x => x.GeneralBasis).NotNull();
            RuleFor(x => x.TickerSymbol)
                .NotEmpty()
                .When(x => string.IsNullOrEmpty(x.SecurityName))
                .WithMessage("Ticker symbol or Security Name is required.");
            RuleFor(x => x.ConversionSecurityId).NotEmpty().When(x => x.SecurityType == SecurityType.ConvertibleDebt);
            RuleFor(x => x.PrinicipalSum).NotEmpty().GreaterThan(0).When(x => x.SecurityType == SecurityType.ConvertibleDebt);
            RuleFor(x => x.InterestRate).NotEmpty().GreaterThan(0).When(x => x.SecurityType == SecurityType.ConvertibleDebt);
            RuleFor(x => x.TermMonths).NotEmpty().GreaterThan(0).When(x => x.SecurityType == SecurityType.ConvertibleDebt);
            RuleFor(x => x.AuthorizedShares).SetCollectionValidator(new AuthorizedSharesValidator());
            RuleFor(x => x.StockSplits).SetCollectionValidator(new StockSplitValidator());
            RuleFor(x => x.SecurityName.Length)
                .NotEmpty()
                .When(x => string.IsNullOrEmpty(x.TickerSymbol))
                .GreaterThan(0).LessThanOrEqualTo(50).WithMessage("Security Name cannot be empty or more than 50 characters long.");

            RuleFor(x => x.VotingMultiple).InclusiveBetween(0, 1000).When(x => x.VotingMultiple != null);
            RuleFor(x => x.Seniority).LessThanOrEqualTo(50);
            RuleFor(x => x.ParticipationCapBasis).NotEmpty().When(x => x.ParticipationCap);
            RuleFor(x => x.ParticipationCapMultiple).InclusiveBetween(0, 10000)
                .When(x => x.ParticipationCap && x.ParticipationCapBasis == ParticipationCapBasis.PercentageOfOriginalPrice);

            RuleFor(x => x.DividendRate).InclusiveBetween(0, 100).When(x => x.DividendRate != null);

            RuleForEach(x => x.LiquidationRightsSchedules).SetValidator(new SecurityScheduleValidator());
            RuleForEach(x => x.RedemptionRightsSchedules).SetValidator(new SecurityScheduleValidator());
            RuleForEach(x => x.DividendRightsSchedules).SetValidator(new SecurityScheduleValidator());
        }
    }
}
