using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Plans.Providers.Interfaces;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.BusinessLogic.Plans.Providers
{
    public class PlanRoundingProvider : IPlanRoundingProvider
    {
        [Transaction]
        public decimal Round(decimal value, RoundingRule rule, int precision = 0)
        {
            var powVal = (decimal)Math.Pow(10, precision);

            if (rule == RoundingRule.Up)
                return Math.Ceiling(value * powVal / powVal);
            else if (rule == RoundingRule.Down)
                return Math.Floor(value * powVal / powVal);
            else
                return Math.Round(value, precision);
        }

        [Transaction]
        public IList<decimal> RoundTrancheShares(IList<decimal> input, decimal total, RoundingRule roundingRule, int precision = 0)
        {
            decimal sum = 0;
            var result = input.Select((x, i) =>
            {
                var t = i < input.Count - 1
                    ? Round(input.Take(i + 1).Sum() - sum, roundingRule, precision)
                    : total - sum;
                sum += t;
                return t;
            }).ToList();

            return result;
        }
    }
}
