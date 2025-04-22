using System;
using System.Linq.Expressions;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Common.Enums;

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

        /// <summary>
        /// Maps the specified string to its <see cref="CommonDateType?"/> equivalent. 
        /// </summary>
        /// <param name="code">A <see cref="string"/> representing the common data type to map.</param>
        /// <returns>The associated <see cref="CommonDateType"/> value if the map succeeds; 
        /// otherwise <c>null</c>.</returns>
        [Trace]
        public static CommonDateType? MapCommonDateType(string code)
        {
            if (string.IsNullOrWhiteSpace(code)) return null;
            switch (code.Trim().ToUpper())
            {
                case "D": return CommonDateType.Days;
                case "M": return CommonDateType.Months;
                case "Q": return CommonDateType.Quarters;
                case "Y": return CommonDateType.Years;
                default: return null;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        [Trace]
        public static string MapCommonDateType(CommonDateType? value)
        {
            if (value == null) { return null; }
            switch (value)
            {
                case CommonDateType.Days: return "D";
                case CommonDateType.Months: return "M";
                case CommonDateType.Quarters: return "Q";
                case CommonDateType.Years: return "Y";
                default: return null;
            }
        }

        /// <summary>
        /// Gets an expression for translating <see cref="CommonDateType"/> enum values in LINQ store expressions.
        /// </summary>
        /// <returns>An expression representing the method to be invoked during query execution that will translate
        /// the <see cref="string"/> value stored in the database to its associated <see cref="CommonDateType"/> 
        /// value. If the DB value is not matched, <c>null</c> is returned.</returns>
        public static Expression<Func<string, CommonDateType?>> GetCommonDateTranslatorForTermRule()
        {
            return value => value.Trim().ToUpper().Equals("D") ? CommonDateType.Days
                : value.Trim().ToUpper().Equals("M") ? CommonDateType.Months
                : value.Trim().ToUpper().Equals("Y") ? CommonDateType.Years
                : value.Trim().ToUpper().Equals("Q") ? CommonDateType.Quarters
                : (CommonDateType?)null;
        }
    }
}