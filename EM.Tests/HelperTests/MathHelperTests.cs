using EM.BusinessLogic.Helpers;
using EM.BusinessLogic.Plans.Enums;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace EM.Tests.HelperTests
{
    [Trait("TestCategory", "UnitTest")]
    public class MathHelperTests
    {
        public static IEnumerable<object[]> RoundData => new[]
        {
            new object[] { 1.075078864, 2m, 0, RoundingRule.Up },
            new object[] { 1.075078864, 1m, 0, RoundingRule.Standard54},
            new object[] { 1.075078864, 1m, 0, RoundingRule.Down },

            new object[] { 1.075078864, 1.1m, 1, RoundingRule.Up },
            new object[] { 1.075078864, 1.1m, 1, RoundingRule.Standard54},
            new object[] { 1.075078864, 1.0m, 1, RoundingRule.Down },

            new object[] { 1.075078864, 1.08m, 2, RoundingRule.Up },
            new object[] { 1.075078864, 1.08m, 2, RoundingRule.Standard54},
            new object[] { 1.075078864, 1.07m, 2, RoundingRule.Down },

            new object[] { 1.075078864, 1.07507887m, 8, RoundingRule.Up },
            new object[] { 1.075078864, 1.07507886m, 8, RoundingRule.Standard54},
            new object[] { 1.075078864, 1.07507886m, 8, RoundingRule.Down },
        };

        [Theory]
        [MemberData(nameof(RoundData))]
        public void Round(decimal value, decimal expected, int precision, RoundingRule roundingRule)
        {
            var actual = MathHelper.Round(value, roundingRule, precision);
            Assert.Equal(expected, actual);
        }

        public static IEnumerable<object[]> RoundTranchesData => new[]
        {
            new object[] { 0, RoundingRule.Up, new[] { 0.3m, 0.3m, 0.3m }, new [] { 1m, 0m, 0m } },
            new object[] { 0, RoundingRule.Up, new[] { 0.6m, 0.6m, 0.6m, 0.6m }, new[] { 1m, 1m, 0m, 0m } },
            new object[] { 0, RoundingRule.Up, new[] { 0.3m, 0.3m, 0.3m, 0.3m, 0.3m, 0.3m, 0.3m, 0.3m, 0.3m, 0.3m }, new[] { 1m, 0m, 0m, 1m, 0m, 0m, 1m, 0m, 0m, 0m } },
            new object[] { 0, RoundingRule.Up, new[] { 1.075078864m, 1.075078864m, 1.067507886m }, new [] { 2m, 1m, 0m } },

            new object[] { 0, RoundingRule.Standard54, new[] { 0.3m, 0.3m, 0.3m }, new [] { 0m, 1m, 0m } },
            new object[] { 0, RoundingRule.Standard54, new[] { 0.6m, 0.6m, 0.6m, 0.6m }, new[] { 1m, 0m, 1m, 0m } },
            new object[] { 0, RoundingRule.Standard54, new[] { 0.3m, 0.3m, 0.3m, 0.3m, 0.3m, 0.3m, 0.3m, 0.3m, 0.3m, 0.3m }, new[] { 0m, 1m, 0m, 0m, 0m, 1m, 0m, 0m, 1m, 0m } },
            new object[] { 0, RoundingRule.Standard54, new[] { 1.075078864m, 1.075078864m, 1.067507886m }, new [] { 1m, 1m, 1m } },

            new object[] { 0, RoundingRule.Down, new[] { 0.3m, 0.3m, 0.3m }, new [] { 0m, 0m, 1m } },
            new object[] { 0, RoundingRule.Down, new[] { 0.6m, 0.6m, 0.6m, 0.6m }, new[] { 0m, 1m, 0m, 1m } },
            new object[] { 0, RoundingRule.Down, new[] { 0.3m, 0.3m, 0.3m, 0.3m, 0.3m, 0.3m, 0.3m, 0.3m, 0.3m, 0.3m }, new[] { 0m, 0m, 0m, 1m, 0m, 0m, 1m, 0m, 0m, 1m } },
            new object[] { 0, RoundingRule.Down, new[] { 1.075078864m, 1.075078864m, 1.067507886m }, new [] { 1m, 1m, 1m } },

            new object[] { 0, RoundingRule.Up, new[] { 0.4m, 0.4m, 0.4m, 0.4m }, new [] { 1m, 0m, 0m, 0.6m } },
            new object[] { 0, RoundingRule.Standard54, new[] { 0.4m, 0.4m, 0.4m, 0.4m }, new [] { 0m, 1m, 0m, 0.6m } },
            new object[] { 0, RoundingRule.Down, new[] { 0.4m, 0.4m, 0.4m, 0.4m }, new [] { 0m, 0m, 1m, 0.6m } },

            new object[] { 1, RoundingRule.Up, new[] { 1.075078864m, 1.075078864m, 1.067507886m }, new [] { 1.1m, 1.1m, 1.1m } },
            new object[] { 1, RoundingRule.Standard54, new[] { 1.075078864m, 1.075078864m, 1.067507886m }, new [] { 1.1m, 1.1m, 1.0m } },
            new object[] { 1, RoundingRule.Down, new[] { 1.075078864m, 1.075078864m, 1.067507886m }, new [] { 1.0m, 1.1m, 1.1m } },

            new object[] { 1, RoundingRule.Up, new[] { 0.4m, 0.4m, 0.4m, 0.4m }, new [] { 0.4m, 0.4m, 0.4m, 0.4m } },
            new object[] { 1, RoundingRule.Standard54, new[] { 0.4m, 0.4m, 0.4m, 0.4m }, new [] { 0.4m, 0.4m, 0.4m, 0.4m } },
            new object[] { 1, RoundingRule.Down, new[] { 0.4m, 0.4m, 0.4m, 0.4m }, new [] { 0.4m, 0.4m, 0.4m, 0.4m } },

            new object[] { 4, RoundingRule.Up, new[] { 0.02145m, 0.02145m, 0.02145m, 0.02145m }, new [] { 0.0215m, 0.0214m, 0.0215m, 0.0214m } },
            new object[] { 4, RoundingRule.Standard54, new[] { 0.02145m, 0.02145m, 0.02145m, 0.02145m }, new [] { 0.0214m, 0.0215m, 0.0214m, 0.0215m } },
            new object[] { 4, RoundingRule.Down, new[] { 0.02145m, 0.02145m, 0.02145m, 0.02145m }, new [] { 0.0214m, 0.0215m, 0.0214m, 0.0215m } },
        };

        [Theory]
        [MemberData(nameof(RoundTranchesData))]
        public void RoundTranches(int precision, RoundingRule roundingRule, decimal[] input, decimal[] expected)
        {
            decimal total = expected.Sum();
            var actual = MathHelper.RoundTranches(input, total, roundingRule, precision);
            Assert.Equal(expected, actual);
        }
    }
}
