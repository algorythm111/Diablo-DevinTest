using EM.BusinessLogic.Reports.Enums;
using System;
using Datadog.Trace.Annotations;

namespace EM.Entities.Helpers
{
    public static class ExternalUserFlagEnumTranslator
    {
        [Trace]
        public static ExternalUserFlag TranslateExternalUserFlag(string inUserFlag)
        {
            var userFlag = inUserFlag;
            if (userFlag.ToUpper().Trim() == "N") return ExternalUserFlag.N;
            if (userFlag.ToUpper().Trim() == "E") return ExternalUserFlag.E;
            if (userFlag.ToUpper().Trim() == "F") return ExternalUserFlag.F;
            throw new ArgumentException("Unsupported value for " + userFlag);
        }

        [Trace]
        public static string TranslateExternalUserFlag(ExternalUserFlag inUserFlag)
        {
            var userFlag = inUserFlag;
            if (userFlag == ExternalUserFlag.N) return "N";
            if (userFlag == ExternalUserFlag.E) return "E";
            if (userFlag == ExternalUserFlag.F) return "F";
            throw new ArgumentException("Unsupported value for " + userFlag);
        }
    }
}
