using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using EM.BusinessLogic.CapControls.Common.Auditing;
using EM.BusinessLogic.CapControls.Enum;
using NewRelic.Api.Agent;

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

		/*
		[Transaction]
		public void Save(int? ScenarioID, Guid userId)
		{
			DataAccess da = new DataAccess();
			Dictionary<string, object> paramList = new Dictionary<string, object>();

			paramList.Add("@nClientID", ClientID);
			paramList.Add("@nSecuritySeriesID", SecuritySeriesID);
			paramList.Add("@nSeniority", SeniorityLevel);

			if (ScenarioID != null)
				paramList.Add("@nScenarioID", (int)ScenarioID);

			// If this is not for a scenario and there is a security series id, then log the seniority change
			if (ScenarioID == null && SecuritySeriesID > 0)
			{
				LogSeniorityChange(userId);
			}

			da.ExecuteQuery("spEditSeniority", paramList, false);
		}
		*/

		/*
		[Trace]
		private void LogSeniorityChange(Guid userId)
		{
			try
			{
				SecuritySeriesInformation originalSeries = new SecuritySeriesInformation() { ClientID = ClientID, SecuritySeriesID = SecuritySeriesID };
				//originalSeries.Load(SecuritySeriesID, null, CapControlsState.CurrentCapTableVersion.VersionID);
				originalSeries.Load(SecuritySeriesID, null, 0);

				if (originalSeries.Seniority != SeniorityLevel)
				{
					AuditLog log = new AuditLog(ClientID, userId, AuditLogTypes.ModifySecuritySeries, AuditLogParentTypes.SecuritySeries) { ParentObjectDescription = SeriesName, ParentObjectId = SecuritySeriesID };

					AuditLogDetail detail = new AuditLogDetail() { DetailTypeMnemonic = AuditDetailTypes.Seniority };
					detail.SetValues(originalSeries.Seniority.ToString(), SeniorityLevel.ToString());
					log.AuditDetails.Add(detail);
					//log.CapTableVersionId = CapControlsState.CurrentCapTableVersion.VersionID;
					log.CapTableVersionId = 0;
					AuditLogHelper.AddAuditLog(log.ClientId, log.AuditUserId, log);
				}
			}
			catch (Exception ex)
			{
				CapWebHelper.SendExceptionEmail(ex);
			}
		}
		*/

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

		[Transaction]
		public static Dictionary<string, Seniority> GetScenarioSeriesSeniority(int clientId, int? scenarioId, OutcomeScenarioForReports os, Dictionary<string, Seniority> seriesSeniority)
		{
			if (seriesSeniority == null)
				seriesSeniority = new Dictionary<string, Seniority>();

			seriesSeniority.Values.ToList().ForEach(sen => sen.MarkAsDelete = true);

			// For each preferred security series and override in the scenario, make sure we have a
			// record in the seniority collection
			//foreach (SecuritySeriesOverride sso in os.GetSecuritySeriesOverrideDisplayList())
			//{
			//	if (sso.SecurityType == SecurityIssueTypes.PreferredStock || sso.SecurityType == SecurityIssueTypes.PreferredUnits)
			//	{
			//		bool isOverride = (sso.OverrideID != null);
			//		int securitySeriesID = (isOverride) ? (int)sso.OverrideID : sso.OriginalID;
			//		string seriesName = (isOverride && sso.OverrideName != null) ? sso.OverrideName : sso.OriginalName;

			//		// Add a new record
			//		if (!seriesSeniority.ContainsKey(securitySeriesID))
			//		{
			//			byte seniority = GetSeniorityForSeries(clientId, securitySeriesID, scenarioId);

			//			Seniority sen = new Seniority(clientId, securitySeriesID, seriesName, seniority, isOverride, false);
			//			seriesSeniority.Add(sen.SecuritySeriesID, sen);
			//		}
			//		// Update the existing record
			//		else
			//		{
			//			Seniority sen = seriesSeniority[securitySeriesID];
			//			sen.SeriesName = seriesName;
			//			sen.Overridden = isOverride;
			//			sen.MarkAsDelete = false;
			//		}
			//	}
			//}

			// For each preferred proposed series in the scenario, make sure we have a
			// record in the seniority collection
			foreach (ProposedSeries ps in os.GetProposedSeriesDisplayList())
			{
				if (ps.SecurityType == SecurityIssueTypes.PreferredStock || ps.SecurityType == SecurityIssueTypes.PreferredUnits)
				{
					// Add a new record
					if (!seriesSeniority.ContainsKey(ps.SecuritySeriesID))
					{
						byte seniority = GetSeniorityForSeries(clientId, ps.SecuritySeriesID, scenarioId);

						Seniority sen = new Seniority(clientId, ps.SecuritySeriesID, ps.SeriesName, seniority, false, true);
						seriesSeniority.Add(sen.SecuritySeriesID, sen);
					}
					// Update the existing record
					else
					{
						Seniority sen = seriesSeniority[ps.SecuritySeriesID];
						sen.SeriesName = ps.SeriesName;
						sen.MarkAsDelete = false;
					}
				}
			}

			seriesSeniority.Values.Renumber();
			return seriesSeniority;
		} //GetScenarioSeriesSeniority

		[Transaction]
		public static void DeleteScenarioSeniority(int clientId, int scenarioId)
		{
			Dictionary<string, object> paramList = new Dictionary<string, object>() { { "@nClientID", clientId }, { "@nScenarioID", scenarioId } };
			(new DataAccess()).ExecuteQuery("spDeleteOutcomeScenarioSeniority", paramList, false);
		}

		[Transaction]
		public static Dictionary<string, Seniority> CreateSeniorityDictionary(int childClientId, bool inScenarioWizard, int? scenarioID, int capTableVersionId)
		{
			return CreateSeniorityDictionary(true, childClientId, inScenarioWizard, scenarioID, false, null, false, false, Guid.Empty, capTableVersionId);
		}

		[Transaction]
		public static Dictionary<string, Seniority> CreateSeniorityDictionary(int childClientId, bool inScenarioWizard, int? scenarioID, bool isCreate, string currentSeriesName, bool currentSeriesIsOverride, bool currentSeriesIsProposed, Guid currentSeriesGUID, int capTableVersionId)
		{
			return CreateSeniorityDictionary(false, childClientId, inScenarioWizard, scenarioID, isCreate, currentSeriesName, currentSeriesIsOverride, currentSeriesIsProposed, currentSeriesGUID, capTableVersionId);
		}

		[Trace]
		private static Dictionary<string, Seniority> CreateSeniorityDictionary(bool createDictionaryOnly, int childClientId, bool inScenarioWizard, int? scenarioID, bool isCreate, string currentSeriesName, bool currentSeriesIsOverride, bool currentSeriesIsProposed, Guid currentSeriesGUID, int capTableVersionId)
		{
			Dictionary<string, Seniority> seriesSeniority = null;
			var Session = HttpContext.Current.Session;

			if (inScenarioWizard)
				// Load existing cache so we don't lose seniority values from the last
				// time we opened the seniority window in this scenario.
				seriesSeniority = GetScenarioSeriesSeniority(childClientId, scenarioID, (OutcomeScenarioForReports)Session["OSWizScenario"], (Dictionary<string, Seniority>)Session["SeriesSeniority"]);
			else
				seriesSeniority = new DataAccess().ReturnRecordset("spGetSeriesPreferredSeniority", new Dictionary<string, object>() { { "@nClientID", childClientId }, { "@capTableVersionId", capTableVersionId } }).GetRows()
					.Select(r => new Seniority(
						childClientId,
						r.GetColumn<string>("securitySeriesID"),
						r.GetColumn<string>("seriesName"),
						r.GetColumn<byte>("seniority"),
						r.GetColumn<bool>("overriden"),
						r.GetColumn<bool>("proposed"))
					).ToDictionary(k => k.SecuritySeriesID, v => v);

			//	If we just need the dictionary (no add, no moving down, etc. renumber and return)
			if (createDictionaryOnly)
			{
				seriesSeniority.Values.Renumber();
				return seriesSeniority;
			}

			// Add a dummy record if we're creating a new security series in the wizard. We need to show
			// this series in the grid, but the database call didn't return any data for it.
			if (isCreate)
			{
				// Update the existing record (so we don't lose the seniority value)
				if (seriesSeniority.ContainsKey(SecuritySeriesInformation.NewSecuritySeriesId))
				{
					Seniority sen = seriesSeniority[SecuritySeriesInformation.NewSecuritySeriesId];
					//	Name, Overridden, and Proposed are required by "Adjust Seniority View grid (SeniorityView.aspx)"
					sen.SeriesName = currentSeriesName;
					sen.Overridden = currentSeriesIsOverride;
					sen.Proposed = currentSeriesIsProposed;
					sen.MarkAsDelete = false;
				}
			}

			// Update the record for the current series in the wizard with information from the query string.
			// This information allows the grid to reflect any name changes the user has made, but not yet
			// saved to the database.
			if (!isCreate && currentSeriesGUID != Guid.Empty && !string.IsNullOrWhiteSpace(currentSeriesName))
			{
				// Get the ID of the series currently open in the wizard
				SecuritySeriesInformation ssi = new SecuritySeriesInformation();
				ssi.ClientID = childClientId;
				ssi.Load(currentSeriesGUID, capTableVersionId: capTableVersionId);

				//	Name, Overridden, and Proposed are used by "Adjust Seniority View grid (SeniorityView.aspx)"
				if (seriesSeniority.ContainsKey(ssi.SecuritySeriesID))
				{
					seriesSeniority[ssi.SecuritySeriesID].SeriesName = currentSeriesName;
					seriesSeniority[ssi.SecuritySeriesID].Overridden = currentSeriesIsOverride;
					seriesSeniority[ssi.SecuritySeriesID].Proposed = currentSeriesIsProposed;
				}
			}

			// Update the seniority descriptions based on their seniority value
			seriesSeniority.Values.Renumber();

			return seriesSeniority;
		}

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
		
        /*
        /// <summary>
		/// Saves all non-zero items
		/// </summary>
		[Transaction]
		public static void Save(this IEnumerable<Seniority> items, Guid userId, int? scenarioId = null)
		{
			// Save all the records but the new security series. We have to wait until we know the security series ID
			// to save that record.
			items.Renumber().Where(item => item.SecuritySeriesID != 0).ToList()
				.ForEach(item => item.Save(scenarioId, userId));
		}
		*/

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