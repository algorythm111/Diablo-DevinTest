using System;
using EM.BusinessLogic.Common.Enums;
using Datadog.Trace.Annotations;

namespace EM.Entities.Helpers
{
    public class CommonEnumTranslator
    {
        [Trace]
        public CommonDateType TranslateCommonDateType(string code)
        {
            if (code.ToUpper().Trim() == "D") return CommonDateType.Days;
            if (code.ToUpper().Trim() == "M") return CommonDateType.Months;
            if (code.ToUpper().Trim() == "Q") return CommonDateType.Quarters;
            if (code.ToUpper().Trim() == "Y") return CommonDateType.Years;
            throw new ArgumentException("Cannot translate " + code + " to a CommonDateType enum");
        }

        [Trace]
        public string TranslateCommonDateType(CommonDateType code)
        {
            if (code == CommonDateType.Days) return "D";
            if (code == CommonDateType.Months) return "M";
            if (code == CommonDateType.Quarters) return "Q";
            if (code == CommonDateType.Years) return "Y";
            throw new ArgumentException("Unsupported value for " + code);
        }
    }
}
