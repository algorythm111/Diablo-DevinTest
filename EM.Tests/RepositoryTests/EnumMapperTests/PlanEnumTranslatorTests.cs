using System;
using EM.BusinessLogic.Plans.Enums;
using EM.Entities.Helpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Xunit;
using Assert = Xunit.Assert;

namespace EM.Tests.RepositoryTests.EnumMapperTests
{
    
    public class PlanEnumTranslatorTests : BaseTest
    {
        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslatePricingModelToEnumTest()
        {
            var translator = new PlanEnumTranslator();
            Assert.Equal(PricingModel.FASBMinimumValueModel, translator.TranslatePricingModel("M"));
            Assert.Equal(PricingModel.FASBMinimumValueModel, translator.TranslatePricingModel("m"));
            Assert.Equal(PricingModel.BlackScholesModel, translator.TranslatePricingModel("B"));
            Assert.Equal(PricingModel.BlackScholesModel, translator.TranslatePricingModel("b"));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslatePricingModelFromEnumTest()
        {
            var translator = new PlanEnumTranslator();
            Assert.Equal("M", translator.TranslatePricingModel(PricingModel.FASBMinimumValueModel));
            Assert.Equal("B", translator.TranslatePricingModel(PricingModel.BlackScholesModel));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslatePricingModelBadDataTest()
        {
            var translator = new PlanEnumTranslator();
            Assert.Throws<ArgumentException>(() => translator.TranslatePricingModel("~"));
            Assert.Throws<ArgumentException>(() => translator.TranslatePricingModel("#"));
            Assert.Throws<ArgumentException>(() => translator.TranslatePricingModel("10"));
            Assert.Throws<ArgumentException>(() => translator.TranslatePricingModel(""));
            Assert.Throws<ArgumentException>(() => translator.TranslatePricingModel(String.Empty));
            Assert.Throws<ArgumentException>(() => translator.TranslatePricingModel("       "));
            Assert.Throws<ArgumentException>(() => translator.TranslatePricingModel(null));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateExpenseAllocationToEnumTest()
        {
            var translator = new PlanEnumTranslator();
            Assert.Equal(ExpenseAllocation.StraightLine, translator.TranslateExpenseAllocation("S"));
            Assert.Equal(ExpenseAllocation.StraightLine, translator.TranslateExpenseAllocation("s"));
            Assert.Equal(ExpenseAllocation.Graded, translator.TranslateExpenseAllocation("G"));
            Assert.Equal(ExpenseAllocation.Graded, translator.TranslateExpenseAllocation("g"));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateExpenseAllocationFromEnumTest()
        {
            var translator = new PlanEnumTranslator();
            Assert.Equal("S", translator.TranslateExpenseAllocation(ExpenseAllocation.StraightLine));
            Assert.Equal("G", translator.TranslateExpenseAllocation(ExpenseAllocation.Graded));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateExpenseAllocationBadDataTest()
        {
            var translator = new PlanEnumTranslator();
            Assert.Throws<ArgumentException>(() => translator.TranslateExpenseAllocation("~"));
            Assert.Throws<ArgumentException>(() => translator.TranslateExpenseAllocation("#"));
            Assert.Throws<ArgumentException>(() => translator.TranslateExpenseAllocation("10"));
            Assert.Throws<ArgumentException>(() => translator.TranslateExpenseAllocation(""));
            Assert.Throws<ArgumentException>(() => translator.TranslateExpenseAllocation(String.Empty));
            Assert.Throws<ArgumentException>(() => translator.TranslateExpenseAllocation("       "));
            Assert.Throws<ArgumentException>(() => translator.TranslateExpenseAllocation(null));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateGrantLifeModelToEnumTest()
        {
            var translator = new PlanEnumTranslator();
            Assert.Equal(GrantLifeModel.SingleLife, translator.TranslateGrantLifeModel("S"));
            Assert.Equal(GrantLifeModel.SingleLife, translator.TranslateGrantLifeModel("s"));
            Assert.Equal(GrantLifeModel.MultipleLife, translator.TranslateGrantLifeModel("M"));
            Assert.Equal(GrantLifeModel.MultipleLife, translator.TranslateGrantLifeModel("m"));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateGrantLifeModelFromEnumTest()
        {
            var translator = new PlanEnumTranslator();
            Assert.Equal("S", translator.TranslateGrantLifeModel(GrantLifeModel.SingleLife));
            Assert.Equal("M", translator.TranslateGrantLifeModel(GrantLifeModel.MultipleLife));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateGrantLifeModelBadDataTest()
        {
            var translator = new PlanEnumTranslator();
            Assert.Throws<ArgumentException>(() => translator.TranslateGrantLifeModel("~"));
            Assert.Throws<ArgumentException>(() => translator.TranslateGrantLifeModel("#"));
            Assert.Throws<ArgumentException>(() => translator.TranslateGrantLifeModel("10"));
            Assert.Throws<ArgumentException>(() => translator.TranslateGrantLifeModel(""));
            Assert.Throws<ArgumentException>(() => translator.TranslateGrantLifeModel(String.Empty));
            Assert.Throws<ArgumentException>(() => translator.TranslateGrantLifeModel("       "));
            Assert.Throws<ArgumentException>(() => translator.TranslateGrantLifeModel(null));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateStraightLineExpensingMethodToEnumTest()
        {
            var translator = new PlanEnumTranslator();
            Assert.Equal(StraightLineExpensingMethod.GreaterOfPureOrModifiedSL, translator.TranslateStraightLineExpensingMethod("GREATER"));
            Assert.Equal(StraightLineExpensingMethod.GreaterOfPureOrModifiedSL, translator.TranslateStraightLineExpensingMethod(" greater "));
            Assert.Equal(StraightLineExpensingMethod.ISONQSplitAwardsUseModifiedSL, translator.TranslateStraightLineExpensingMethod("MSLISO422"));
            Assert.Equal(StraightLineExpensingMethod.ISONQSplitAwardsUseModifiedSL, translator.TranslateStraightLineExpensingMethod("mslisO422 "));
            Assert.Equal(StraightLineExpensingMethod.AllAwardsUseModifiedStraightLine, translator.TranslateStraightLineExpensingMethod("MSL"));
            Assert.Equal(StraightLineExpensingMethod.AllAwardsUseModifiedStraightLine, translator.TranslateStraightLineExpensingMethod(" msl"));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateStraightLineExpensingMethodFromEnumTest()
        {
            var translator = new PlanEnumTranslator();
            Assert.Equal("", translator.TranslateStraightLineExpensingMethod(StraightLineExpensingMethod.Blank));
            Assert.Equal("GREATER", translator.TranslateStraightLineExpensingMethod(StraightLineExpensingMethod.GreaterOfPureOrModifiedSL));
            Assert.Equal("MSLISO422", translator.TranslateStraightLineExpensingMethod(StraightLineExpensingMethod.ISONQSplitAwardsUseModifiedSL));
            Assert.Equal("MSL", translator.TranslateStraightLineExpensingMethod(StraightLineExpensingMethod.AllAwardsUseModifiedStraightLine));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateStraightLineExpensingMethodBadDataTest()
        {
            var translator = new PlanEnumTranslator();
            Assert.Throws<ArgumentException>(() => translator.TranslateStraightLineExpensingMethod("~"));
            Assert.Throws<ArgumentException>(() => translator.TranslateStraightLineExpensingMethod("#"));
            Assert.Throws<ArgumentException>(() => translator.TranslateStraightLineExpensingMethod("10"));
            Assert.Throws<ArgumentException>(() => translator.TranslateStraightLineExpensingMethod(""));
            Assert.Throws<ArgumentException>(() => translator.TranslateStraightLineExpensingMethod(String.Empty));
            Assert.Throws<ArgumentException>(() => translator.TranslateStraightLineExpensingMethod("       "));
            Assert.Throws<ArgumentException>(() => translator.TranslateStraightLineExpensingMethod(null));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateGrantNumberLevelToEnumTest()
        {
            var translator = new PlanEnumTranslator();
            Assert.Equal(GrantNumberLevel.Plan, translator.TranslateGrantNumberLevel("P"));
            Assert.Equal(GrantNumberLevel.Plan, translator.TranslateGrantNumberLevel("p"));
            Assert.Equal(GrantNumberLevel.OptionType, translator.TranslateGrantNumberLevel("O"));
            Assert.Equal(GrantNumberLevel.OptionType, translator.TranslateGrantNumberLevel("o"));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateGrantNumberLevelFromEnumTest()
        {
            var translator = new PlanEnumTranslator();
            Assert.Equal("P", translator.TranslateGrantNumberLevel(GrantNumberLevel.Plan));
            Assert.Equal("O", translator.TranslateGrantNumberLevel(GrantNumberLevel.OptionType));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateGrantNumberLevelBadDataTest()
        {
            var translator = new PlanEnumTranslator();
            Assert.Throws<ArgumentException>(() => translator.TranslateGrantNumberLevel("~"));
            Assert.Throws<ArgumentException>(() => translator.TranslateGrantNumberLevel("#"));
            Assert.Throws<ArgumentException>(() => translator.TranslateGrantNumberLevel("10"));
            Assert.Throws<ArgumentException>(() => translator.TranslateGrantNumberLevel(""));
            Assert.Throws<ArgumentException>(() => translator.TranslateGrantNumberLevel(String.Empty));
            Assert.Throws<ArgumentException>(() => translator.TranslateGrantNumberLevel("       "));
            Assert.Throws<ArgumentException>(() => translator.TranslateGrantNumberLevel(null));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateExpenseStartTypeToEnumTest()
        {
            var translator = new PlanEnumTranslator();
            Assert.Equal(ExpenseStartType.GrantDate, translator.TranslateExpenseStartType("G"));
            Assert.Equal(ExpenseStartType.GrantDate, translator.TranslateExpenseStartType("g"));
            Assert.Equal(ExpenseStartType.VestingStartDate, translator.TranslateExpenseStartType("V"));
            Assert.Equal(ExpenseStartType.VestingStartDate, translator.TranslateExpenseStartType("v"));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateExpenseStartTypeFromEnumTest()
        {
            var translator = new PlanEnumTranslator();
            Assert.Equal("G", translator.TranslateExpenseStartType(ExpenseStartType.GrantDate));
            Assert.Equal("V", translator.TranslateExpenseStartType(ExpenseStartType.VestingStartDate));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateExpenseStartTypeBadDataTest()
        {
            var translator = new PlanEnumTranslator();
            Assert.Throws<ArgumentException>(() => translator.TranslateExpenseStartType("~"));
            Assert.Throws<ArgumentException>(() => translator.TranslateExpenseStartType("#"));
            Assert.Throws<ArgumentException>(() => translator.TranslateExpenseStartType("10"));
            Assert.Throws<ArgumentException>(() => translator.TranslateExpenseStartType(""));
            Assert.Throws<ArgumentException>(() => translator.TranslateExpenseStartType(String.Empty));
            Assert.Throws<ArgumentException>(() => translator.TranslateExpenseStartType("       "));
            Assert.Throws<ArgumentException>(() => translator.TranslateExpenseStartType(null));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateGrantDateMarketPriceTypeToEnumTest()
        {
            var translator = new PlanEnumTranslator();
            Assert.Equal(GrantDateMarketPriceType.GrantDayMarketPrice, translator.TranslateGrantDateMarketPriceType("C"));
            Assert.Equal(GrantDateMarketPriceType.GrantDayMarketPrice, translator.TranslateGrantDateMarketPriceType("c"));
            Assert.Equal(GrantDateMarketPriceType.PriorDayMarketPrice, translator.TranslateGrantDateMarketPriceType("P"));
            Assert.Equal(GrantDateMarketPriceType.PriorDayMarketPrice, translator.TranslateGrantDateMarketPriceType("p"));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateGrantDateMarketPriceTypeFromEnumTest()
        {
            var translator = new PlanEnumTranslator();
            Assert.Equal("C", translator.TranslateGrantDateMarketPriceType(GrantDateMarketPriceType.GrantDayMarketPrice));
            Assert.Equal("P", translator.TranslateGrantDateMarketPriceType(GrantDateMarketPriceType.PriorDayMarketPrice));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateGrantDateMarketPriceTypeBadDataTest()
        {
            var translator = new PlanEnumTranslator();
            Assert.Throws<ArgumentException>(() => translator.TranslateGrantDateMarketPriceType("~"));
            Assert.Throws<ArgumentException>(() => translator.TranslateGrantDateMarketPriceType("#"));
            Assert.Throws<ArgumentException>(() => translator.TranslateGrantDateMarketPriceType("10"));
            Assert.Throws<ArgumentException>(() => translator.TranslateGrantDateMarketPriceType(""));
            Assert.Throws<ArgumentException>(() => translator.TranslateGrantDateMarketPriceType(String.Empty));
            Assert.Throws<ArgumentException>(() => translator.TranslateGrantDateMarketPriceType("       "));
            Assert.Throws<ArgumentException>(() => translator.TranslateGrantDateMarketPriceType(null));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateGrantActionSetupToEnumTest()
        {
            var translator = new PlanEnumTranslator();
            Assert.Equal(GrantActionSetup.None, translator.TranslateGrantActionSetup(0));
            Assert.Equal(GrantActionSetup.Acknowledgement, translator.TranslateGrantActionSetup(1));
            Assert.Equal(GrantActionSetup.AcceptanceRequested, translator.TranslateGrantActionSetup(2));
            Assert.Equal(GrantActionSetup.AcceptanceRequired, translator.TranslateGrantActionSetup(3));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateGrantActionSetupFromEnumTest()
        {
            var translator = new PlanEnumTranslator();
            Assert.Equal(0, translator.TranslateGrantActionSetup(GrantActionSetup.None));
            Assert.Equal(1, translator.TranslateGrantActionSetup(GrantActionSetup.Acknowledgement));
            Assert.Equal(2, translator.TranslateGrantActionSetup(GrantActionSetup.AcceptanceRequested));
            Assert.Equal(3, translator.TranslateGrantActionSetup(GrantActionSetup.AcceptanceRequired));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateGrantActionSetupBadDataTest()
        {
            var translator = new PlanEnumTranslator();
            Assert.Throws<ArgumentException>(() => translator.TranslateGrantDateMarketPriceType("~"));
            Assert.Throws<ArgumentException>(() => translator.TranslateGrantDateMarketPriceType("#"));
            Assert.Throws<ArgumentException>(() => translator.TranslateGrantDateMarketPriceType("10"));
            Assert.Throws<ArgumentException>(() => translator.TranslateGrantDateMarketPriceType(""));
            Assert.Throws<ArgumentException>(() => translator.TranslateGrantDateMarketPriceType(String.Empty));
            Assert.Throws<ArgumentException>(() => translator.TranslateGrantDateMarketPriceType("       "));
            Assert.Throws<ArgumentException>(() => translator.TranslateGrantDateMarketPriceType(null));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateRSTaxPaymentMethodTimingToEnumTest()
        {
            var translator = new PlanEnumTranslator();
            Assert.Equal(RSTaxPaymentMethodTiming.TimeOfGrant, translator.TranslateRSTaxPaymentMethodTiming("G"));
            Assert.Equal(RSTaxPaymentMethodTiming.TimeOfGrant, translator.TranslateRSTaxPaymentMethodTiming("g"));
            Assert.Equal(RSTaxPaymentMethodTiming.TimeOfTax, translator.TranslateRSTaxPaymentMethodTiming("T"));
            Assert.Equal(RSTaxPaymentMethodTiming.TimeOfTax, translator.TranslateRSTaxPaymentMethodTiming("t"));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateRSTaxPaymentMethodTimingFromEnumTest()
        {
            var translator = new PlanEnumTranslator();
            Assert.Equal("G", translator.TranslateRSTaxPaymentMethodTiming(RSTaxPaymentMethodTiming.TimeOfGrant));
            Assert.Equal("T", translator.TranslateRSTaxPaymentMethodTiming(RSTaxPaymentMethodTiming.TimeOfTax));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateRSTaxPaymentMethodTimingBadDataTest()
        {
            var translator = new PlanEnumTranslator();
            Assert.Throws<ArgumentException>(() => translator.TranslateRSTaxPaymentMethodTiming("~"));
            Assert.Throws<ArgumentException>(() => translator.TranslateRSTaxPaymentMethodTiming("#"));
            Assert.Throws<ArgumentException>(() => translator.TranslateRSTaxPaymentMethodTiming("10"));
            Assert.Throws<ArgumentException>(() => translator.TranslateRSTaxPaymentMethodTiming(""));
            Assert.Throws<ArgumentException>(() => translator.TranslateRSTaxPaymentMethodTiming(String.Empty));
            Assert.Throws<ArgumentException>(() => translator.TranslateRSTaxPaymentMethodTiming("       "));
            Assert.Throws<ArgumentException>(() => translator.TranslateRSTaxPaymentMethodTiming(null));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateFairMarketValueCategoryToEnumTest()
        {
            var translator = new PlanEnumTranslator();
            Assert.Equal(FairMarketValueCategory.Options, translator.TranslateFairMarketValueCategory("O"));
            Assert.Equal(FairMarketValueCategory.Options, translator.TranslateFairMarketValueCategory("o"));
            Assert.Equal(FairMarketValueCategory.Special, translator.TranslateFairMarketValueCategory("A"));
            Assert.Equal(FairMarketValueCategory.Special, translator.TranslateFairMarketValueCategory("a"));
            Assert.Equal(FairMarketValueCategory.Proxy, translator.TranslateFairMarketValueCategory("P"));
            Assert.Equal(FairMarketValueCategory.Proxy, translator.TranslateFairMarketValueCategory("p"));
            Assert.Equal(FairMarketValueCategory.ESPP, translator.TranslateFairMarketValueCategory("E"));
            Assert.Equal(FairMarketValueCategory.ESPP, translator.TranslateFairMarketValueCategory("e"));
            Assert.Equal(FairMarketValueCategory.RestrictedStock, translator.TranslateFairMarketValueCategory("R"));
            Assert.Equal(FairMarketValueCategory.RestrictedStock, translator.TranslateFairMarketValueCategory("r"));
            Assert.Equal(FairMarketValueCategory.ProfitInterest, translator.TranslateFairMarketValueCategory("I"));
            Assert.Equal(FairMarketValueCategory.ProfitInterest, translator.TranslateFairMarketValueCategory("i"));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateFairMarketValueCategoryFromEnumTest()
        {
            var translator = new PlanEnumTranslator();
            Assert.Equal("O", translator.TranslateFairMarketValueCategory(FairMarketValueCategory.Options));
            Assert.Equal("A", translator.TranslateFairMarketValueCategory(FairMarketValueCategory.Special));
            Assert.Equal("P", translator.TranslateFairMarketValueCategory(FairMarketValueCategory.Proxy));
            Assert.Equal("E", translator.TranslateFairMarketValueCategory(FairMarketValueCategory.ESPP));
            Assert.Equal("R", translator.TranslateFairMarketValueCategory(FairMarketValueCategory.RestrictedStock));
            Assert.Equal("I", translator.TranslateFairMarketValueCategory(FairMarketValueCategory.ProfitInterest));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateFairMarketValueCategoryBadDataTest()
        {
            var translator = new PlanEnumTranslator();
            Assert.Throws<ArgumentException>(() => translator.TranslateFairMarketValueCategory("~"));
            Assert.Throws<ArgumentException>(() => translator.TranslateFairMarketValueCategory("#"));
            Assert.Throws<ArgumentException>(() => translator.TranslateFairMarketValueCategory("10"));
            Assert.Throws<ArgumentException>(() => translator.TranslateFairMarketValueCategory(""));
            Assert.Throws<ArgumentException>(() => translator.TranslateFairMarketValueCategory(String.Empty));
            Assert.Throws<ArgumentException>(() => translator.TranslateFairMarketValueCategory("       "));
            Assert.Throws<ArgumentException>(() => translator.TranslateFairMarketValueCategory(null));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateFMVBasisToEnumTest()
        {
            var translator = new PlanEnumTranslator();
            Assert.Equal(FMVBasis.Close, translator.TranslateFMVBasis("C"));
            Assert.Equal(FMVBasis.Close, translator.TranslateFMVBasis("c"));
            Assert.Equal(FMVBasis.Average, translator.TranslateFMVBasis("A"));
            Assert.Equal(FMVBasis.Average, translator.TranslateFMVBasis("a"));
            Assert.Equal(FMVBasis.Special, translator.TranslateFMVBasis("S"));
            Assert.Equal(FMVBasis.Special, translator.TranslateFMVBasis("s"));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateFMVBasisFromEnumTest()
        {
            var translator = new PlanEnumTranslator();
            Assert.Equal("C", translator.TranslateFMVBasis(FMVBasis.Close));
            Assert.Equal("A", translator.TranslateFMVBasis(FMVBasis.Average));
            Assert.Equal("S", translator.TranslateFMVBasis(FMVBasis.Special));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateFMVBasisBadDataTest()
        {
            var translator = new PlanEnumTranslator();
            Assert.Throws<ArgumentException>(() => translator.TranslateFMVBasis("~"));
            Assert.Throws<ArgumentException>(() => translator.TranslateFMVBasis("#"));
            Assert.Throws<ArgumentException>(() => translator.TranslateFMVBasis("10"));
            Assert.Throws<ArgumentException>(() => translator.TranslateFMVBasis(""));
            Assert.Throws<ArgumentException>(() => translator.TranslateFMVBasis(String.Empty));
            Assert.Throws<ArgumentException>(() => translator.TranslateFMVBasis("       "));
            Assert.Throws<ArgumentException>(() => translator.TranslateFMVBasis(null));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateExchangeClosedRuleToEnumTest()
        {
            var translator = new PlanEnumTranslator();
            Assert.Equal(ExchangeClosedRule.FirstBusinessDayPrior, translator.TranslateExchangeClosedRule("P"));
            Assert.Equal(ExchangeClosedRule.FirstBusinessDayPrior, translator.TranslateExchangeClosedRule("p"));
            Assert.Equal(ExchangeClosedRule.NextBusinessDayAfter, translator.TranslateExchangeClosedRule("N"));
            Assert.Equal(ExchangeClosedRule.NextBusinessDayAfter, translator.TranslateExchangeClosedRule("n"));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateExchangeClosedRuleFromEnumTest()
        {
            var translator = new PlanEnumTranslator();
            Assert.Equal("P", translator.TranslateExchangeClosedRule(ExchangeClosedRule.FirstBusinessDayPrior));
            Assert.Equal("N", translator.TranslateExchangeClosedRule(ExchangeClosedRule.NextBusinessDayAfter));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateExchangeClosedRuleBadDataTest()
        {
            var translator = new PlanEnumTranslator();
            Assert.Throws<ArgumentException>(() => translator.TranslateExchangeClosedRule("~"));
            Assert.Throws<ArgumentException>(() => translator.TranslateExchangeClosedRule("#"));
            Assert.Throws<ArgumentException>(() => translator.TranslateExchangeClosedRule("10"));
            Assert.Throws<ArgumentException>(() => translator.TranslateExchangeClosedRule(""));
            Assert.Throws<ArgumentException>(() => translator.TranslateExchangeClosedRule(String.Empty));
            Assert.Throws<ArgumentException>(() => translator.TranslateExchangeClosedRule("       "));
            Assert.Throws<ArgumentException>(() => translator.TranslateExchangeClosedRule(null));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslatePriceDayToEnumTest()
        {
            var translator = new PlanEnumTranslator();
            Assert.Equal(PriceDay.PriorDay, translator.TranslatePriceDay("P"));
            Assert.Equal(PriceDay.PriorDay, translator.TranslatePriceDay("p"));
            Assert.Equal(PriceDay.TransactionDay, translator.TranslatePriceDay("C"));
            Assert.Equal(PriceDay.TransactionDay, translator.TranslatePriceDay("c"));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslatePriceDayFromEnumTest()
        {
            var translator = new PlanEnumTranslator();
            Assert.Equal("P", translator.TranslatePriceDay(PriceDay.PriorDay));
            Assert.Equal("C", translator.TranslatePriceDay(PriceDay.TransactionDay));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslatePriceDayBadDataTest()
        {
            var translator = new PlanEnumTranslator();
            Assert.Throws<ArgumentException>(() => translator.TranslatePriceDay("~"));
            Assert.Throws<ArgumentException>(() => translator.TranslatePriceDay("#"));
            Assert.Throws<ArgumentException>(() => translator.TranslatePriceDay("10"));
            Assert.Throws<ArgumentException>(() => translator.TranslatePriceDay(""));
            Assert.Throws<ArgumentException>(() => translator.TranslatePriceDay(String.Empty));
            Assert.Throws<ArgumentException>(() => translator.TranslatePriceDay("       "));
            Assert.Throws<ArgumentException>(() => translator.TranslatePriceDay(null));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateRoundingCategoryToEnumTest()
        {
            var translator = new PlanEnumTranslator();
            Assert.Equal(RoundingCategory.SharePayment, translator.TranslateRoundingCategory("P"));
            Assert.Equal(RoundingCategory.SharePayment, translator.TranslateRoundingCategory("p"));
            Assert.Equal(RoundingCategory.ShareCalculation, translator.TranslateRoundingCategory("C"));
            Assert.Equal(RoundingCategory.ShareCalculation, translator.TranslateRoundingCategory("c"));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateRoundingCategoryFromEnumTest()
        {
            var translator = new PlanEnumTranslator();
            Assert.Equal("P", translator.TranslateRoundingCategory(RoundingCategory.SharePayment));
            Assert.Equal("C", translator.TranslateRoundingCategory(RoundingCategory.ShareCalculation));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateRoundingCategoryBadDataTest()
        {
            var translator = new PlanEnumTranslator();
            Assert.Throws<ArgumentException>(() => translator.TranslateRoundingCategory("~"));
            Assert.Throws<ArgumentException>(() => translator.TranslateRoundingCategory("#"));
            Assert.Throws<ArgumentException>(() => translator.TranslateRoundingCategory("10"));
            Assert.Throws<ArgumentException>(() => translator.TranslateRoundingCategory(""));
            Assert.Throws<ArgumentException>(() => translator.TranslateRoundingCategory(String.Empty));
            Assert.Throws<ArgumentException>(() => translator.TranslateRoundingCategory("       "));
            Assert.Throws<ArgumentException>(() => translator.TranslateRoundingCategory(null));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateRoundingRuleToEnumTest()
        {
            var translator = new PlanEnumTranslator();
            Assert.Equal(RoundingRule.Down, translator.TranslateRoundingRule("D"));
            Assert.Equal(RoundingRule.Down, translator.TranslateRoundingRule("DOWN"));
            Assert.Equal(RoundingRule.Down, translator.TranslateRoundingRule("FLOOR"));
            Assert.Equal(RoundingRule.Up, translator.TranslateRoundingRule("U"));
            Assert.Equal(RoundingRule.Up, translator.TranslateRoundingRule("UP"));
            Assert.Equal(RoundingRule.Up, translator.TranslateRoundingRule("CEIL"));
            Assert.Equal(RoundingRule.Standard54, translator.TranslateRoundingRule("5"));
            Assert.Equal(RoundingRule.Standard54, translator.TranslateRoundingRule("FIVE4"));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateRoundingRuleBadDataTest()
        {
            var translator = new PlanEnumTranslator();
            Assert.Throws<ArgumentException>(() => translator.TranslateRoundingRule("~"));
            Assert.Throws<ArgumentException>(() => translator.TranslateRoundingRule("#"));
            Assert.Throws<ArgumentException>(() => translator.TranslateRoundingRule("10"));
            Assert.Throws<ArgumentException>(() => translator.TranslateRoundingRule("F"));
            Assert.Throws<ArgumentException>(() => translator.TranslateRoundingRule(""));
            Assert.Throws<ArgumentException>(() => translator.TranslateRoundingRule(String.Empty));
            Assert.Throws<ArgumentException>(() => translator.TranslateRoundingRule("       "));
            Assert.Throws<ArgumentException>(() => translator.TranslateRoundingRule(null));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateRoundingResidualTreatmentToEnumTest()
        {
            var translator = new PlanEnumTranslator();
            Assert.Equal(RoundingResidualTreatment.Collect, translator.TranslateRoundingResidualTreatment("C"));
            Assert.Equal(RoundingResidualTreatment.Ignore, translator.TranslateRoundingResidualTreatment("I"));
            Assert.Equal(RoundingResidualTreatment.PayOut, translator.TranslateRoundingResidualTreatment("P"));
            Assert.Equal(RoundingResidualTreatment.PlaceInTaxes, translator.TranslateRoundingResidualTreatment("T"));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateRoundingResidualTreatmentBadDataTest()
        {
            var translator = new PlanEnumTranslator();
            Assert.Throws<ArgumentException>(() => translator.TranslateRoundingResidualTreatment("~"));
            Assert.Throws<ArgumentException>(() => translator.TranslateRoundingResidualTreatment("#"));
            Assert.Throws<ArgumentException>(() => translator.TranslateRoundingResidualTreatment("10"));
            Assert.Throws<ArgumentException>(() => translator.TranslateRoundingResidualTreatment("F"));
            Assert.Throws<ArgumentException>(() => translator.TranslateRoundingResidualTreatment(""));
            Assert.Throws<ArgumentException>(() => translator.TranslateRoundingResidualTreatment(String.Empty));
            Assert.Throws<ArgumentException>(() => translator.TranslateRoundingResidualTreatment("       "));
            Assert.Throws<ArgumentException>(() => translator.TranslateRoundingResidualTreatment(null));
        }















        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateReleaseTermTypeTest()
        {
            var translator = new PlanEnumTranslator();
            Assert.Equal(ReleaseTermType.Years, translator.TranslateReleaseTermType("Y"));
            Assert.Equal(ReleaseTermType.Years, translator.TranslateReleaseTermType(" Y"));
            Assert.Equal(ReleaseTermType.Years, translator.TranslateReleaseTermType("y"));
            Assert.Equal(ReleaseTermType.Years, translator.TranslateReleaseTermType("y "));

            Assert.Equal(ReleaseTermType.OnDate, translator.TranslateReleaseTermType("D"));
            Assert.Equal(ReleaseTermType.OnDate, translator.TranslateReleaseTermType(" D"));
            Assert.Equal(ReleaseTermType.OnDate, translator.TranslateReleaseTermType("d"));
            Assert.Equal(ReleaseTermType.OnDate, translator.TranslateReleaseTermType("d "));

            Assert.Equal(ReleaseTermType.OnTermination, translator.TranslateReleaseTermType("T"));
            Assert.Equal(ReleaseTermType.OnTermination, translator.TranslateReleaseTermType(" T"));
            Assert.Equal(ReleaseTermType.OnTermination, translator.TranslateReleaseTermType("t"));
            Assert.Equal(ReleaseTermType.OnTermination, translator.TranslateReleaseTermType("t "));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateReleaseTermTypeFromEnumTest()
        {
            var translator = new PlanEnumTranslator();
            Assert.Equal("Y", translator.TranslateReleaseTermType(ReleaseTermType.Years));
            Assert.Equal("D", translator.TranslateReleaseTermType(ReleaseTermType.OnDate));
            Assert.Equal("T", translator.TranslateReleaseTermType(ReleaseTermType.OnTermination));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void TranslateReleaseTermTypeBadDataTest()
        {
            var translator = new PlanEnumTranslator();
            Assert.Throws<ArgumentException>(() => translator.TranslateReleaseTermType("~"));
            Assert.Throws<ArgumentException>(() => translator.TranslateReleaseTermType("#"));
            Assert.Throws<ArgumentException>(() => translator.TranslateReleaseTermType("10"));
            Assert.Throws<ArgumentException>(() => translator.TranslateReleaseTermType(""));
            Assert.Throws<ArgumentException>(() => translator.TranslateReleaseTermType(String.Empty));
            Assert.Throws<ArgumentException>(() => translator.TranslateReleaseTermType("       "));
            Assert.Throws<ArgumentException>(() => translator.TranslateReleaseTermType(null));
        }
        
        [Theory]
        [InlineData("U", PiuVestingType.Unused)]
        [InlineData("T", PiuVestingType.TimeBased)]
        [InlineData("P", PiuVestingType.PerformanceBased)]
        [Trait("TestCategory", "UnitTest")]
        public void TranslatePiuVestingTypeWorks(string code, PiuVestingType expectedEnum)
        {
            var translator = new PlanEnumTranslator();
            Assert.Equal(expectedEnum, translator.TranslatePiuVestingType(code));
        }

        [Theory]
        [InlineData(null)]
        [InlineData(" ")]
        [InlineData("X")]
        [InlineData("!")]
        [Trait("TestCategory", "UnitTest")]

        public void TranslatePiuVestingTypeThrows(string invalidCode)
        {
            var translator = new PlanEnumTranslator();
            Assert.Throws<ArgumentException>(() => translator.TranslatePiuVestingType(invalidCode));
        }

        [Theory]
        [InlineData(PiuVestingType.Unused, "U")]
        [InlineData(PiuVestingType.TimeBased, "T")]
        [InlineData(PiuVestingType.PerformanceBased, "P")]
        [Trait("TestCategory", "UnitTest")]
        public void TranslatePiuVestingTypeWorksInReverse(PiuVestingType inputEnum, string expectedCode)
        {
            var translator = new PlanEnumTranslator();
            Assert.Equal(translator.TranslatePiuVestingType(inputEnum), expectedCode);
        }

        [Theory]
        [InlineData("C", PiuDistributionMethod.Cash)]
        [InlineData("S", PiuDistributionMethod.Stock)]
        [InlineData("", PiuDistributionMethod.Unspecified)]
        [Trait("TestCategory", "UnitTest")]
        public void TranslatePiuDistributionMethodWorks(string code, PiuDistributionMethod expectedEnum)
        {
            var translator = new PlanEnumTranslator();
            Assert.Equal(expectedEnum, translator.TranslatePiuDistributionMethod(code));
        }

        [Theory]
        [InlineData(null)]
        [InlineData(" ")]
        [InlineData("X")]
        [InlineData("!")]
        [Trait("TestCategory", "UnitTest")]
        public void TranslatePiuDistributionMethodThrows(string invalidCode)
        {
            var translator = new PlanEnumTranslator();
            Assert.Throws<ArgumentException>(() => translator.TranslatePiuDistributionMethod(invalidCode));
        }

        [Theory]
        [InlineData(PiuDistributionMethod.Cash, "C")]
        [InlineData(PiuDistributionMethod.Stock, "S")]
        [InlineData(PiuDistributionMethod.Unspecified, "")]
        [Trait("TestCategory", "UnitTest")]
        public void TranslatePiuDistributionMethodWorksInReverse(PiuDistributionMethod inputEnum, string expectedCode)
        {
            var translator = new PlanEnumTranslator();
            Assert.Equal(translator.TranslatePiuDistributionMethod(inputEnum), expectedCode);
        }

        [Theory]
        [InlineData(PiuDistributionAccountingMethod.Fixed, "F")]
        [InlineData(PiuDistributionAccountingMethod.Variable, "V")]
        [Trait("TestCategory", "UnitTest")]
        public void TranslatePiuDistributionAccountingMethodWorks(PiuDistributionAccountingMethod inputEnum, string expectedCode)
        {
            var translator = new PlanEnumTranslator();
            Assert.Equal(expectedCode, translator.TranslatePiuDistributionAccountingMethod(inputEnum));
        }

        [Theory]
        [InlineData("F", PiuDistributionAccountingMethod.Fixed)]
        [InlineData("V", PiuDistributionAccountingMethod.Variable)]
        [Trait("TestCategory", "UnitTest")]
        public void TranslatePiuDistributionAccountingMethodWorksInReverse(string inputCode, PiuDistributionAccountingMethod expectedEnum)
        {
            var translator = new PlanEnumTranslator();
            Assert.Equal(expectedEnum, translator.TranslatePiuDistributionAccountingMethod(inputCode));
        }

        [Theory]
        [Trait("TestCategory", "UnitTest")]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("X")]
        [InlineData("!")]
        public void TranslatePiuDistributionAccountingMethodWorksThrows(string invalidCode)
        {
            var translator = new PlanEnumTranslator();
            Assert.Throws<ArgumentException>(() => translator.TranslatePiuDistributionAccountingMethod(invalidCode));
        }

        [Theory]
        [InlineData(PiuDistributionAccountingType.BlackScholesModel, "B")]
        [InlineData(PiuDistributionAccountingType.IntrinsicValueMethod, "I")]
        [Trait("TestCategory", "UnitTest")]
        public void TranslatePiuDistributionAccountingTypeWorks(PiuDistributionAccountingType inputEnum, string expectedCode)
        {
            var translator = new PlanEnumTranslator();
            Assert.Equal(expectedCode, translator.TranslatePiuDistributionAccountingType(inputEnum));
        }

        [Theory]
        [InlineData("B", PiuDistributionAccountingType.BlackScholesModel)]
        [InlineData("I", PiuDistributionAccountingType.IntrinsicValueMethod)]
        [Trait("TestCategory", "UnitTest")]
        public void TranslatePiuDistributionAccountingTypeInReverse(string inputCode, PiuDistributionAccountingType expectedEnum)
        {
            var translator = new PlanEnumTranslator();
            Assert.Equal(expectedEnum, translator.TranslatePiuDistributionAccountingType(inputCode));
        }

        [Theory]
        [Trait("TestCategory", "UnitTest")]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("X")]
        [InlineData("!")]
        public void TranslatePiuDistributionAccountingTypeThrows(string invalidCode)
        {
            var translator = new PlanEnumTranslator();
            Assert.Throws<ArgumentException>(() => translator.TranslatePiuDistributionAccountingType(invalidCode));
        }
    }
}
