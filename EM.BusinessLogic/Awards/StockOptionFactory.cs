using System;
using EM.BusinessLogic.Awards.Enums;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Awards
{
    public class StockOptionFactory 
    {
        [Trace]
        public IStockOption ConstructOption(AwardType awardType)
        {
            if (awardType == AwardType.ISO) return new ISO();
            if (awardType == AwardType.NQSO) return new NQSO();
            if (awardType == AwardType.SSAR) return new SSAR();
            if (awardType == AwardType.CSAR) return new CSAR();
            if (awardType == AwardType.PNQ) return new PNQ() { PerformanceAwardType = PerformanceAwardType.Banking};
            throw new ArgumentException(nameof(awardType) + " is not supported");
        }
    }
}
