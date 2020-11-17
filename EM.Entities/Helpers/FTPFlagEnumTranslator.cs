using EM.BusinessLogic.Reports.Enums;
using System;
using NewRelic.Api.Agent;

namespace EM.Entities.Helpers
{
    public static class FtpFlagEnumTranslator
    {
        [Transaction]
        public static FtpFlag TranslateFlag(string inFlag)
        {
            var flag = inFlag;
            if (flag == null) return FtpFlag.N;
            if (flag.ToUpper().Trim() == "C") return FtpFlag.C;
            if (flag.ToUpper().Trim() == "F") return FtpFlag.F;
            if (flag.ToUpper().Trim() == "N") return FtpFlag.N;
            if (flag.ToUpper().Trim() == "Y") return FtpFlag.Y;
            throw new ArgumentException("Unsupported value for " + flag);
        }

        [Transaction]
        public static string TranslateFlag(FtpFlag inFlag)
        {
            var flag = inFlag;
            if (flag == FtpFlag.C) return "C";
            if (flag == FtpFlag.F) return "F";
            if (flag == FtpFlag.N) return "N";
            if (flag == FtpFlag.Y) return "Y";
            throw new ArgumentException("Unsupported value for " + flag);
        }
    }
}
