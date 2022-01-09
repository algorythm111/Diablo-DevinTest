using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Plans.Providers;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace EM.Tests.BusinessLogicTests.Plans
{
    public class PlanRoundingProviderTests
    {
        [Trait("TestCategory", "UnitTest")]
        [Theory]
        [MemberData(nameof(RoundTrancheSharesData))]
        public void RoundTrancheShares2(int precision, RoundingRule roundingRule, decimal[] input, decimal[] expected)
        {
            var provider = new PlanRoundingProvider();
            decimal total = expected.Sum();

            var actual = provider.RoundTrancheShares(input, total, roundingRule, precision);
            Assert.Equal(expected, actual);
        }

        public static IEnumerable<object[]> RoundTrancheSharesData => new[]
        {
            new object[] { 0, RoundingRule.Up, new[] { 0.3m, 0.3m, 0.3m }, new [] { 1m, 0m, 0m } },
            new object[] { 0, RoundingRule.Up, new[] { 0.6m, 0.6m, 0.6m, 0.6m }, new[] { 1m, 1m, 0m, 0m } },
            new object[] { 0, RoundingRule.Up, new[] { 0.3m, 0.3m, 0.3m, 0.3m, 0.3m, 0.3m, 0.3m, 0.3m, 0.3m, 0.3m }, new[] { 1m, 0m, 0m, 1m, 0m, 0m, 1m, 0m, 0m, 0m } },

            new object[] { 0, RoundingRule.Standard54, new[] { 0.3m, 0.3m, 0.3m }, new [] { 0m, 1m, 0m } },
            new object[] { 0, RoundingRule.Standard54, new[] { 0.6m, 0.6m, 0.6m, 0.6m }, new[] { 1m, 0m, 1m, 0m } },
            new object[] { 0, RoundingRule.Standard54, new[] { 0.3m, 0.3m, 0.3m, 0.3m, 0.3m, 0.3m, 0.3m, 0.3m, 0.3m, 0.3m }, new[] { 0m, 1m, 0m, 0m, 0m, 1m, 0m, 0m, 1m, 0m } },

            new object[] { 0, RoundingRule.Down, new[] { 0.3m, 0.3m, 0.3m }, new [] { 0m, 0m, 1m } },
            new object[] { 0, RoundingRule.Down, new[] { 0.6m, 0.6m, 0.6m, 0.6m }, new[] { 0m, 1m, 0m, 1m } },
            new object[] { 0, RoundingRule.Down, new[] { 0.3m, 0.3m, 0.3m, 0.3m, 0.3m, 0.3m, 0.3m, 0.3m, 0.3m, 0.3m }, new[] { 0m, 0m, 0m, 1m, 0m, 0m, 1m, 0m, 0m, 1m } },
        };
    }
}
