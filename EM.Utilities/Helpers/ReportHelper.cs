using System;
using System.Data;
using System.Runtime.InteropServices;
using NewRelic.Api.Agent;

namespace EM.Utilities.Helpers
{
    public static class ReportHelper
    {
        [Transaction]
        public static T GetField<T>(DataRow row, string columnName)
        {
            var columnIndex = row.Table.Columns.IndexOf(columnName);
            var item = row.ItemArray[columnIndex];
            if (item == DBNull.Value) return default(T);
            
            // Make sure to handle nullable types correctly
            var t = Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T);
            return (T) Convert.ChangeType(item, t);
        }

        public enum DisplayType
        {
            Date,
            Currency,
            Integer,
            Decimal
        }

        [Transaction]
        public static string GetDisplay(DataRow row, string columnName, DisplayType formatType , [Optional] string format)
        {
            object columnValue;

            switch (formatType)
            {
                case DisplayType.Date:
                    columnValue = GetField<DateTime?>(row, columnName);
                    break;
                case DisplayType.Currency:
                    columnValue = GetField<decimal?>(row, columnName);
                    break;
                case DisplayType.Integer:
                    columnValue = GetField<decimal?>(row, columnName);
                    break;
                case DisplayType.Decimal:
                    columnValue = GetField<decimal?>(row, columnName);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(formatType), formatType, null);
            }
            return GetDisplay(columnValue, formatType, format);
        }

        [Transaction]
        public static string GetDisplay(object inputValue, DisplayType formatType, [Optional] string format)
        {
            if (inputValue == null) return "";

            try
            {
                if (format == null)
                {
                    switch (formatType)
                    {
                        case DisplayType.Date: format = "MM/dd/yyyy"; break;
                        case DisplayType.Currency: format = "$"; break;
                        case DisplayType.Integer: format = "#,##0"; break;
                        case DisplayType.Decimal: format = "#,##0.00"; break;
                    }
                }
                switch (formatType)
                {
                    case DisplayType.Date:
                        return Convert.ToDateTime(inputValue).ToString(format);
                    case DisplayType.Currency:
                        if (format.Length == 1) // for case format == "€" for example, then simply replace the currency symbol
                        {
                            return Convert.ToDecimal(inputValue).ToString("C").Replace("$", format);
                        }
                        // for case format == "€#,##.000000" for example, then directly pass the format to ToString method
                        return Convert.ToDecimal(inputValue).ToString(format);
                    case DisplayType.Integer:
                        return Convert.ToDecimal(inputValue).ToString(format);
                    case DisplayType.Decimal:
                        return Convert.ToDecimal(inputValue).ToString(format);
                    default:
                        throw new ArgumentOutOfRangeException(nameof(formatType), formatType, null);
                }
            }
            catch
            {
                return inputValue.ToString();
            }
        }
    }
}