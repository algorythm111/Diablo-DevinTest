using System;
using System.Linq;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Taxes;
using EM.BusinessLogic.Taxes.Enums;

namespace EM.Tests.DataGeneration
{
    public class PlanGenerator
    {
        private readonly IPlanRepository _planRepo;
        private readonly IAwardRepository _awardRepo;

        public PlanGenerator(IPlanRepository planRepo, IAwardRepository awardRepo)
        {
            _planRepo = planRepo;
            _awardRepo = awardRepo;
        }

        public StockIncentivePlan GeneratePlan(int companyId, int securityId)
        {
            var plan = new StockIncentivePlan();
            plan.Security = new Security() { Id = securityId };
            plan.SequenceNumber = 42;
            plan.AmortizeExpenseAsOf = ExpenseStartType.GrantDate;
            plan.ApprovedByShareholders = true;
            plan.CalculateVolatilityDynamically = true;
            plan.CompanyPlanId = Randomizer.RandomString(8);
            plan.ComputeFairValueForPerformanceAwardsAsOf = ExpenseStartType.VestingStartDate;
            plan.CurrentReserveShares = 999999999;
            plan.DefaultGrantActionSetup = GrantActionSetup.None;
            plan.EffectiveDate = DateTime.Now.Date.AddYears(-20);
            plan.GrantDateMarketPriceType = GrantDateMarketPriceType.PriorDayMarketPrice;
            plan.GrantLifeModel = GrantLifeModel.MultipleLife;
            plan.GrantNumberLevel = GrantNumberLevel.Plan;
            plan.GrantNumberPrefixLevel = GrantNumberLevel.Plan;
            plan.GrantNumberSuffixLevel = GrantNumberLevel.Plan;
            plan.ParticipateInEarnings = false;
            plan.PlanExpirationYears = 90;
            plan.PlanLevelGrantPrefix = "";
            plan.PlanLevelNextGrantNumber = 50;
            plan.PlanName = "I like turtles";
            plan.PlanlevelGrantSuffix = "";
            plan.PostAdoptionExpenseAllocationNonPerformanceAwards = ExpenseAllocation.StraightLine;
            plan.PostAdoptionExpenseAllocationPerformanceAwards = ExpenseAllocation.Graded;
            plan.PreAdoptionExpenseAllocation = ExpenseAllocation.Graded;
            plan.PricingModel = PricingModel.FASBMinimumValueModel;
            plan.ReleaseTerm.ReleaseDate = DateTime.Now.Date.AddYears(1);
            plan.ReleaseTerm.ReleaseTermType = ReleaseTermType.Years;
            plan.ReleaseTerm.ReleaseYears = 5;
            plan.StraightLineExpensingMethod = StraightLineExpensingMethod.GreaterOfPureOrModifiedSL;
            plan.TerminationAccelerationYears = 10;
            plan.TerminationShouldAccelerateVesting = false;
            plan.UseDividendsInPricing = false;
            plan.UseSalePriceToCalcTaxableCompForSellAll = true;
            plan.UseSalePriceToCalcTaxableCompForSellToCover = false;
            plan.VolatilityLookbackYears = 5;
            plan.WhenToApplyDefaultRSTaxPaymentMethod = RSTaxPaymentMethodTiming.TimeOfTax;
            plan.Id = 0;
            plan.CompanyId = companyId;

            var deu = new DividendEquivalentConfiguration
            {
                AwardType = AwardType.NQSO,
                DividendEquivalentType = DividendEquivalentType.Cash,
                DividendEquivalentVestingMethod = DividendEquivalentVestingMethod.RemainingSchedule
            };
            plan.DividendEquivalentConfigurations.Add(deu);

            var namingRule = new GrantNamingRule
            {
                AwardType = AwardType.ISO,
                NextNumber = 5,
                Prefix = "foo"
            };
            plan.GrantNamingRules.Add(namingRule);

            plan.ReserveShares.Add(new ReserveShares {AsOfDate = DateTime.Now.Date.AddYears(-20), Shares = 999999999});

            var election = new ExercisePaymentShareElectionConfiguration {AwardType = AwardType.ISO};
            election.AllowedGrantPaymentMethods.Add(AwardPaymentMethod.CashCheck);
            election.AllowedGrantPaymentMethods.Add(AwardPaymentMethod.FromAccount);
            election.AllowedTaxPaymentMethods.Add(TaxPaymentMethod.Loan);
            election.AllowedShareElectionMethods.Add(ShareElectionMethod.SellRemaining);
            plan.ExercisePaymentShareElections.Add(election);

            var fmv = new FairMarketValueDefinition
            {
                Basis = FMVBasis.Average,
                ExchangeClosedRule = ExchangeClosedRule.FirstBusinessDayPrior,
                PriceDay = PriceDay.TransactionDay,
                FairMarketValueType =
                {
                    FairMarketValueCategory = FairMarketValueCategory.Options,
                    ValueType = "Grant Price"
                }
            };
            plan.FairMarketValueDefinitions.Add(fmv);

            var prov = new PlanProvision
            {
                AllowEarlyExercise = true,
                ExpirationDays = 5,
                ExpirationMonths = 3,
                ExpirationYears = 2,
                AwardType = AwardType.PNQ,
                RequireExerciseApproval = true
            };
            plan.PlanProvisions.Add(prov);

            var rsp = new ReserveSharesParameter();
            rsp.ApplyMaximumPerformanceFactor = true;
            rsp.AsOfDate = new DateTime(2017, 1, 1);
            rsp.AwardType = AwardType.RSP;
            rsp.RoundingRule = RoundingRule.Standard54;
            rsp.ReturnPerformanceCancellations = true;
            rsp.ReserveFactor = 50;
            plan.ReserveSharesParameters.Add(rsp);

            var rounding = new RoundingRuleDefinition();
            rounding.RoundingCategory = RoundingCategory.ShareCalculation;
            rounding.RoundingResidualTreatment = RoundingResidualTreatment.Ignore;
            rounding.RoundingRule = RoundingRule.Standard54;
            rounding.RoundingPurpose = "Performance - Cancelled Shares";
            plan.RoundingRuleDefinitions.Add(rounding);

            var tax = new TaxPaymentConfiguration();
            tax.TaxEvent = "RSA, PSS, RSP 83(b) Election";
            tax.AwardType = AwardType.RSA;
            tax.CloseElectionDaysBeforeTaxEvent = 5;
            tax.OpenElectionDaysBeforeTaxEvent = 10;
            tax.DefaultTaxPaymentMethod = TaxPaymentMethod.CashCheck;
            tax.DefaultTaxPaymentMethodDuringBlackout = TaxPaymentMethod.CashCheck;
            tax.ParticipantTaxPaymentElectionPermitted = true;
            tax.TaxPaymentElectionChoices.Add(TaxPaymentMethod.CashCheck);
            tax.TaxPaymentElectionChoices.Add(TaxPaymentMethod.Loan);
            plan.TaxPaymentConfigurations.Add(tax);

            var term = new AwardTerminationConfiguration();
            term.AwardType = AwardType.NQSO;
            var termConfig = new TerminationConfiguration();
            termConfig.TerminationAction = TerminationAction.Accelerate;
            termConfig.TerminationExercisePeriod = TerminationExercisePeriod.Days;
            termConfig.TerminationExercisePeriodUnits = 3;
            termConfig.TerminationType = TerminationType.Involuntary;
            term.TerminationConfigurations.Add(termConfig);
            plan.TerminationConfigurations.Add(term);

            var result = _planRepo.CreatePlan(_awardRepo, plan, companyId, 0);
            plan.Id = result.CreatedPlanId;
            return plan;
        }

        public void CleanupGeneratedData(int planId, int companyId)
        {
            _planRepo.DeletePlan(planId, companyId, 0);
        }

    }
}
