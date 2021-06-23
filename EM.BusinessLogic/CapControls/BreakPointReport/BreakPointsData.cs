using System;
using System.Collections.Generic;
using System.Data;
using EM.BusinessLogic.CapControls.Common.AnalyticsCalc;
using System.Globalization;
using EM.BusinessLogic.CapControls.ClientData;
using EM.BusinessLogic.CapControls.Enum;
using NewRelic.Api.Agent;
using EM.BusinessLogic.CapControls.DataProcedures;
using EM.BusinessLogic.Interfaces.Persistence;

namespace EM.BusinessLogic.CapControls
{
    public class BreakPointsData
    {
		public BreakPoints BP { get; set; }
		public DataTable Results = null;
		public bool CacheAnalyticsProc { get; set; }
		public bool isAPFApplied { get; set; }
		public bool isVestMultipleApplied { get; set; }

        public BreakPointsData()
        {
        }

		public BreakPointsData(BreakPointsParams prms, bool loadData, bool cacheAnalyticsProc = false, ICapControlsRepository repo = null)
        {
			CacheAnalyticsProc = cacheAnalyticsProc;
            if (prms.CheckValidation())
                if (loadData)
	                LoadData(prms, repo);
        }

		[Trace]
		private void LoadData(BreakPointsParams prms, ICapControlsRepository repo = null)
        {
			BP = new BreakPoints() { CacheAnalyticsProc = CacheAnalyticsProc };
			BP.ClientID = (int)prms.ClientID;
			BP.ScenarioID = -99;
			BP.SkipProRata = false;
            BP.CapControlsRepository = repo;

			BP.CloseDate = (DateTime)prms.ExitDate;

			AllClientData clientData = new AllClientData(BP.ClientID,repo);
			clientData.exitDateForReport = (DateTime)prms.ExitDate;

			BP.FindBreakPoints(clientData, prms.CapTableVersionID);
			BuildDT();
        }

		[Trace]
		private void BuildDT()
		{
			Dictionary<string, bool> dups = new Dictionary<string,bool> ();

			Results = new DataTable();
			Results.Locale = CultureInfo.CurrentCulture;
			Results.Columns.Add(new DataColumn("EV", Type.GetType("System.Decimal")));
			Results.Columns.Add(new DataColumn("PPS", Type.GetType("System.Decimal")));
			Results.Columns.Add(new DataColumn("SeriesName", Type.GetType("System.String")));
			Results.Columns.Add(new DataColumn("Description", Type.GetType("System.String")));
			Results.Columns.Add(new DataColumn("IsAPFApplied", Type.GetType("System.Boolean")));
			Results.Columns.Add(new DataColumn("IsVestMultipleApplied", Type.GetType("System.Boolean")));

			DataRow row = null;

			if (BP.CatastrophicDatafailure)
			{
				row = Results.NewRow();
				row["EV"] = 0;
				row["SeriesName"] = "";
				row["Description"] = "No convertible break points were found." ;
				row["PPS"] = 0;
				Results.Rows.Add(row);

				return;
			}
			foreach (SeriesBreakPoint sbp in BP.AllBreakPoints)
			{
				string dupKey = "";

				row = Results.NewRow();
                row["EV"] = Math.Round (sbp.EV, 0);
				row["SeriesName"] = sbp.SeriesName;
				row["IsAPFApplied"] = sbp.IsAPFApplied;
				row["IsVestMultipleApplied"] = sbp.IsVestMultipleApplied;

				dupKey = sbp.EV.ToString() + sbp.SeriesKey;

				string desc = "";

				// Setup the description
				if (sbp.BPType == BreakPointTypes.DebtPaid)
					desc = "Principal and and interest paid in full";
				else if (sbp.BPType == BreakPointTypes.ProRata)
					desc = "Start of Pro-Rata allocation";
				else if (sbp.BPType == BreakPointTypes.Liquidation)
					desc = "Liquidation:  Receives full preference plus dividends if declared";
				else if (sbp.BPType == BreakPointTypes.Redemption)
					desc = "Preferred Series is redeemable";
				else if (sbp.BPType == BreakPointTypes.ConvertExercise)
				{
					// We have an exercise to something
					if (BP.SeriesShares.ContainsKey(sbp.SeriesKey))
					{
						decimal price = 0;

						if (sbp.SeriesKey.IndexOf('|') > 0)
						{
							price = Convert.ToDecimal(sbp.SeriesKey.Substring(sbp.SeriesKey.IndexOf('|') + 1));
						}

						if (sbp.IssueType == SecurityIssueTypes.OptionPlan)
							desc = "Options convert into common stock";
						else if (sbp.IssueType == SecurityIssueTypes.Warrant)
							desc = "Warrants convert into common stock";
						else if (sbp.IssueType == SecurityIssueTypes.ConDebt)
							desc = "Debts convert into common stock";
					}
					if (BP.SeriesPrefWar.ContainsKey(sbp.SeriesKey))
					{
						desc = "Warrants convert into preferred stock";
					}
					if (BP.SeriesPrefDebt.ContainsKey(sbp.SeriesKey))
					{
						desc = "Debts convert into preferred stock";
					}
				}
				else if (sbp.BPType == BreakPointTypes.ConvertBelowCap)
				{
					desc = "Converts into common stock and receives full liquidation preference below the participation cap";
				}
				else if ((sbp.BPType == BreakPointTypes.CapTotal) || (sbp.BPType == BreakPointTypes.CapTotalPlusDiv))
				{
					desc = "Converts into common stock and the liquidation preference is partially capped";
				}
				else if ((sbp.BPType == BreakPointTypes.CapConvert) || (sbp.BPType == BreakPointTypes.CapConvertPlusDiv) )
				{
					desc = "Converts into common stock and the liquidation preference is fully capped";
				}
				else if (sbp.BPType == BreakPointTypes.Convert)
				{
					desc = "Converts into common stock";

					if (BP.SeriesPrefWar.ContainsKey(sbp.SeriesKey))
					{
						desc = "Warrants previously converted into preferred stock convert into common stock";
					}
					if (BP.SeriesPrefDebt.ContainsKey(sbp.SeriesKey))
					{
						desc = "Debt previously converted into preferred stock convert into common stock";
					}
				}
				row["Description"] = desc;

				dupKey += desc;

                if (BP.AggBreakPoints.ContainsKey(sbp.EV))
                    row["PPS"] = BP.AggBreakPoints[sbp.EV].PriceCommon;
                else
                    row["PPS"] = 0;

				if (!dups.ContainsKey(dupKey))
				{
					Results.Rows.Add(row);
					dups.Add(dupKey, true);
				}

			} //foreach Document
		}

		#region ICapReportData Members
		[Transaction]
		public void RefreshData(object prms)
        {
            LoadData((BreakPointsParams) prms);
        }

        #endregion
    }
}
