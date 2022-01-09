using EM.BusinessLogic.Plans.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Plans.Providers.Interfaces
{
    public interface IPlanRoundingProvider
    {
        decimal Round(decimal value, RoundingRule rule, int precision = 0);
        IList<decimal> RoundTrancheShares(IList<decimal> input, decimal total, RoundingRule roundingRule, int precision = 0);
    }
}
