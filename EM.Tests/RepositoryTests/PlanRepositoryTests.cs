using System;
using System.Linq;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Taxes;
using EM.BusinessLogic.Taxes.Enums;
using EM.Tests.Helpers;
using Xunit;
using GrantActionSetup = EM.BusinessLogic.Plans.Enums.GrantActionSetup;

namespace EM.Tests.RepositoryTests
{
    public class PlanRepositoryTests : BaseTest
    {
        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPlanListTest()
        {
            int companyId = 106371; // abcc

            var plans = PlanRepository.GetPlans(companyId);

            // if staged changes, this test will break
            Assert.Equal(true, plans.Any(x=>x.PlanName == "RSA Reg"));
            Assert.Equal(true, plans.Any(x => x.PlanName == "RSA - Exp. at Vest"));
            Assert.Equal(true, plans.Any(x => x.PlanName == "Employee Plan"));
            Assert.Equal(true, plans.Any(x => x.PlanName == "RSU"));
            Assert.Equal(true, plans.Any(x => x.PlanName == "PSU 2015"));
            Assert.Equal(true, plans.Any(x => x.PlanName == "Ax - Kelly"));

        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPlanTest()
        {
            int companyId = 106371; // abcc sample
            int planId = 72664; // RSA Reg

            var plan = PlanRepository.GetPlan(planId, companyId);
            Assert.NotNull(plan);

            Assert.Equal("", plan.CompanyPlanId);
            Assert.Equal(PricingModel.BlackScholesModel, plan.PricingModel);
            Assert.Equal(GrantNumberLevel.Plan, plan.GrantNumberLevel);
            Assert.Equal(GrantNumberLevel.OptionType, plan.GrantNumberPrefixLevel);
            Assert.Equal(GrantNumberLevel.OptionType, plan.GrantNumberSuffixLevel);
            Assert.Equal(GrantLifeModel.SingleLife,plan.GrantLifeModel);
            Assert.Equal(ExpenseAllocation.StraightLine,plan.PreAdoptionExpenseAllocation);
            Assert.Equal(ExpenseAllocation.StraightLine, plan.PostAdoptionExpenseAllocationNonPerformanceAwards);
            Assert.Equal(ExpenseAllocation.StraightLine, plan.PostAdoptionExpenseAllocationPerformanceAwards);
            Assert.Equal(false,plan.UseDividendsInPricing);
            Assert.Equal(true,plan.ParticipateInEarnings);
            Assert.Equal(GrantActionSetup.None,plan.DefaultGrantActionSetup);
            Assert.Equal(false,plan.CalculateVolatilityDynamically);
            Assert.Equal(ReleaseTermType.OnTermination,plan.ReleaseTerm.ReleaseTermType);
            Assert.Equal(false,plan.UseSalePriceToCalcTaxableCompForSellAll);
            Assert.Equal(false, plan.UseSalePriceToCalcTaxableCompForSellToCover);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPlanGrantNamingRulesTest()
        {
            int companyId = 153774; // QA-Diablo Unit Test Only
            int planId = 75252; // General Test Plan

            var rules = PlanRepository.GetPlanOptionGrantNamingRules(planId, companyId);
            Assert.NotEmpty(rules);
            Assert.Equal(true,rules.Any(x=>x.AwardType == AwardType.ISO));
            Assert.Equal(true, rules.Any(x => x.AwardType == AwardType.PNQ));
            Assert.Equal(true, rules.Any(x => x.AwardType == AwardType.SSAR));
            Assert.Equal(true, rules.Any(x => x.AwardType == AwardType.CSAR));
            Assert.Equal(true, rules.Any(x => x.AwardType == AwardType.NQSO));

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPlanProvisionsTest()
        {
            int companyId = 153774; // QA-Diablo Unit Test Only
            int planId = 75252; // General Test Plan

            var provisions = PlanRepository.GetPlanProvisions(planId, companyId);
            Assert.NotEmpty(provisions);
            Assert.Equal(true, provisions.Any(x => x.AwardType == AwardType.ISO));
            Assert.Equal(true, provisions.Any(x => x.AwardType == AwardType.PNQ));
            Assert.Equal(true, provisions.Any(x => x.AwardType == AwardType.SSAR));
            Assert.Equal(true, provisions.Any(x => x.AwardType == AwardType.CSAR));
            Assert.Equal(true, provisions.Any(x => x.AwardType == AwardType.NQSO));
            Assert.Equal(true, provisions.FirstOrDefault(x=>x.AwardType == AwardType.NQSO).RequireExerciseApproval);
            Assert.Equal(true, provisions.FirstOrDefault(x => x.AwardType == AwardType.ISO).AllowEarlyExercise);
            Assert.Equal(false, provisions.FirstOrDefault(x => x.AwardType == AwardType.NQSO).AllowEarlyExercise);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetFairMarketValueDefinitionsTest()
        {
            int companyId = 106371; // abcc sample
            int planId = 72664; // RSA Reg

            var defs = PlanRepository.GetFairMarketValueDefinitions(planId, companyId);
            Assert.NotEmpty(defs);
            //Assert.Equal(10,defs.Count);
            Assert.Equal(true, defs.Any(x => x.FairMarketValueType.FairMarketValueCategory == FairMarketValueCategory.Options));
            Assert.Equal(true, defs.Any(x => x.FairMarketValueType.FairMarketValueCategory == FairMarketValueCategory.RestrictedStock));
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetRoundingRuleDefinitionsTest()
        {
            int companyId = 106371; // abcc sample
            int planId = 72664; // RSA Reg

            var defs = PlanRepository.GetRoundingRuleDefinitions(companyId, planId);
            Assert.NotEmpty(defs);
            //Assert.Equal(13,defs.Count);
            Assert.Equal(true, defs.Any(x => x.RoundingPurpose == "Vesting"));
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPlanTaxPaymentConfigurationsTest()
        {
            //int companyId = 100943; // abc sample
            //int planId = 71224; // 2012 equity incentive plan
            int companyId = 106371; // abcc sample
            int planId = 72664; // rsa reg

            var defs = PlanRepository.GetPlanTaxPaymentConfigurations(planId, companyId);
            Assert.NotEmpty(defs);
            Assert.Equal(16,defs.Count);
            Assert.Equal(true, defs.Any(x => x.TaxEvent == "Cash Payout Performance Based" && x.AwardType == AwardType.CPSU));
            Assert.Equal(true, defs.Any(x => x.TaxEvent == "Cash Payout Time Based" && x.AwardType == AwardType.CRSU));
            Assert.Equal(true, defs.Any(x => x.TaxEvent == "Normal Vesting w/ Release" && x.AwardType == AwardType.PSS));
            Assert.Equal(true, defs.Any(x => x.TaxEvent == "RSA, PSS, RSP 83(b) Election" && x.AwardType == AwardType.PSS));
            Assert.Equal(true, defs.Any(x => x.TaxEvent == "Deferred Release" && x.AwardType == AwardType.PSU));
            Assert.Equal(true, defs.Any(x => x.TaxEvent == "Normal Vesting w/ Release" && x.AwardType == AwardType.PSU));
            Assert.Equal(true, defs.Any(x => x.TaxEvent == "Vesting w/ Deferral" && x.AwardType == AwardType.PSU));
            Assert.Equal(true, defs.Any(x => x.TaxEvent == "Normal Vesting w/ Release" && x.AwardType == AwardType.RSA));
            Assert.Equal(true, defs.Any(x => x.TaxEvent == "RSA, PSS, RSP 83(b) Election" && x.AwardType == AwardType.RSA));
            Assert.Equal(true, defs.Any(x => x.TaxEvent == "Normal Vesting w/ Release" && x.AwardType == AwardType.RSP));
            Assert.Equal(true, defs.Any(x => x.TaxEvent == "Deferred Release" && x.AwardType == AwardType.RSU));
            Assert.Equal(true, defs.Any(x => x.TaxEvent == "Normal Vesting w/ Release" && x.AwardType == AwardType.RSU));
            Assert.Equal(true, defs.Any(x => x.TaxEvent == "RSU/ DSU -  Retirement Eligibility Date" && x.AwardType == AwardType.RSU));
            Assert.Equal(true, defs.Any(x => x.TaxEvent == "RSU/ DSU - Vest w/Deferral after Retirement Eligibility Date" && x.AwardType == AwardType.RSU));
            Assert.Equal(true, defs.Any(x => x.TaxEvent == "RSU/ DSU - Vest w/Release after Retirement Eligibility Date" && x.AwardType == AwardType.RSU));
            Assert.Equal(true, defs.Any(x => x.TaxEvent == "Vesting w/ Deferral" && x.AwardType == AwardType.RSU));
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPlanDividendEquivalentConfigurationsTest()
        {
            //TODO - stage data for testing 

            int companyId = 106371; // abcc sample
            int planId = 72664; // RSA Reg

            var defs = PlanRepository.GetPlanDividendEquivalentConfigurations(planId, companyId);
            Assert.NotEmpty(defs);
            //Assert.Equal(4,defs.Count);
            Assert.Equal(true, defs.Any(x => x.AwardType == AwardType.CPSU));
            Assert.Equal(true, defs.Any(x => x.AwardType == AwardType.CRSU));
            Assert.Equal(true, defs.Any(x => x.AwardType == AwardType.PSU));
            Assert.Equal(true, defs.Any(x => x.AwardType == AwardType.RSU));
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPlanTerminationConfigurationsTest()
        {
            //TODO - stage data for testing 

            int companyId = 106371; // abcc sample
            int planId = 72664; // RSA Reg

            var defs = PlanRepository.GetPlanTerminationConfigurations(planId, companyId);
            Assert.NotEmpty(defs);
            Assert.Equal(5, defs.Count);
            Assert.Equal(6, defs[0].TerminationConfigurations.Count);
            Assert.Equal(6, defs[1].TerminationConfigurations.Count);
            Assert.Equal(6, defs[2].TerminationConfigurations.Count);
            Assert.Equal(6, defs[3].TerminationConfigurations.Count);
            Assert.Equal(6, defs[4].TerminationConfigurations.Count);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPlanExercisePaymentShareElectionConfigurationsTest()
        {
            //TODO - stage data for testing 

            //int companyId = 100943; // abc sample
            //int planId = 71224; // 2012 equity incentive plan
            int companyId = 106371; // abcc
            int planId = 72664; // rsa reg

            var defs = PlanRepository.GetPlanExercisePaymentShareElectionConfigurations(planId, companyId);
            Assert.NotEmpty(defs);
            Assert.Equal(5,defs.Count);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPlanReserveShareParametersTest()
        {
            //TODO - stage data for testing 

            int companyId = 104131; // 10adtestcompany
            int planId = 11042; // test plan

            var defs = PlanRepository.GetPlanReserveShareParameters(planId, companyId);
            Assert.NotEmpty(defs);
            Assert.Equal(3, defs.Count);
            Assert.Equal(true,defs.Any(x=>x.AwardType == AwardType.ISO));
            Assert.Equal(true, defs.Any(x => x.AwardType == AwardType.PSU));
            Assert.Equal(true, defs.Any(x => x.AwardType == AwardType.RSA));
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPlanReserveSharesTest()
        {
            //TODO - stage data for testing 

            int companyId = 106371; // abcc sample
            int planId = 72664; // RSA Reg

            var defs = PlanRepository.GetPlanReserveShares(planId, companyId);
            Assert.NotEmpty(defs);
            Assert.Equal(1, defs.Count);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdatePlanDontBreakAnythingTest()
        {
            // using an existing plan that SHOULD NOT BE CHANGED BY OTHER TESTS
            // if this test fails, verify someone didn't mess with our baseline data

            int companyId = 106371; // abcc, matches the reference plan
            int planId = 72664;

            // reference plan is 72664 - RSA Reg
            var referencePlan = PlanSampleData.StockIncentivePlan();

            // perform the update
            PlanRepository.UpdatePlan(referencePlan, companyId);

            // reload the data to make sure nothing broke
            var plan = PlanRepository.GetPlan(planId, companyId);
            var rules = PlanRepository.GetPlanOptionGrantNamingRules(planId, companyId);
            var provisions = PlanRepository.GetPlanProvisions(planId, companyId);
            var fmvs = PlanRepository.GetFairMarketValueDefinitions(planId, companyId);
            var roundings = PlanRepository.GetRoundingRuleDefinitions(companyId, planId);
            var taxes = PlanRepository.GetPlanTaxPaymentConfigurations(planId, companyId);
            var deus = PlanRepository.GetPlanDividendEquivalentConfigurations(planId, companyId);
            var terms = PlanRepository.GetPlanTerminationConfigurations(planId, companyId);
            var elections = PlanRepository.GetPlanExercisePaymentShareElectionConfigurations(planId, companyId);
            var reserves = PlanRepository.GetPlanReserveShareParameters(planId, companyId);
            plan.GrantNamingRules = rules;
            plan.PlanProvisions = provisions;
            plan.FairMarketValueDefinitions = fmvs;
            plan.RoundingRuleDefinitions = roundings;
            plan.TaxPaymentConfigurations = taxes;
            plan.DividendEquivalentConfigurations = deus;
            plan.TerminationConfigurations = terms;
            plan.ExercisePaymentShareElections = elections;
            plan.ReserveSharesParameters = reserves;

            // compare to make sure they match
            Assert.Equal(referencePlan.SequenceNumber, plan.SequenceNumber);
            Assert.Equal(referencePlan.AmortizeExpenseAsOf, plan.AmortizeExpenseAsOf);
            Assert.Equal(referencePlan.ApprovedByShareholders, plan.ApprovedByShareholders);
            Assert.Equal(referencePlan.CalculateVolatilityDynamically, plan.CalculateVolatilityDynamically);
            Assert.Equal(referencePlan.CompanyPlanId, plan.CompanyPlanId);
            Assert.Equal(referencePlan.ComputeFairValueForPerformanceAwardsAsOf, plan.ComputeFairValueForPerformanceAwardsAsOf);
            Assert.Equal(referencePlan.CurrentReserveShares, plan.CurrentReserveShares);
            Assert.Equal(referencePlan.DefaultGrantActionSetup, plan.DefaultGrantActionSetup);
            Assert.Equal(referencePlan.EffectiveDate, plan.EffectiveDate);
            Assert.Equal(referencePlan.GrantDateMarketPriceType, plan.GrantDateMarketPriceType);
            Assert.Equal(referencePlan.GrantLifeModel, plan.GrantLifeModel);
            Assert.Equal(referencePlan.GrantNumberLevel, plan.GrantNumberLevel);
            Assert.Equal(referencePlan.GrantNumberPrefixLevel, plan.GrantNumberPrefixLevel);
            Assert.Equal(referencePlan.GrantNumberSuffixLevel, plan.GrantNumberSuffixLevel);
            Assert.Equal(referencePlan.ParticipateInEarnings, plan.ParticipateInEarnings);
            Assert.Equal(referencePlan.PlanExpirationYears, plan.PlanExpirationYears);
            Assert.Equal(referencePlan.PlanLevelGrantPrefix, plan.PlanLevelGrantPrefix);
            Assert.Equal(referencePlan.PlanLevelNextGrantNumber, plan.PlanLevelNextGrantNumber);
            Assert.Equal(referencePlan.PlanName, plan.PlanName);
            Assert.Equal(referencePlan.PlanlevelGrantSuffix, plan.PlanlevelGrantSuffix);
            Assert.Equal(referencePlan.PostAdoptionExpenseAllocationNonPerformanceAwards, plan.PostAdoptionExpenseAllocationNonPerformanceAwards);
            Assert.Equal(referencePlan.PostAdoptionExpenseAllocationPerformanceAwards, plan.PostAdoptionExpenseAllocationPerformanceAwards);
            Assert.Equal(referencePlan.PreAdoptionExpenseAllocation, plan.PreAdoptionExpenseAllocation);
            Assert.Equal(referencePlan.PricingModel, plan.PricingModel);
            Assert.Equal(referencePlan.StraightLineExpensingMethod, plan.StraightLineExpensingMethod);
            Assert.Equal(referencePlan.TerminationAccelerationYears, plan.TerminationAccelerationYears);
            Assert.Equal(referencePlan.TerminationShouldAccelerateVesting, plan.TerminationShouldAccelerateVesting);
            Assert.Equal(referencePlan.UseDividendsInPricing, plan.UseDividendsInPricing);
            Assert.Equal(referencePlan.UseSalePriceToCalcTaxableCompForSellAll, plan.UseSalePriceToCalcTaxableCompForSellAll);
            Assert.Equal(referencePlan.UseSalePriceToCalcTaxableCompForSellToCover, plan.UseSalePriceToCalcTaxableCompForSellToCover);
            Assert.Equal(referencePlan.VolatilityLookbackYears, plan.VolatilityLookbackYears);
            Assert.Equal(referencePlan.WhenToApplyDefaultRSTaxPaymentMethod, plan.WhenToApplyDefaultRSTaxPaymentMethod);
            Assert.Equal(referencePlan.Id, plan.Id);
            Assert.Equal(referencePlan.CompanyId, plan.CompanyId);

            Assert.Equal(referencePlan.DividendEquivalentConfigurations.Count, plan.DividendEquivalentConfigurations.Count);
            Assert.Equal(referencePlan.ExercisePaymentShareElections.Count, plan.ExercisePaymentShareElections.Count);
            Assert.Equal(referencePlan.FairMarketValueDefinitions.Count, plan.FairMarketValueDefinitions.Count);
            //Assert.Equal(referencePlan.GrantNamingRules.Count, plan.GrantNamingRules.Count); // need to fix staged data.
            Assert.Equal(referencePlan.PlanProvisions.Count, plan.PlanProvisions.Count);
            Assert.Equal(referencePlan.ReserveSharesParameters.Count, plan.ReserveSharesParameters.Count);
            Assert.Equal(referencePlan.RoundingRuleDefinitions.Count, plan.RoundingRuleDefinitions.Count);  // need to fix staged data
            Assert.Equal(referencePlan.TaxPaymentConfigurations.Count, plan.TaxPaymentConfigurations.Count);
            Assert.Equal(referencePlan.TerminationConfigurations.Count, plan.TerminationConfigurations.Count); // need to fix staged data

            AssertHelper.PropertyValuesAreEquals(referencePlan.ReleaseTerm, plan.ReleaseTerm);

            for (int i = 0; i < referencePlan.DividendEquivalentConfigurations.Count; i++)
            {
                var origPlan = referencePlan.DividendEquivalentConfigurations[i];
                var newPlan = plan.DividendEquivalentConfigurations[i];
                AssertHelper.PropertyValuesAreEquals(origPlan, newPlan);
            }

            for (int i = 0; i < referencePlan.ExercisePaymentShareElections.Count; i++)
            {
                var origPlan = referencePlan.ExercisePaymentShareElections[i];
                var newPlan = plan.ExercisePaymentShareElections[i];
                AssertHelper.PropertyValuesAreEquals(origPlan, newPlan);
            }

            for (int i = 0; i < referencePlan.FairMarketValueDefinitions.Count; i++)
            {
                var origPlan = referencePlan.FairMarketValueDefinitions[i];
                var newPlan = plan.FairMarketValueDefinitions[i];
                Assert.Equal(origPlan.FairMarketValueType.FairMarketValueCategory, newPlan.FairMarketValueType.FairMarketValueCategory);
                Assert.Equal(origPlan.FairMarketValueType.ValueType, newPlan.FairMarketValueType.ValueType);
                Assert.Equal(origPlan.Basis, newPlan.Basis);
                Assert.Equal(origPlan.ExchangeClosedRule, newPlan.ExchangeClosedRule);
                Assert.Equal(origPlan.PriceDay, newPlan.PriceDay);
            }

            // need to update staged data
            //for (int i = 0; i < referencePlan.GrantNamingRules.Count; i++)
            //{
            //    var origPlan = referencePlan.GrantNamingRules[i];
            //    var newPlan = plan.GrantNamingRules[i];
            //    AssertHelper.PropertyValuesAreEquals(origPlan, newPlan);
            //}

            for (int i = 0; i < referencePlan.PlanProvisions.Count; i++)
            {
                var origPlan = referencePlan.PlanProvisions[i];
                var newPlan = plan.PlanProvisions[i];
                AssertHelper.PropertyValuesAreEquals(origPlan, newPlan);
            }

            // need to update staged data
            //for (int i = 0; i < referencePlan.ReserveSharesParameters.Count; i++)
            //{
            //    var origPlan = referencePlan.ReserveSharesParameters[i];
            //    var newPlan = plan.ReserveSharesParameters[i];
            //    AssertHelper.PropertyValuesAreEquals(origPlan, newPlan);
            //}

            for (int i = 0; i < referencePlan.RoundingRuleDefinitions.Count; i++)
            {
                var origPlan = referencePlan.RoundingRuleDefinitions[i];
                var newPlan = plan.RoundingRuleDefinitions[i];
                AssertHelper.PropertyValuesAreEquals(origPlan, newPlan);
            }

            for (int i = 0; i < referencePlan.TaxPaymentConfigurations.Count; i++)
            {
                var origPlan = referencePlan.TaxPaymentConfigurations[i];
                var newPlan = plan.TaxPaymentConfigurations[i];
                AssertHelper.PropertyValuesAreEquals(origPlan, newPlan);
            }

            for (int i = 0; i < referencePlan.TerminationConfigurations.Count; i++)
            {
                var origPlan = referencePlan.TerminationConfigurations[i];
                var newPlan = plan.TerminationConfigurations[i];
                Assert.Equal(origPlan.AwardType, newPlan.AwardType);
                for (int x = 0; x < origPlan.TerminationConfigurations.Count; x++)
                {
                    var origTerm = origPlan.TerminationConfigurations[x];
                    var newTerm = newPlan.TerminationConfigurations[x];
                    Assert.Equal(origTerm.TerminationAction, newTerm.TerminationAction);
                    Assert.Equal(origTerm.TerminationExercisePeriod, newTerm.TerminationExercisePeriod);
                    Assert.Equal(origTerm.TerminationExercisePeriodUnits, newTerm.TerminationExercisePeriodUnits);
                    Assert.Equal(origTerm.TerminationType, newTerm.TerminationType);
                }
            }



        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void CreatePlanTest()
        {
            var setup = new SessionScaffolder();
            int userId = setup.GetUserId("ENGR");
            int companyId = 106371; // abcc
            string clientPlanId = "#TeSt!#";

            var plan = new StockIncentivePlan();
            plan.Security = new Security() { Id = 65635 };
            plan.SequenceNumber = 42;
            plan.AmortizeExpenseAsOf = ExpenseStartType.GrantDate;
            plan.ApprovedByShareholders = false;
            plan.CalculateVolatilityDynamically = true;
            plan.CompanyPlanId = clientPlanId;
            plan.ComputeFairValueForPerformanceAwardsAsOf = ExpenseStartType.VestingStartDate;
            plan.CurrentReserveShares = 12345;
            plan.DefaultGrantActionSetup = GrantActionSetup.AcceptanceRequired;
            plan.EffectiveDate = new DateTime(2018,1,1);
            plan.GrantDateMarketPriceType = GrantDateMarketPriceType.PriorDayMarketPrice;
            plan.GrantLifeModel = GrantLifeModel.MultipleLife;
            plan.GrantNumberLevel = GrantNumberLevel.Plan;
            plan.GrantNumberPrefixLevel = GrantNumberLevel.Plan;
            plan.GrantNumberSuffixLevel = GrantNumberLevel.Plan;
            plan.ParticipateInEarnings = false;
            plan.PlanExpirationYears = 90;
            plan.PlanLevelGrantPrefix = "t";
            plan.PlanLevelNextGrantNumber = 50;
            plan.PlanName = "testing";
            plan.PlanlevelGrantSuffix = "t";
            plan.PostAdoptionExpenseAllocationNonPerformanceAwards = ExpenseAllocation.StraightLine;
            plan.PostAdoptionExpenseAllocationPerformanceAwards = ExpenseAllocation.Graded;
            plan.PreAdoptionExpenseAllocation = ExpenseAllocation.Graded;
            plan.PricingModel = PricingModel.FASBMinimumValueModel;
            plan.ReleaseTerm.ReleaseDate = new DateTime(2019,1,1);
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

            var deu = new DividendEquivalentConfiguration();
            deu.AwardType = AwardType.NQSO;
            deu.DividendEquivalentType = DividendEquivalentType.Cash;
            deu.DividendEquivalentVestingMethod = DividendEquivalentVestingMethod.RemainingSchedule;
            plan.DividendEquivalentConfigurations.Add(deu);

            var namingRule = new GrantNamingRule();
            namingRule.AwardType = AwardType.ISO;
            namingRule.NextNumber = 5;
            namingRule.Prefix = "foo";
            plan.GrantNamingRules.Add(namingRule);

            var election = new ExercisePaymentShareElectionConfiguration();
            election.AwardType = AwardType.ISO;
            election.AllowedGrantPaymentMethods.Add(AwardPaymentMethod.CashCheck);
            election.AllowedGrantPaymentMethods.Add(AwardPaymentMethod.FromAccount);
            election.AllowedTaxPaymentMethods.Add(TaxPaymentMethod.Loan);
            election.AllowedShareElectionMethods.Add(ShareElectionMethod.SellRemaining);
            plan.ExercisePaymentShareElections.Add(election);

            var fmv = new FairMarketValueDefinition();
            fmv.Basis = FMVBasis.Average;
            fmv.ExchangeClosedRule = ExchangeClosedRule.FirstBusinessDayPrior;
            fmv.PriceDay = PriceDay.TransactionDay;
            fmv.FairMarketValueType.FairMarketValueCategory = FairMarketValueCategory.Options;
            fmv.FairMarketValueType.ValueType = "Grant Price";
            plan.FairMarketValueDefinitions.Add(fmv);

            var prov = new PlanProvision();
            prov.AllowEarlyExercise = true;
            prov.ExpirationDays = 5;
            prov.ExpirationMonths = 3;
            prov.ExpirationYears = 2;
            prov.AwardType = AwardType.PNQ;
            prov.RequireExerciseApproval = true;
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

            var result = PlanRepository.CreatePlan(AwardRepository, plan, companyId, 0);

            Assert.Equal(true,result.Successful);
            Assert.Equal(0,result.Errors.Count);

            // remove the test plan
            var planId = Database.Database.SqlQuery<int>("SELECT STOCKOPTIONPLANID FROM BS__EMS_STOCK_OPTION_PLAN WHERE CLIENTOPTIONPLANID = :clientplanid", clientPlanId).FirstOrDefault();
            PlanRepository.DeletePlan(planId, companyId, userId);

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetFactoredSharesTest()
        {
            //int companyId = 106371; // abcc sample
            int planId = 72664; // RSA Reg
            decimal shares = 5000000;
            AwardType optionType = AwardType.ISO; // ISO
            DateTime grantDate = new DateTime(2017, 2, 17);

            int factoredShares = PlanRepository.GetFactoredShares(grantDate, planId, shares, optionType);
            Assert.Equal(0, factoredShares);
        }



    }
}
