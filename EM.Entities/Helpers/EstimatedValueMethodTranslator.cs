using System;
using EM.BusinessLogic.Companies.Enums;
using Datadog.Trace.Annotations;

namespace EM.Entities.Helpers
{
    public static class EstimatedValueMethodTranslator
    {
        [Trace]
        public static EstimatedValueMethod TranslateEstimatedValueMethod(string estimatedMethod)
        {
            if (estimatedMethod.ToUpper().Trim() == "S") return EstimatedValueMethod.Spread;
            if (estimatedMethod.ToUpper().Trim() == "M") return EstimatedValueMethod.Market;
            throw new ArgumentException("Cannot translate " + estimatedMethod + " to a MarketPrice enum");
        }

        [Trace]
        public static string TranslateEstimatedValueMethod(EstimatedValueMethod estimatedMethod)
        {
            if (estimatedMethod == EstimatedValueMethod.Spread) return "S";
            if (estimatedMethod == EstimatedValueMethod.Market) return "M";
            throw new ArgumentException("Cannot translate " + estimatedMethod + " to a MarketPrice string");
        }
    }
}
