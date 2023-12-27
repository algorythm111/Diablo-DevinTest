using EM.BusinessLogic.Awards.Validation;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Validation;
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
        private const string BlankPiuDistributionMethod = "Distribution method under the Profit Interest tab can not be blank";
        private const string InvalidEnablePiu = "Please delete PIU’s associated with this plan before unchecking the Enable PIU flag.";
        private const string InvalidRetirementEligibility = "{0} must be +ve integer between 10 to 99.";

        public StockIncentivePlanValidator(IPlanValidationRepository repo)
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
            RuleFor(x => x).Must(x => repo.ValidatePiuDistributionMethod(x)).WithMessage(BlankPiuDistributionMethod);
            RuleFor(x => x).Must(x => repo.ValidateEnablePiuFlag(x.Id, x.EnablePiu)).WithMessage(InvalidEnablePiu);
            RuleFor(x => x.RetirementEligibility.ServiceYears).Must(x => x == null || (x >= 10 && x <= 99))
                .Must(x => x == null || BeNonDecimal(x)).WithMessage(string.Format(InvalidRetirementEligibility, "Service Years"));
            RuleFor(x => x.RetirementEligibility.RetirementAge).Must(x => x == null || (x >= 10 && x <= 99))
                .Must(x => x == null || BeNonDecimal(x)).WithMessage(string.Format(InvalidRetirementEligibility,"Retirement Age"));
            RuleFor(x => x.ReleaseTerm).SetValidator(new ReleaseTermValidator());

            RuleForEach(x => x.ReserveSharesParameters).SetValidator(new ReserveSharesParameterValidator());
            RuleForEach(x => x.ReserveShares).SetValidator(new ReserveSharesValidator());
            RuleForEach(x => x.GrantNamingRules).SetValidator(new GrantNamingRuleValidator());
            RuleForEach(x => x.PlanProvisions).SetValidator(new PlanProvisionValidator());
            RuleForEach(x => x.FairMarketValueDefinitions).SetValidator(new FairMarketValueDefinitionValidator());
            RuleForEach(x => x.RoundingRuleDefinitions).SetValidator(new RoundingRuleDefinitionValidator());
            RuleForEach(x => x.TaxPaymentConfigurations).SetValidator(new TaxPaymentConfigurationValidator());
            RuleForEach(x => x.DividendEquivalentConfigurations).SetValidator(new DividendEquivalentConfigurationValidator());
            RuleForEach(x => x.TerminationConfigurations).SetValidator(new AwardTerminationConfigurationValidator());
            RuleForEach(x => x.ExercisePaymentShareElections).SetValidator(new ExercisePaymentShareElectionConfigurationValidator());

            // duplicate checks
            var rsComparer = new ReserveShareComparer();
            var rspComparer = new ReserveShareParameterComparer();
            RuleForEach(x => x.ReserveShares).Must((model, submodel) => model.ReserveShares.Count(xsub => rsComparer.Equals(xsub, submodel)) == 1);
            RuleForEach(x => x.ReserveSharesParameters).Must((model, submodel) => model.ReserveSharesParameters.Count(xsub => rspComparer.Equals(xsub, submodel)) == 1);
        }

        private bool BeNonDecimal(int? value)
        {
            return value.HasValue && value.Value % 1 == 0;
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
