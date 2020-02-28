using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Plans.Enums;
using Xunit;

namespace EM.Tests.BusinessObjectTests.Plans
{
    public class StockIncentivePlanTests : BaseTest
    {
        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void GrantNumberNamingLevelPlanTest()
        {
            var plan = new StockIncentivePlan();
            var rule = new GrantNamingRule();
            rule.NextNumber = 0;
            rule.Prefix = "";
            rule.Suffix = "";
            plan.GrantNamingRules.Add(rule);

            // should default
            Assert.Equal(GrantNumberLevel.Plan,plan.GrantNumberLevel);

        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void GrantNumberNamingLevelOptionTest()
        {
            var plan = new StockIncentivePlan();
            var rule = new GrantNamingRule();
            rule.NextNumber = 5;
            rule.Prefix = "fooPre";
            rule.Suffix = "fooSuf";
            plan.GrantNamingRules.Add(rule);

            Assert.Equal(GrantNumberLevel.OptionType, plan.GrantNumberLevel);

        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void GrantPrefixNamingLevelPlanTest()
        {
            var plan = new StockIncentivePlan();
            var rule = new GrantNamingRule();
            rule.NextNumber = 0;
            rule.Prefix = "";
            rule.Suffix = "";
            plan.GrantNamingRules.Add(rule);

            // should default
            Assert.Equal(GrantNumberLevel.Plan, plan.GrantNumberPrefixLevel);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void GrantPrefixNamingLevelOptionTest()
        {
            var plan = new StockIncentivePlan();
            var rule = new GrantNamingRule();
            rule.NextNumber = 5;
            rule.Prefix = "fooPre";
            rule.Suffix = "fooSuf";
            plan.GrantNamingRules.Add(rule);

            Assert.Equal(GrantNumberLevel.OptionType, plan.GrantNumberPrefixLevel);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void GrantSuffixNamingLevelPlanTest()
        {
            var plan = new StockIncentivePlan();
            var rule = new GrantNamingRule();
            rule.NextNumber = 0;
            rule.Prefix = "";
            rule.Suffix = "";
            plan.GrantNamingRules.Add(rule);

            // should default
            Assert.Equal(GrantNumberLevel.Plan, plan.GrantNumberSuffixLevel);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void GrantSuffixNamingLevelOptionTest()
        {
            var plan = new StockIncentivePlan();
            var rule = new GrantNamingRule();
            rule.NextNumber = 5;
            rule.Prefix = "fooPre";
            rule.Suffix = "fooSuf";
            plan.GrantNamingRules.Add(rule);

            Assert.Equal(GrantNumberLevel.OptionType, plan.GrantNumberSuffixLevel);
        }
    }
}
