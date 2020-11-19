using System;
using EM.BusinessLogic.Home.Enums;
using NewRelic.Api.Agent;

namespace EM.Entities.Helpers
{
    public static class WidgetEnumTranslator
    {
        [Transaction]
        public static WidgetEnum Translate(string inCode)
        {
            var code = inCode;
            if(code == null) return WidgetEnum.Amt;
            switch (code)
            {
                case "AMT":
                    return WidgetEnum.Amt;
                case "NWS":
                    return WidgetEnum.Nws;
                case "ALT":
                    return WidgetEnum.Alt;
                case "MILE":
                    return WidgetEnum.Mile;
                case "LGY":
                    return WidgetEnum.Lgy;
            }
            throw new ArgumentException("Cannot translate " + code + "to a Widget enum");
        }

        [Transaction]
        public static string Translate(WidgetEnum inWidget)
        {
            var widget = inWidget;
            switch (widget)
            {
                case WidgetEnum.Amt:
                    return "AMT";
                case WidgetEnum.Nws:
                    return "NWS";
                case WidgetEnum.Alt:
                    return "ALT";
                case WidgetEnum.Mile:
                    return "MILE";
                case WidgetEnum.Lgy:
                    return "LGY";
            }
            throw new ArgumentException("Cannot translate " + widget + "to a string");
        }
    }
}
