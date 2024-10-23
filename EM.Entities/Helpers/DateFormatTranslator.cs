using System;
using EM.BusinessLogic.Companies.Enums;
using NewRelic.Api.Agent;

namespace EM.Entities.Helpers
{
    public static class DateFormatTranslator
    {
        public static readonly string DateFormatCSV = "MM/dd/yyyy";

        [Transaction]
        public static DateFormatEnum TranslateDateFormat(string dateFormat)
        {
            if (String.IsNullOrEmpty(dateFormat)) return DateFormatEnum.Mmddyyyy;
            if (dateFormat.ToUpper().Trim() == "DD/MM/YYYY") return DateFormatEnum.Ddmmyyyy;
            if (dateFormat.ToUpper().Trim() == "MM/DD/YYYY") return DateFormatEnum.Mmddyyyy;
            throw new ArgumentException("Cannot translate " + dateFormat + " to a DateFormat enum");
        }

        [Transaction]
        public static string TranslateDateFormat(DateFormatEnum dateFormat)
        {
            if (dateFormat == DateFormatEnum.Ddmmyyyy) return "DD/MM/YYYY";
            if (dateFormat == DateFormatEnum.Mmddyyyy) return "MM/DD/YYYY";
            throw new ArgumentException("Cannot translate " + dateFormat + " to a DateFormat string");
        }
    }
}
