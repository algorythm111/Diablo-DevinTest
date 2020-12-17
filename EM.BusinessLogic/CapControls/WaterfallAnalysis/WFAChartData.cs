using EM.BusinessLogic.CapControls.Common;
using EM.BusinessLogic.CapControls.DataProcedures;
using EM.BusinessLogic.CapControls.Enum;
using EM.BusinessLogic.Interfaces.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace EM.BusinessLogic.CapControls.WaterfallAnalysis
{
	public static class SessionKeys
	{
		public const string ClientID = "ClientID";
		//	NOTE: Be sure to clean-up all of these keys in Page_Load (except ClientID)
		public const string BreakPointInfo = "WFAChart_BreakPointInfo";
		public const string Investors = "WFAChart_Investors";
		public const string Controlled = "WFAChart_Controlled";
		public const string SelectedIds = "SelectedIds";
		public const string SelectedColors = "SelectedColors";
		public const string MinValue = "MinValue";
		public const string MaxValue = "MaxValue";
	}
	public class WFAChartData
    {
		/// <summary>
		/// Returns the required data for a Waterfall Analysis chart
		/// </summary>
		/// <param name="scenarioID">Scenario unique identifier</param>
		/// <param name="exitDate">Exit date</param>		
		/// <param name="startEV">Starting Enterprise Value</param>
		/// <param name="endEV">Ending Enterprise Value</param>
		/// <param name="incCB">True to show Gross Proceeds</param>
		/// <param name="newSEV">New calculated Starting Enterprise Value</param>
		/// <param name="newEEV">New calculated Ending Enterprise Value</param>
		/// <param name="points"># of points to plot</param>
		/// <param name="increment">Value of point increment</param>
		public List<WaterfallAnalysis> GetChartData(int companyId, int scenarioID, DateTime exitDate, decimal startEV, decimal endEV, bool incCB, decimal newSEV, decimal newEEV, int points, ICapControlsRepository capControlsRep)
		{
			try
			{
				bool validScenario = scenarioID > 0;//!string.IsNullOrEmpty(scenarioGUID) && Guid.Parse(scenarioGUID) != Guid.Empty;
				
				int? pointPrm = points > 0 ? (int?)points : null;
				decimal? incrPrm = /*increment > 0 ? (decimal?)increment :*/ null;

				int clientId = companyId;
				var clientData = GetWfaClientData(clientId, capControlsRep);

				decimal rangeEnd = /*zoomed ? 0.5m :*/ 1m;
				IEnumerable<ChartSeries> data;
				//if (plotByBreakPoint)
				//{
				//	var values = breakPoints.Select(bp => bp.EV).OrderBy(ev => ev).Distinct().ToArray();
				//	data = MultiOverEV_SLGetDataByEnterpriseValues(true, values, startEV, endEV, exitDate, incCB, false, clientData).SeriesData;
				//}
				//else

				if (validScenario)
					//calcEngine = new CapTableAnalyticsCalcEngine(companyId, scenarioId, capControlsRep);
					//AllClientData clientData = new AllClientData(capControlsRep);
					data = MultiOverEV_SLGetData(clientId, 0, rangeEnd, startEV, endEV, scenarioID, incCB, newSEV, newEEV, exitDate, 0, true, pointPrm, incrPrm, false, null, clientData);
				else
					data = MultiOverEV_SLGetDataByDate(0, rangeEnd, startEV, endEV, exitDate, incCB, newSEV, newEEV, true, pointPrm, incrPrm, false, clientData);

				//	Get unique CalcDesc and IntoDesc
				var calcDescDict = data.SelectMany(series => series.Data.Select(d => d.CalcDesc)).Where(cd => !string.IsNullOrEmpty(cd)).Distinct(StringComparer.OrdinalIgnoreCase)
					.Select((cd, i) => new { cd, i }).ToDictionary(k => k.cd, v => v.i, StringComparer.OrdinalIgnoreCase);
				var calcDescs = calcDescDict.Keys.ToArray();

				var intoDescDict = data.SelectMany(series => series.Data.Select(d => d.IntoDesc)).Where(id => !string.IsNullOrEmpty(id)).Distinct(StringComparer.OrdinalIgnoreCase)
					.Select((id, i) => new { id, i }).ToDictionary(k => k.id, v => v.i, StringComparer.OrdinalIgnoreCase);
				var intoDescs = intoDescDict.Keys.ToArray();

				//	I get the list of Enterprise values from the first series (and convert to an array)
				var categories = data.First().Data.Select(d => d.EV).ToArray();
				//	Now I convert the series to a format the chart can use


				List<WaterfallAnalysis> WFAData = new List<WaterfallAnalysis>();
				WaterfallAnalysis WFASeriesData = new WaterfallAnalysis();
				foreach(ChartSeries series in data)
				{
					WFASeriesData.SeriesName = series.Name;
					WFASeriesData.Liquidation = data.First().LastLiq;

					List<SeriesData> SeriesData = new List<SeriesData>();
					SeriesData s = new SeriesData();
					foreach (ChartData cd in series.Data)
                    {
						s.Outcome = cd.Val;
						s.EnterpriseValue = cd.EV;
						s.InvCostBasis = cd.InvCostBasis;
						s.PricePerShare = cd.PPS;
						s.FromCon = cd.FromCon;
						s.FromWar = cd.FromWar;
						s.Shares = cd.Shares;
						s.TotalShares = cd.TotalShares;
						s.Mult = cd.Mult;
						SeriesData.Add(s);
                    }
					WFASeriesData.SeriesData = SeriesData;
					WFAData.Add(WFASeriesData);
				}
				return WFAData;
				
				//var allSeries = data.Select(series => new
				//{
				//	name = series.Name,
				//	guid = series.SeriesGUID,
				//	series.Type,
				//	series.SecType,
				//	data = series.Data.Select(d => new
				//	{
				//		y = d.Val,
				//		cd = !string.IsNullOrEmpty(d.CalcDesc) ? calcDescDict[d.CalcDesc] : -1,
				//		d.EV,
				//		d.InvCostBasis,
				//		d.FromCon,
				//		d.FromWar,
				//		id = !string.IsNullOrEmpty(d.IntoDesc) ? intoDescDict[d.IntoDesc] : -1,
				//		d.PPS,
				//		d.Shares,
				//		d.TotalShares,
				//		d.Mult
				//	}).ToArray()
				//}).ToArray();

				////	If breakpoints are not needed, clear the array (the code that uses it will create empty arrays)
				////if (!getBreakPoints && !plotByBreakPoint)
				//var breakPoints = new BreakPoint[0];

				////	Get Breakpoint Data
				//var bpd = ConvertBreakPoints(breakPoints);
				//int f = 0;
				//var bpArray = bpd[f++];
				//var bpDescs = bpd[f++];
				//var bpSeries = bpd[f++];

				////	Get the first data item
				//decimal liq = /*plotByBreakPoint ? 0m : */data.First().LastLiq;

				////	Categories, Series, CalcDesc, IntoDesc, Start EV, End EV, breakpoints, bp desc, bp series, liquidation range
				//return new object[] { categories, allSeries, calcDescs, intoDescs, categories.First(), categories.Last(), bpArray, bpDescs, bpSeries, liq };
			}
			catch (Exception ex)
			{
				/*CapWebHelper.HandlePageMethodError(ex);*/
				throw;
			}
		}

		internal static List<ChartSeries> MultiOverEV_SLGetData(int clientId, decimal rStart, decimal rEnd, decimal sEV, decimal eEV, int scenarioID, bool incCB, decimal newSEV, decimal newEEV, DateTime? exitDate, int capTableVersionId,
			bool cacheAnalyticsProc = false, int? points = null, decimal? increment = null, bool showControl = false, decimal[] enterpriseValues = null, AllClientData clientData = null)
		{

			if (points.HasValue && increment.HasValue)
				throw new ArgumentException("Provide ONLY number of points OR increment value, not both.");
			else if (!points.HasValue && !increment.HasValue)
				points = 50;
			else if (points.HasValue && points.Value < 2)
				points = 2;
			else if (increment.HasValue && increment.Value > eEV)
				increment = eEV;

			//if (clientData == null)
			//	clientData = GetWfaClientData(clientId, capControlsRep);

			Dictionary<int, SecuritySeriesInformation> FromList = new Dictionary<int, SecuritySeriesInformation>();
			Dictionary<int, SecuritySeriesInformation> TargetList = new Dictionary<int, SecuritySeriesInformation>();

			bool validScenario = scenarioID > 0; // !string.IsNullOrEmpty(scenarioGUID) && scenarioGUID != Guid.Empty.ToString();
			//	Validate parameters
			if (!validScenario && !exitDate.HasValue)
				throw new ArgumentException("Either a valid scenario or an exit date must be supplied");

			// Build new prms object
			MultiOutcomeOverEVParams prms = new MultiOutcomeOverEVParams();
			prms.ClientID = clientId;
			OutcomeScenarioForReports os = validScenario
				? new OutcomeScenarioForReports((int)prms.ClientID, scenarioID, false, clientData)
				: new OutcomeScenarioForReports((int)prms.ClientID, -99, false, clientData) { CloseDate = exitDate.Value };

			if (validScenario && exitDate.HasValue)
				os.CloseDate = exitDate.Value;

			// Load msd
			MultiScenarioData msd = new MultiScenarioData();
			msd.ScenarioID = (int)os.ScenarioID;
			msd.SeriesList = new List<int>();
			msd.SeriesList.AddRange(new PreferredSeriesMultiEVProcData(prms.ClientID.Value, clientData).spGetPreferredSeriesMultiEV(os.ScenarioGUID).Select(d => d.SecuritySeriesID));

			prms.ScenarioList.Add(msd);
			prms.StartEV = sEV;
			prms.EndEV = eEV;
			prms.EVIncrement = increment ?? (prms.EndEV - prms.StartEV) / points;
			prms.IncludeCB = incCB;
			prms.IsWidget = false;
			prms.ClientInfo = new ClientInformation(clientId);
			prms.CloseDate = exitDate;

			if ((rStart != 0) || (rEnd != 1))
			{
				//decimal diff = eEV - sEV;
				//prms.StartEV = (diff * rStart) + sEV;
				//prms.EndEV = (diff * rEnd) + sEV;

				prms.StartEV = newSEV;
				prms.EndEV = newEEV;
				prms.EVIncrement = increment ?? (prms.EndEV - prms.StartEV) / points;
			}

			//	WiCalc.RunCalc will be in here (GetData() pd.ThreadRunner)
			MultiOutcomeOverEVData data = new MultiOutcomeOverEVData(prms, true, showControl, cacheAnalyticsProc, enterpriseValues, clientData);

			// Add Data
			short j = 0;
			List<ChartSeries> series = new List<ChartSeries>();

			// Find max series inside all outcomes inside all scenarios
			foreach (OutcomeOverEVData oed in data.Results)
			{
				int maxOED = 0;
				// Find max series inside all outcomes
				List<TAEVItem> maxOut = oed.AllOutcomes[oed.MaxOutList].Outcomes;
				List<TAEVItem> maxOutOT = oed.AllOutcomes[oed.MaxOutList].Other;

				var sec = maxOut.Where(r => r.Type == TAEVTypes.SecuritySeries).ToList();
				var inv = maxOut.Where(r => r.Type == TAEVTypes.Investor).ToList();

				// Setup series
				int otherStart = 0;
				foreach (TAEVItem row in sec)
				{
					if (oed.MS.SeriesList.Contains(row.SeriesID))
					{
						string seriesName;

						SecuritySeriesInformation ssi = new SecuritySeriesInformation();
						ssi.ClientID = (int)prms.ClientID;
						ssi.SecuritySeriesID = row.SeriesID;
						ssi.Load(ssi.SecuritySeriesID, clientData);

						if (data.Results.Count > 1)
							seriesName = oed.ScenarioName + "-" + row.Description;
						else
							seriesName = ssi.SeriesName;

						ChartSeries cs = new ChartSeries();
						cs.SecType = Convert.ToByte(ssi.IssueTypeID);
						cs.Name = seriesName;
						cs.Data = new List<ChartData>();
						cs.Color = ReportHelper.NextColor(j, out j);
						cs.SEV = (decimal)prms.StartEV;
						cs.EEV = (decimal)prms.EndEV;
						cs.LastLiq = oed.LastLiq;

						cs.SeriesGUID = ssi.SecuritySeriesGUID.ToString();
						cs.SeriesId = ssi.SecuritySeriesID;

						series.Add(cs);
						otherStart++;
						maxOED++;
					}
				}

				var investors = inv.Select(r => new ChartSeries()
				{
					Name = r.Description,
					Data = new List<ChartData>(),
					Color = r.Color,
					SEV = prms.StartEV.Value,
					EEV = prms.EndEV.Value,
					LastLiq = oed.LastLiq,
					SeriesGUID = r.UniqueID.ToString(),
					Type = TAEVTypes.Investor
				}).ToList();

				if (investors.Count > 0)
				{
					series.AddRange(investors);
					otherStart += investors.Count;
					maxOED += investors.Count;
				}

				foreach (TAEVItem row in maxOutOT)
				{
					if (oed.MS.OtherList.Contains(row.UniqueID))
					{
						SecuritySeriesInformation ssi = new SecuritySeriesInformation();
						ssi.ClientID = (int)prms.ClientID;
						ssi.SecuritySeriesID = row.SeriesID;
						ssi.Load(ssi.SecuritySeriesID, clientData);

						string seriesName;

						if (data.Results.Count > 1)
							seriesName = oed.ScenarioName + "-" + row.Description;
						else
							seriesName = ssi.SeriesName;

						ChartSeries cs = new ChartSeries();
						cs.SecType = Convert.ToByte(ssi.IssueTypeID);
						cs.Name = seriesName;
						cs.Data = new List<ChartData>();
						cs.Color = ReportHelper.NextColor(j, out j);
						cs.SEV = (decimal)prms.StartEV;
						cs.EEV = (decimal)prms.EndEV;

						cs.SeriesGUID = ssi.SecuritySeriesGUID.ToString();
						cs.SeriesId = ssi.SecuritySeriesID;

						series.Add(cs);
						maxOED++;
					}
				}

				oed.otherStart = otherStart;
				oed.MaxVisible = maxOED;
			}

			int loopInc = 0;
			foreach (OutcomeOverEVData oed in data.Results)
			{
				// Find max series inside all outcomes
				List<TAEVItem> maxOut = oed.AllOutcomes[oed.MaxOutList].Outcomes;
				List<TAEVItem> maxOutOT = oed.AllOutcomes[oed.MaxOutList].Other;
				int otherStart = oed.otherStart;
				int evLoop = 0;

				foreach (OutcomesOverEVItem ov in oed.AllOutcomes)
				{
					int loop = 0 + loopInc;
					// Loop through each series list
					foreach (TAEVItem t in maxOut.Where(i => i.Type == TAEVTypes.SecuritySeries))
					{
						if (oed.MS.SeriesList.Contains(t.SeriesID))
						{
							bool fromWar = false;
							bool fromCon = false;

							foreach (TAEVItem row in ov.Outcomes)
							{
								if (t.UniqueID == row.UniqueID)
								{
									string intoDesc = "";

									if (row.FromID != null)
									{
										SecuritySeriesInformation ssiFrom = GetFromSSI((int)row.FromID, FromList, (int)prms.ClientID, clientData);
										SecuritySeriesInformation ssiTarget = GetTargetSSI(((ssiFrom.IssueTypeID != SecurityIssueTypes.Warrant) ? (int)ssiFrom.DebtConvertSeriesID : ssiFrom.WarrantTargetSeriesID), TargetList, (int)prms.ClientID, clientData);
										//ssiTarget.ClientID = (int)prms.ClientID;
										ssiTarget.SecuritySeriesID = (ssiFrom.IssueTypeID != SecurityIssueTypes.Warrant) ? (int)ssiFrom.DebtConvertSeriesID : ssiFrom.WarrantTargetSeriesID;
										//ssiTarget.Load(ssiTarget.SecuritySeriesID);

										intoDesc = ssiTarget.SeriesName;

										fromWar = ssiFrom.IssueTypeID == SecurityIssueTypes.Warrant;
										fromCon = ssiFrom.IssueTypeID == SecurityIssueTypes.ConDebt;
									}

									series[loop].Data.Add(new ChartData((decimal)oed.AllEV[evLoop], Convert.ToDecimal(row.Amount), row.CalcDesc, (decimal)row.Shares, row.TotalShares, ((row.PPS < 0) ? 0 : row.PPS), intoDesc, fromWar, fromCon));
									break;
								}
							}
							loop++;
						}
					}

					maxOut.Where(i => i.Type == TAEVTypes.Investor).ToList().ForEach(i =>
					{
						var r = ov.Outcomes.Where(o => o.UniqueID == i.UniqueID).First();
						series[loop].Data.Add(new ChartData(oed.AllEV[evLoop], r.Amount, r.CalcDesc, r.Shares.Value, r.TotalShares, r.PPS, r.Description, false, false) { InvCostBasis = r.InvCostBasis });
						loop++;
					});

					loop = otherStart + loopInc;
					foreach (TAEVItem row in ov.Other)
					{
						if (oed.MS.OtherList.Contains(row.UniqueID))
						{
							bool fromWar = false;
							bool fromCon = false;

							string intoDesc = "";

							if (row.FromID != null)
							{
								SecuritySeriesInformation ssiFrom = GetFromSSI((int)row.FromID, FromList, (int)prms.ClientID, clientData);
								SecuritySeriesInformation ssiTarget = GetTargetSSI(((ssiFrom.IssueTypeID != SecurityIssueTypes.Warrant) ? (int)ssiFrom.DebtConvertSeriesID : ssiFrom.WarrantTargetSeriesID), TargetList, (int)prms.ClientID, clientData);

								//								SecuritySeriesInformation ssiTarget = new SecuritySeriesInformation();
								//ssiTarget.ClientID = (int)prms.ClientID;
								ssiTarget.SecuritySeriesID = (ssiFrom.IssueTypeID != SecurityIssueTypes.Warrant) ? (int)ssiFrom.DebtConvertSeriesID : ssiFrom.WarrantTargetSeriesID;
								//ssiTarget.Load(ssiTarget.SecuritySeriesID);

								intoDesc = ssiTarget.SeriesName;

								fromWar = ssiFrom.IssueTypeID == SecurityIssueTypes.Warrant;
								fromCon = ssiFrom.IssueTypeID == SecurityIssueTypes.ConDebt;
							}
							series[loop].Data.Add(new ChartData((decimal)oed.AllEV[evLoop], Convert.ToDecimal(row.Amount), row.CalcDesc, (decimal)row.Shares, row.TotalShares, ((row.PPS < 0) ? 0 : row.PPS), intoDesc, fromWar, fromCon));
						}
						if (oed.MS.OtherList.Contains(row.UniqueID))
							loop++;
					}

					evLoop++;
				}
				loopInc += oed.MaxVisible;
			}

			return series;

		}
		internal static List<ChartSeries> MultiOverEV_SLGetDataByDate(decimal rStart, decimal rEnd, decimal sEV, decimal eEV, DateTime exitDate, bool incCB, decimal newSEV, decimal newEEV,
			bool cacheAnalyticsProc, int? points = null, decimal? increment = null, bool showControl = false, AllClientData clientData = null)
		{
			return MultiOverEV_SLGetData(CapControlsState.ClientId, rStart, rEnd, sEV, eEV, -99, incCB, newSEV, newEEV, exitDate, 0/*CapControlsState.CurrentCapTableVersion.VersionID*/, cacheAnalyticsProc, points, increment, showControl, null, clientData);
		}
		internal static SeriesAndBreakPoints MultiOverEV_SLGetDataByEnterpriseValues(bool cacheAnalyticsProc, decimal[] enterpriseValues, decimal sEV, decimal eEV, DateTime exitDate, bool incCB, bool showControl, AllClientData clientData = null)
		{
			var timer = new StepTimer();
			IEnumerable<BreakPoint> breakpoints = null;
			int clientId = CapControlsState.ClientId;
			if (enterpriseValues == null || enterpriseValues.Length == 0)
			{
				breakpoints = GetBreakPointsOnly(exitDate, cacheAnalyticsProc);
				enterpriseValues = breakpoints.Select(bp => bp.EV).OrderBy(ev => ev).Distinct().ToArray();
			}
			var series = MultiOverEV_SLGetData(clientId, 0, 1, sEV, eEV, -99, incCB, sEV, eEV, exitDate, 0,/*CapControlsState.CurrentCapTableVersion.VersionID,*/ cacheAnalyticsProc, null, null, showControl, enterpriseValues, clientData);
			timer.AddStep("Calc Data");
			string time = timer.ToString();
			return new SeriesAndBreakPoints() { SeriesData = series, BreakPoints = breakpoints };
		}

		private static IEnumerable<BreakPoint> GetBreakPointsOnly(DateTime exitDate, bool cacheAnalyticsProc, AllClientData clientData = null)
		{
			var timer = new StepTimer();
			int clientId = CapControlsState.ClientId;
			var breakPoints = SeriesAndBreakPoints.FromDataTable(new BreakPointsData(new BreakPointsParams()
			{
				ClientID = clientId,
				ExitDate = exitDate
			}, true, true, clientData).Results);
			timer.AddStep("Breakpoints");
			string time = timer.ToString();
			return breakPoints;
		}
		private static object[] ConvertBreakPoints(BreakPoint[] breakPoints)
		{
			var bpDescDict = breakPoints.Select(bp => bp.Description).Distinct(StringComparer.OrdinalIgnoreCase)
				.Select((bd, i) => new { bd, i }).ToDictionary(k => k.bd, v => v.i, StringComparer.OrdinalIgnoreCase);
			var bpDescs = bpDescDict.Keys.ToArray();

			var bpSeriesDict = breakPoints.Select(bp => bp.SeriesName).Distinct(StringComparer.OrdinalIgnoreCase)
				.Select((bs, i) => new { bs, i }).ToDictionary(k => k.bs, v => v.i, StringComparer.OrdinalIgnoreCase);
			var bpSeries = bpSeriesDict.Keys.ToArray();

			//	Convert to array
			var bpArray = breakPoints.Select(bp => new { bd = bpDescDict[bp.Description], bs = bpSeriesDict[bp.SeriesName], bp.EV, bp.PPS }).OrderBy(bp => bp.EV).ThenBy(bp => bpSeries[bp.bs]).ToArray();

			return new object[] { bpArray, bpDescs, bpSeries };
		}
        //private static BreakPoint[] GetBreakPoints(DateTime exitDate, AllClientData clientData = null)
        //{
        //    var session = HttpContext.Current.Session;
        //    var bpInfo = session[SessionKeys.BreakPointInfo] as Tuple<BreakPoint[], DateTime>;
        //    var bpExitDate = bpInfo != null ? bpInfo.Item2 : DateTime.MinValue;

        //    if (clientData == null)
        //    {
        //        int clientId = (int)session[SessionKeys.ClientID];
        //        clientData = GetWfaClientData(clientId,0/* CapTableVersion.DefaultVersion*/);
        //    }

        //    var breakPoints = bpInfo != null && bpExitDate == exitDate && bpInfo.Item1 != null
        //        ? bpInfo.Item1
        //        : GetBreakPointsOnly(exitDate, true, clientData).ToArray();
        //    bpInfo = new Tuple<BreakPoint[], DateTime>(breakPoints, exitDate);
        //    session[SessionKeys.BreakPointInfo] = bpInfo;
        //    return breakPoints;
        //}
        private static SecuritySeriesInformation GetFromSSI(int fromID, Dictionary<int, SecuritySeriesInformation> FromList, int clientID, AllClientData clientData)
		{
			SecuritySeriesInformation ssiFrom;

			if (FromList.ContainsKey(fromID))
				ssiFrom = FromList[fromID];
			else
			{
				ssiFrom = new SecuritySeriesInformation();
				ssiFrom.ClientID = clientID;
				ssiFrom.SecuritySeriesID = fromID;
				ssiFrom.Load(ssiFrom.SecuritySeriesID, clientData);

				FromList.Add(ssiFrom.SecuritySeriesID, ssiFrom);
			}
			return ssiFrom;
		}
		private static SecuritySeriesInformation GetTargetSSI(int targetID, Dictionary<int, SecuritySeriesInformation> TargetList, int clientID, AllClientData clientData)
		{
			SecuritySeriesInformation ssiFrom;

			if (TargetList.ContainsKey(targetID))
				ssiFrom = TargetList[targetID];
			else
			{
				ssiFrom = new SecuritySeriesInformation();
				ssiFrom.ClientID = clientID;
				ssiFrom.SecuritySeriesID = targetID;
				ssiFrom.Load(ssiFrom.SecuritySeriesID, clientData);

				TargetList.Add(ssiFrom.SecuritySeriesID, ssiFrom);
			}
			return ssiFrom;
		}

		internal static AllClientData GetWfaClientData(int clientId, ICapControlsRepository capControlsRep)
		{
			var clientData = new AllClientData(clientId, capControlsRep);
			clientData.PullData(typeof(WFAChartData));
			return clientData;
		}
	}
}
