using EM.BusinessLogic.CapControls.Enum;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.CapControls.Common
{
    public static class CapEnumHelper
    {
        //    public static string GetJSONClassForEnum(Type t)
        //    {
        //        string values = String.Empty;

        //        if (!t.IsEnum)
        //        {
        //            throw new ArgumentException("Parameter T must be an enumeration");
        //        }

        //        foreach (object value in Enum.GetValues(t))
        //        {
        //            values += "\"" + Enum.GetName(t, value) + "\":" + Convert.ToInt32(value).ToString() + ",";
        //        }

        //        return t.Name + "Enum={" + values.TrimEnd(',') + "};";
        //    }

        //    // Extension method for the VW3ConditionType enumerationx
        //    public static string ToDisplayText(this VW3ConditionType condition)
        //    {
        //        string s;

        //        switch (condition)
        //        {
        //            case VW3ConditionType.StartWith:
        //                s = "Starts With";
        //                break;
        //            case VW3ConditionType.EndsWith:
        //                s = "Ends With";
        //                break;
        //            case VW3ConditionType.After:
        //                s = "After";
        //                break;
        //            case VW3ConditionType.Before:
        //                s = "Before";
        //                break;
        //            case VW3ConditionType.Between:
        //                s = "Between";
        //                break;
        //            case VW3ConditionType.Contains:
        //                s = "Contains";
        //                break;
        //            case VW3ConditionType.DoesNotContain:
        //                s = "Does Not Contain";
        //                break;
        //            case VW3ConditionType.NotEquals:
        //                s = "Not Equals";
        //                break;
        //            case VW3ConditionType.Equals:
        //                s = "Equals";
        //                break;
        //            case VW3ConditionType.LessThan:
        //                s = "Less Than";
        //                break;
        //            case VW3ConditionType.GreaterThan:
        //                s = "Greater Than";
        //                break;
        //            case VW3ConditionType.HasAValue:
        //                s = "Has A Value";
        //                break;
        //            case VW3ConditionType.HasNoValue:
        //                s = "Has No Value";
        //                break;
        //            case VW3ConditionType.IsFalse:
        //                s = "Is False";
        //                break;
        //            case VW3ConditionType.IsTrue:
        //                s = "Is True";
        //                break;
        //            default:
        //                s = condition.ToString();
        //                break;
        //        }

        //        return s;
        //    }

        //    // Extension method for the VW3OperatorType enumerationx
        //    public static string ToDisplayText(this VW3OperatorType operatorType)
        //    {
        //        string s;

        //        switch (operatorType)
        //        {
        //            case VW3OperatorType.And:
        //                s = "And";
        //                break;
        //            case VW3OperatorType.Or:
        //                s = "Or";
        //                break;
        //            default:
        //                s = operatorType.ToString();
        //                break;
        //        }

        //        return s;
        //    }

        //    // Extension method for the VW3OperatorType enumerationx
        //    public static string ToSQLText(this VW3OperatorType operatorType)
        //    {
        //        string s;

        //        switch (operatorType)
        //        {
        //            case VW3OperatorType.And:
        //                s = "AND";
        //                break;
        //            case VW3OperatorType.Or:
        //                s = "OR";
        //                break;
        //            default:
        //                s = operatorType.ToString();
        //                break;
        //        }

        //        return s;
        //    }

        //    public static string ToDisplayText(this OptionProposalGrantStatus condition)
        //    {
        //        string s;

        //        switch (condition)
        //        {
        //            case OptionProposalGrantStatus.Issued:
        //                s = "Issued";
        //                break;
        //            case OptionProposalGrantStatus.NotApproved:
        //                s = "Not Approved";
        //                break;
        //            case OptionProposalGrantStatus.Proposed:
        //                s = "Proposed";
        //                break;
        //            default:
        //                s = condition.ToString();
        //                break;
        //        }

        //        return s;
        //    }

        [Transaction]
        public static string ToDisplayText(this DividendPaysInStockTypes stockType)
        {
            switch (stockType)
            {
                case DividendPaysInStockTypes.FMV:
                    return "FMV";
                case DividendPaysInStockTypes.FixedValue:
                    return "Fixed Value";
                case DividendPaysInStockTypes.ConversionPrice:
                    return "Conversion Price";
                default:
                    return string.Empty;
            }

        }

        [Transaction]
        public static string ToDisplayText(this DividendPaysInTypes paysType)
        {
            switch (paysType)
            {
                case DividendPaysInTypes.Cash:
                    return "Cash";
                case DividendPaysInTypes.CommonStock:
                    return "Common Stock";
                default:
                    return string.Empty;
            }
        }

        [Transaction]
        public static string ToDisplayText(this OptionGrantType grantType)
        {
            switch (grantType)
            {
                case OptionGrantType.NotSpecified:
                    return "Not Specified";
                case OptionGrantType.NonQualified:
                    return "Non-Qualified";
                default:
                    return grantType.ToString();
            }
        }

        [Transaction]
        public static string GetFrequencyDescription(byte curFrequency)
        {
            Frequency freq = (Frequency)curFrequency;
            switch (freq)
            {
                case Frequency.NA:
                    return "N/A";
                case Frequency.SemiAnnually:
                    return "Semi-Annually";
                default:
                    return freq.ToString();
            }
        }
    }
}
