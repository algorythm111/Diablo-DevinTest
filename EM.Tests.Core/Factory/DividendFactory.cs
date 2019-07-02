using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Dividends;
using EM.BusinessLogic.Dividends.Enums;
using EM.Tests.Core.Extensions;
using EM.Tests.Core.Factory;
using EM.Tests.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.Core.Factory
{
    public static class DividendFactory
    {
        public static Dividend CreateDividend(IAward award, AwardType awardType, string identifier, DividendEquivalentType dividendEquivalentType)
        {
            return new Dividend
            {
                Identifier = identifier,
                DividendOrDividendEquivalent = DividendOrDividendEquivalent.Dividend,
                RecordDate = award.VestingStartDate.AddMonths(1),
                PaymentDate = award.VestingStartDate.AddMonths(1),
                DeclarationDate = award.VestingStartDate.AddMonths(1),
                AppliesTo = DividendAppliesTo.Grant,
                StockOptionPlanId = award.PlanId,
                PlanName = award.PlanName,
                RestrictedStockTypeCode = awardType.StripPerformanceAwardType(),
                PaymentMethod = dividendEquivalentType,
                CalculationMethod = CalculationMethod.CashPerShare,
                PaymentAmountPerUnit = 1.25m,
            };
        }

        public static DEU CreateDeu(IAward award, string identifier, DividendEquivalentType dividendEquivalentType)
        {
            return new DEU
            {
                Identifier = identifier,
                DividendOrDividendEquivalent = DividendOrDividendEquivalent.DividendEquivalent,
                FmvForRecordDate = 25,
                PaymentAmountPerUnit = 0.25m,
                RecordDate = award.VestingStartDate.AddMonths(1),
                PaymentDate = award.VestingStartDate.AddMonths(1),
                PaymentMethod = dividendEquivalentType,
                StockOptionPlanId = award.PlanId,
                GrantType = AwardType.ALL,
            };
        }
    }
}
