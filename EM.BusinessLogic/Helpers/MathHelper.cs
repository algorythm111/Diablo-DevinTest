using EM.BusinessLogic.Plans.Enums;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.BusinessLogic.Helpers
{
    public static class MathHelper
    {
        [Transaction]
        public static decimal Round(decimal value, RoundingRule rule)
        {
            switch (rule)
            {
                case RoundingRule.Up: return Math.Ceiling(value);
                case RoundingRule.Down: return Math.Floor(value);
                case RoundingRule.Standard54: return Math.Round(value);
                default: throw new ArgumentException(nameof(rule));
            }
        }

        [Transaction]
        public static decimal Round(decimal value, RoundingRule rule, int precision)
        {
            if (rule == RoundingRule.Standard54) return Math.Round(value, precision);

            var pow = (decimal)Math.Pow(10, precision);
            return Round(value * pow, rule) / pow;
        }

        [Transaction]
        public static IList<decimal> RoundTranches(IList<decimal> input, decimal total, RoundingRule roundingRule, int precision = 0)
        {
            decimal sum = 0;
            var result = input.Select((x, i) =>
            {
                var rounded = Round(input.Take(i + 1).Sum() - sum, roundingRule, precision);
                var t =
                    i == input.Count - 1
                        ? total - sum
                        : sum + rounded > total
                            ? Round(total - sum, RoundingRule.Down, precision)
                            : rounded;
                sum += t;
                return t;
            }).ToList();

            return result;
        }
    }
}
