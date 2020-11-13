using System;
using System.Linq;
using System.Data;
using System.Net.Mail;
using System.Threading;
using System.Globalization;
//using CapControls.ProcedureMapping;
using EM.BusinessLogic.CapControls.Enum;

namespace EM.BusinessLogic.CapControls.Common
{
    // Methods in CapHelper do not use Session. Methods in CapWebHelper do use Session.
    public class CapHelper
    {
        //// This method needs to cache the common stock series name. In addition, it needs
        //// to call a stored procedure that returns a single record containing the name
        //// of the common stock series.
        //public static string GetCommonStockSeriesName(int clientID, out int comSecID, out string comSecGUID, int capTableVersionId)
        //{
        //    string commonStockSeriesName = "";
        //    comSecID = 0;
        //    comSecGUID = "";

        //    //var clientData = new CapControls.ClientData.AllClientData(clientID, capTableVersionId);
        //    var clientData = new AllClientData(clientID, capTableVersionId);
        //    clientData.PullData(TableNames.vSecuritySeriesWithProposed);

        //    var commonStock = clientData.vSecuritySeriesWithProposedData
        //        .FirstOrDefault(ss => ((SecurityIssueTypes)ss.SecurityIssueTypeID).In(SecurityIssueTypes.Common, SecurityIssueTypes.CommonUnits));
        //    if (commonStock != null)
        //    {
        //        comSecID = commonStock.SecuritySeriesID;
        //        commonStockSeriesName = commonStock.Name;
        //        comSecGUID = commonStock.SecuritySeriesGUID.ToString();
        //    }
        //    return commonStockSeriesName;
        //}

        //public static decimal TruncateUnitDecimals(decimal value, byte decimalPlaces)
        //{
        //    decimal returnValue;

        //    if (decimalPlaces == 0)
        //    {
        //        returnValue = decimal.Truncate(value);
        //    }
        //    else
        //    {
        //        int t = (int)Math.Pow(10, decimalPlaces);
        //        returnValue = decimal.Truncate(value * t) / t;
        //    }

        //    return returnValue;
        //}

        // This code was copied from CapSQLHelper which is a .NET assembly
        // at the database layer.
        public static int GetDaysBetween(DateTime dtStart, DateTime dtEnd)
        {
            TimeSpan ts = dtEnd - dtStart;

            // Get number of years
            int totalYears = dtEnd.Year - dtStart.Year;

            return ts.Days - GetLeapDaysBetween(dtStart, dtEnd);
        }

        public static short GetLeapDaysBetween(DateTime date1, DateTime date2)
        {
            int no_of_days = Convert.ToInt32((date2 - date1).TotalDays);
            short no_leap_days = 0;

            int start_year = date1.Year;
            int end_year = date2.Year;

            //skip first year if D1 is 3/1 or later 
            if (date1.Month >= 3)
                start_year++;
            //skip last year if D2 is 2/28 or earlier 
            DateTime leap_year = new DateTime(end_year, 2, 28);
            if (date2 <= leap_year)
                end_year--;

            for (int i = start_year; i <= end_year; i++)
            {
                if (DateTime.IsLeapYear(i))
                    no_leap_days++;
            }

            return no_leap_days;
        }

        ///// <summary>
        ///// Used by web pages to get the string format for unit values
        ///// </summary>
        ///// <returns>The format string for unit values</returns>
        //public static string GetUnitDecimalFormat(bool farpoint, int decimalPlaces)
        //{
        //    string unitFormat;

        //    if (farpoint)
        //    {
        //        unitFormat = (decimalPlaces == 0) ? "N" : "#,0." + (new string('#', decimalPlaces));
        //    }
        //    else
        //    {
        //        unitFormat = (decimalPlaces == 0) ? "{0:N0}" : "{0:#,0." + (new string('#', decimalPlaces)) + "}";
        //    }

        //    return unitFormat;
        //}

        //public static bool DoesOptionSeriesExists(int clientID, int capTableVersionId)
        //{
        //    bool seriesFound = false;
        //    SecuritySeriesInformation secInfo = new SecuritySeriesInformation();

        //    SecuritySeriesProcData scp = new SecuritySeriesProcData(clientID, capTableVersionId);
        //    DataTable dt = SecuritySeriesProcData.ToDataTable<SecuritySeriesDetail>(scp.spGetSecuritySeries(null, false, false));

        //    foreach (DataRow dr in dt.Rows)
        //    {
        //        SecurityMacTypes mac = (SecurityMacTypes)dr["securityIssueMacroTypeID"];

        //        if (mac == SecurityMacTypes.Option)
        //        {
        //            seriesFound = true;
        //            break;
        //        }
        //    }

        //    return seriesFound;
        //}
        //public static int GetDecimalPlaces(decimal? value)
        //{
        //    if (value == null)
        //        return 0;

        //    int decimalPlaces = 0;

        //    string valueStr = value.ToString().TrimEnd('0');
        //    int decimalPos = valueStr.IndexOf(".");

        //    if (decimalPos > 0)
        //    {
        //        decimalPlaces = valueStr.Length - (decimalPos + 1);
        //    }

        //    return decimalPlaces;
        //}

        //// Attempts to resend the e-mail on failure
        //public static void SendEmail(MailMessage mm)
        //{
        //    short failCount = 0;
        //    short MaxAttempts = 3;
        //    bool success = false;

        //    // Always dispose of SmtpClient
        //    using (SmtpClient sc = new SmtpClient())
        //    {
        //        // Keep trying until 1) success or 2) we reach the maximum number of attempts
        //        while (!success && failCount < MaxAttempts)
        //        {
        //            try
        //            {
        //                sc.Send(mm);
        //                success = true;
        //            }
        //            catch (SmtpException se)
        //            {
        //                // Increase the failure count
        //                failCount++;
        //                Thread.Sleep(4000);

        //                // Notify support of the failure
        //                se.Data.Add("Attempt", failCount.ToString() + " of " + MaxAttempts.ToString());
        //                CapWebHelper.SendExceptionEmail(se);
        //            }
        //        }
        //    }
        //}

        //public static int GetDecimalPlaceCount(double value)
        //{
        //    string v = value.ToString("G", CultureInfo.CurrentCulture);
        //    if (v.Contains("E"))
        //        return GetExponentialDecimalCount(v);
        //    else
        //        return v.SkipWhile(c => c != '.').Skip(1).Count();
        //} //GetDecimalPlaceCount

        ///// <summary>
        ///// Returns the count of decimal places for a value in exponential form
        ///// </summary>
        ///// <param name="input"></param>
        ///// <returns></returns>
        //private static int GetExponentialDecimalCount(string input)
        //{
        //    string[] exponentParts = input.Split('E');
        //    return Math.Abs(int.Parse(exponentParts[1]));
        //} //GetExponentialDecimalCount

    }
}
