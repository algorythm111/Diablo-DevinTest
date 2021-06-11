using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace EM.BusinessLogic.CapControls.Common
{
    public class Seniority
	{
		public const byte DefaultSeniority = 1;
		public int ClientID { get; set; }
		public string SecuritySeriesID { get; set; }
		public string SeriesName { get; set; }
		public byte SeniorityLevel { get; set; }
		public string SeniorityDescription { get; set; }
		public bool Overridden { get; set; }
		public bool Proposed { get; set; }
		public bool MarkAsDelete { get; set; }

		public Seniority(int clientID, string securitySeriesID, string seriesName, byte seniorityLevel, bool overridden, bool proposed)
		{
			ClientID = clientID;
			SecuritySeriesID = securitySeriesID;
			SeriesName = seriesName;
			SeniorityLevel = seniorityLevel;
			Overridden = overridden;
			Proposed = proposed;
		}

		[Transaction]
		public static byte GetSeniorityForSeries(int clientID, string securitySeriesID, int? scenarioID)
		{
			Dictionary<string, object> paramList = new Dictionary<string, object>();
			paramList.Add("@nClientID", clientID);
			paramList.Add("@nSecuritySeriesID", securitySeriesID);
			if (scenarioID != null)
				paramList.Add("@nScenarioID", scenarioID);

			using (DataTable dt = (new DataAccess()).ReturnRecordset("spGetSeriesSeniority", paramList))
			{
				return Convert.ToByte(dt.Rows[0]["seniority"]);
			}
		} //GetSeniorityForSeries
	
	}
    public static class SeniorityExtensions
    {
        /// <summary>
        /// Renumbers the seniority levels and sets the descriptions
        /// </summary>
        [Transaction]
        public static IEnumerable<Seniority> Renumber(this IEnumerable<Seniority> items)
        {
            const string PariPassu = "Pari Passu";
            string AndPariPassu = $" and {PariPassu}";

            //	If there are no items, return the empty list
            if (!items.Any())
                return items;

            byte level = 0;
            byte previous = byte.MaxValue;

            //	Sort and materialize (if all operations are applied to items, the updates don't always take)
            var ordered = items.Select((item, ord) => new { item, ord })
                .OrderBy(s => s.item.SeniorityLevel)
                .ThenBy(s => s.ord) // for pari passu keep existing order (ord)
                .Select(s => s.item)
                .ToList();

            //	Renumber
            ordered.ForEach(s =>
            {
                if (s.SeniorityLevel != previous)
                {
                    previous = s.SeniorityLevel;
                    level++;
                }
                s.SeniorityLevel = level;
            });

            //	Get min/max and counts
            int minSeniorityValue = ordered.Min(m => m.SeniorityLevel);
            int maxSeniorityValue = ordered.Max(m => m.SeniorityLevel);
            var seniorityCounts = ordered.GroupBy(m => m.SeniorityLevel).ToDictionary(k => k.Key, v => v.Count());

            // Loop through and set the seniority description
            // This code was modeled after the T-SQL logic in spGetSeriesPreferredSeniority
            ordered.ForEach(sen =>
            {
                if (sen.SeniorityLevel == minSeniorityValue)
                    sen.SeniorityDescription = $"{sen.SeniorityLevel} - Highest Seniority{(seniorityCounts[sen.SeniorityLevel] > 1 ? AndPariPassu : string.Empty)}";
                else if (sen.SeniorityLevel == maxSeniorityValue)
                    sen.SeniorityDescription = $"{sen.SeniorityLevel} - Lowest Seniority{(seniorityCounts[sen.SeniorityLevel] > 1 ? AndPariPassu : string.Empty)}";
                else if (seniorityCounts[sen.SeniorityLevel] > 1)
                    sen.SeniorityDescription = $"{sen.SeniorityLevel} - Pari Passu";
                else
                    sen.SeniorityDescription = $"{sen.SeniorityLevel} - Next Seniority";
            });
            return ordered;
        }
             

        /// <summary>
        /// Adds a new Seniority item to the dictionary with the highest seniority (moving everything else down).
        /// </summary>
        [Transaction]
        public static Dictionary<string, Seniority> AddToTop(this Dictionary<string, Seniority> seniority, Seniority newItem)
        {
            if (!seniority.ContainsKey(newItem.SecuritySeriesID))
            {
                newItem.SeniorityLevel = Seniority.DefaultSeniority;
                seniority.Values.Renumber().ToList().ForEach(v => v.SeniorityLevel++);
                seniority.Add(newItem.SecuritySeriesID, newItem);
                seniority.Values.Renumber();
            }
            return seniority;
        }

    }
}