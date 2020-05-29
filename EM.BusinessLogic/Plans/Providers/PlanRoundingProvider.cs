using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Plans.Providers.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Plans.Providers
{
    public class PlanRoundingProvider : IPlanRoundingProvider
    {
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
    }
}
