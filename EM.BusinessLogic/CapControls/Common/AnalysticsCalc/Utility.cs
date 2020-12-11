using EM.BusinessLogic.CapControls.ClientData;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.SessionState;
using NewRelic.Api.Agent;
using EM.BusinessLogic.CapControls.DataProcedures;

namespace EM.BusinessLogic.CapControls.Common.AnalyticsCalc
{
	public class SpecialFormat
	{
		public int ColumnOrdinal { get; set; }
		public string Format { get; set; }
		/// <param name="columnOrdinal">0-based Column number</param>
		/// <param name="format">(e.g. "#,0.00" or "M/d/yyyy")</param>
		public SpecialFormat(int columnOrdinal, string format)
		{
			ColumnOrdinal = columnOrdinal;
			Format = format;
		}
	}

    public static class Utility
    {
        	private const string BaseKey = "spGetAnalyticsAll";
        	private const string SessionString = BaseKey + ":{0:0}:{1:0}:{2:MM/dd/yyyy}";

        //	public static void ClearAnalyticsAll()
        //	{
        //		if (HttpContext.Current == null || HttpContext.Current.Session == null)
        //			return;
        //		var session = HttpContext.Current.Session;
        //		var oldKey = session[BaseKey] as string;
        //		if (oldKey != null)
        //		{
        //			session.Remove(oldKey);
        //			session.Remove(BaseKey);
        //		}
        //	}

        [Transaction]
        public static DataTable[] GetAnalyticsAll(bool useCaching, int clientId, DateTime exitDate, int scenarioId, int capTableVersionId, AllClientData clientData = null)
        {

            HttpSessionState session = null;
            string newKey = null;
            string oldKey = null;

            //	If caching is allowed, check to see if results are cached (or previous results need to be cleaned up)
            if (useCaching)
            {
                if (HttpContext.Current != null)
                    session = HttpContext.Current.Session;

                newKey = string.Format(SessionString, clientId, scenarioId, exitDate);

                //	Cleanup last set of tables if the call was different
                if (session != null)
                {
                    oldKey = session[BaseKey] as string;
                    if (oldKey != null && oldKey != newKey)
                    {
                        var oldTables = session[oldKey] as DataTable[];
                        if (oldTables != null)
                            oldTables.ToList().ForEach(x => x.Dispose());
                        session.Remove(oldKey);
                    }
                }
            }

            //	Get results from session if allowed and they exist
            var data = useCaching && session != null ? session[newKey] as DataTable[] : null;
            if (data == null)
            {
                var ds = new AnalyticsCalculation.CalcProcedures(clientId, clientData, capTableVersionId).spGetAnalyticsAll(exitDate, scenarioId);
                ds.RemotingFormat = SerializationFormat.Binary;
                data = ds.Tables.Cast<DataTable>().ToArray();
                //	If using session, store the results
                if (useCaching && session != null)
                {
                    session[newKey] = data;
                    session[BaseKey] = newKey;
                }
            }
            return data;
        }

        /// <summary>
        /// Builds a tab-delimited format string for a ToString method (e.g. "{0}\t{1:M/d/yyyy}\t{2}\t{3:#,0.00}")
        /// </summary>
        /// <param name="count">Number of items to be formatted</param>
        /// <returns>Format String</returns>
        //public static string BuildFormatString(int count)
        //{
        //    return BuildFormatString(count, null);
        //}
        /// <summary>
        /// Builds a tab-delimited format string for a ToString method (e.g. "{0}\t{1:M/d/yyyy}\t{2}\t{3:#,0.00}")
        /// </summary>
        /// <param name="count">Number of items to be formatted</param>
        /// <param name="specialFormats">Items that have special formatting
        /// <example>
        /// (e.g. <c>new SpecialFormat(4, "M/d/yy"), new SpecialFormat(8, "#,0")</c> )
        /// </example>
        /// </param>
        /// <returns>Format String</returns>
        [Transaction]
        public static string BuildFormatString(int count, params SpecialFormat[] specialFormats)
        {
            Dictionary<int, string> formats = specialFormats == null
                ? new Dictionary<int, string>()
                : specialFormats.ToDictionary(k => k.ColumnOrdinal, v => v.Format);
            return string.Join("\t", Enumerable.Range(0, count).Select(r => "{" + r.ToString() + (formats.ContainsKey(r) ? ":" + formats[r] : "") + "}"));
        }

        [Transaction]
        public static string DecimalFormat(int decimalPlaces, bool useComma = false)
        {
            string format = "0." + new string('0', decimalPlaces);
            if (useComma)
                format = "#," + format;
            return format;
        }
    }
}