using EM.BusinessLogic.Awards.Validation;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Taxes.Validation;
using FluentValidation;
using NewRelic.Api.Agent;
using System.Collections.Generic;
using System.Linq;

namespace EM.BusinessLogic.Plans.Validation
{
    public class StockIncentivePlanValidator : AbstractValidator<StockIncentivePlan>
    {
        private const string MissingRoundingRule = "Compute shares from salary is selected, but the corresponding rounding rule is missing";
        private const string MissingLookbackYears = "Volatility is set to be computed dynamically, but the lookback period is missing";

        public StockIncentivePlanValidator()
        {
            RuleFor(x => x.PlanName.Length).LessThanOrEqualTo(50);
            RuleFor(x => x.CompanyPlanId).Length(0, 10);
            RuleFor(x => x.VolatilityLookbackYears).NotEmpty().When(x => x.CalculateVolatilityDynamically).WithMessage(MissingLookbackYears);
            RuleFor(x => x.PlanName).NotEmpty();
            RuleFor(x => x.PlanExpirationYears).NotEmpty();
            RuleFor(x => x.GrantNumberLevel).NotNull();
            RuleFor(x => x.GrantNumberPrefixLevel).NotNull();
            RuleFor(x => x.GrantNumberSuffixLevel).NotNull();
            RuleFor(x => x.PlanlevelGrantSuffix.Length).LessThanOrEqualTo(5);
            RuleFor(x => x.PlanLevelGrantPrefix.Length).LessThanOrEqualTo(5);
            RuleFor(x => x.PlanLevelNextGrantNumber).GreaterThanOrEqualTo(0).When(x => x.GrantNumberLevel == GrantNumberLevel.Plan);
            RuleFor(x => x.Security).NotNull();
            RuleFor(x => x.PlanExpirationYears).GreaterThan(0);
            RuleFor(x => x.SharePrecision).GreaterThanOrEqualTo(0).LessThanOrEqualTo(8);
            RuleFor(x => x.AssumedVestingTemplate).NotEmpty().When(x => x.IsProposed);

            RuleFor(x => x.ReleaseTerm).SetValidator(new ReleaseTermValidator());

            RuleFor(x => x.ReserveSharesParameters).SetCollectionValidator(new ReserveSharesParameterValidator());
            RuleFor(x => x.ReserveShares).SetCollectionValidator(new ReserveSharesValidator());
            RuleFor(x => x.GrantNamingRules).SetCollectionValidator(new GrantNamingRuleValidator());
            RuleFor(x => x.PlanProvisions).SetCollectionValidator(new PlanProvisionValidator());
            RuleFor(x => x.FairMarketValueDefinitions).SetCollectionValidator(new FairMarketValueDefinitionValidator());
            RuleFor(x => x.RoundingRuleDefinitions).SetCollectionValidator(new RoundingRuleDefinitionValidator());
            RuleFor(x => x.TaxPaymentConfigurations).SetCollectionValidator(new TaxPaymentConfigurationValidator());
            RuleFor(x => x.DividendEquivalentConfigurations).SetCollectionValidator(new DividendEquivalentConfigurationValidator());
            RuleFor(x => x.TerminationConfigurations).SetCollectionValidator(new AwardTerminationConfigurationValidator());
            RuleFor(x => x.ExercisePaymentShareElections).SetCollectionValidator(new ExercisePaymentShareElectionConfigurationValidator());

            // duplicate checks
            var rsComparer = new ReserveShareComparer();
            var rspComparer = new ReserveShareParameterComparer();
            RuleForEach(x => x.ReserveShares).Must((model, submodel) => model.ReserveShares.Count(xsub => rsComparer.Equals(xsub, submodel)) == 1);
            RuleForEach(x => x.ReserveSharesParameters).Must((model, submodel) => model.ReserveSharesParameters.Count(xsub => rspComparer.Equals(xsub, submodel)) == 1);
        }
    }

    internal class ReserveShareComparer : IEqualityComparer<ReserveShares>
    {
        [Transaction]
        public bool Equals(ReserveShares x, ReserveShares y)
        {
            if (x == null ^ y == null)
                return false;

            if (ReferenceEquals(x, y))
                return true;

            return x.AsOfDate == y.AsOfDate;
        }

        [Transaction]
        public int GetHashCode(ReserveShares obj)
        {
            return obj.AsOfDate.GetHashCode() + 37 * obj.AsOfDate.GetHashCode();
        }
    }

    internal class ReserveShareParameterComparer : IEqualityComparer<ReserveSharesParameter>
    {
        [Transaction]
        public bool Equals(ReserveSharesParameter x, ReserveSharesParameter y)
        {
            if (x == null ^ y == null)
                return false;

            if (ReferenceEquals(x, y))
                return true;

            return x.AsOfDate == y.AsOfDate
                && x.AwardType == y.AwardType;
        }

        [Transaction]
        public int GetHashCode(ReserveSharesParameter obj)
        {
            return obj.AsOfDate.GetHashCode() + 37 * obj.AwardType.GetHashCode();
        }
    }
}
