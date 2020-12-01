using EM.BusinessLogic.Reports.Enums;
using System;
using NewRelic.Api.Agent;

namespace EM.Entities.Helpers
{
    public static class IntervalEnumTranslator
    {
        [Transaction]
        public static Interval TranslateInterval(string inInterval)
        {
            var interval = inInterval;
            if (interval.ToUpper().Trim() == "N") return Interval.N;
            if (interval.ToUpper().Trim() == "S") return Interval.S;
            throw new ArgumentException("Unsupported value for " + interval);
        }

        [Transaction]
        public static string TranslateInterval(Interval inInterval)
        {
            var interval = inInterval;
            if (interval == Interval.N) return "N";
            if (interval == Interval.S) return "S";
            throw new ArgumentException("Unsupported value for " + interval);
        }
    }
}
