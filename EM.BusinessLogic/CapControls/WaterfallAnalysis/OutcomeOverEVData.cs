using EM.BusinessLogic.Analytics.CapTableAnalyticsCalc;
using EM.BusinessLogic.CapControls.Common;
using EM.BusinessLogic.CapControls.Common.AnalyticsCalc;
using EM.BusinessLogic.CapControls.DataProcedures;
using EM.BusinessLogic.CapControls.Enum;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.CapControls.WaterfallAnalysis
{
	public class OutcomesOverEVItem
	{
		public List<TAEVItem> Outcomes { get; set; }
		public List<TAEVItem> Other { get; set; }
	}
	public enum OtherTypes : byte
	{ Common = 1, Restricted = 2, Options = 3, Warrants = 4, ConDebt = 5, Sars = 6 };

	public class OutcomeOverEVData
	{
		public MultiScenarioData MS { get; set; }
		public string ScenarioName { get; set; }
		public int MaxOutList;
		public int MaxOut { get; set; }
		public int MaxVisible { get; set; }
		public CapTableAnalyticsCalcEngine wiCalc { get; set; }
		public List<OutcomesOverEVItem> AllOutcomes { get; set; }
		public List<decimal> AllEV { get; set; }
		private List<TAEVItem> Outcomes;
		private List<TAEVItem> Other;
		public int otherStart { get; set; }
		CapControls.Common.Exercises exericses;
		Adjustments adjustments;
		Outcomes outcomes;
		OutcomeScenarioForReports scenario;
		ManualResetEvent tEvent;
		int tID;
		public bool CacheAnalyticsProc { get; set; }
		public AllClientData ClientData { get; set; }

		public decimal LastLiq { get; set; }
		public SiteExceptionDetail ExceptionDetail { get; set; }

		public OutcomeOverEVParams tParams { get; set; }

		public OutcomeOverEVData()
		{
			LastLiq = 0;
		}
		public OutcomeOverEVData(ManualResetEvent ev, int id)
		{
			tEvent = ev;
			tID = id;
			LastLiq = 0;
		}
		public void ThreadRunner(bool calcPersonalOutcome, bool showControl, decimal[] enterpriseValues, AllClientData clientData)
		{
			try
			{
				ClientData = clientData;
				GetData(tParams, calcPersonalOutcome, showControl, enterpriseValues);
				//tEvent.Set();
			}
			catch (Exception ex)
			{
				CapWebHelper.SendExceptionEmail(ex, ExceptionDetail);
			}
			finally
			{

				//tEvent.Set();
			}
		}
		public OutcomeOverEVData(OutcomeOverEVParams prms)
		{
			LastLiq = 0;

			// Build Required data tables
			if (prms.CheckValidation())
				GetData(prms);

		}
		private void LoadWiBaseData(OutcomeOverEVParams prms, decimal ev)
		{

			int clientId = prms.ClientID.Value;
			int scenarioId = prms.ScenarioID.Value;
			scenario = new OutcomeScenarioForReports(clientId, scenarioId, false, ClientData);
			DateTime exitDate = scenario.CloseDate;

			if (scenarioId < 0)
				exitDate = (DateTime)prms.CloseDate;

			var data = Utility.GetAnalyticsAll(CacheAnalyticsProc, clientId, exitDate, scenarioId, 0/*CapTableVersion.DefaultVersion*/, ClientData);

			int t = 0;
			var outDT = data[t++];
			var warDT = data[t++];
			var exDT = data[t++];
			var debtDT = data[t++];
			var conDT = data[t++];
			var adjDT = data[t++];
			var debtDetDT = data[t++];
			// Load client data
			adjustments = new Adjustments(clientId, ev, scenarioId, exitDate, true, 0, adjDT, debtDetDT, 0/*CapTableVersion.DefaultVersion*/, ClientData);
			exericses = new CapControls.Common.Exercises(clientId, exitDate, adjustments, exDT, debtDT);
			outcomes = new Outcomes(clientId, exitDate, exericses.DeltaList, exericses, outDT, warDT, conDT, 0 /*CapTableVersion.DefaultVersion*/, ClientData);
		}

		private void GetData(OutcomeOverEVParams prms, bool calcPersonalOutcome = false, bool showControl = false, decimal[] enterpriseValues = null)
		{

			if (ClientData == null)
				ClientData = new AllClientData(prms.ClientID.Value, 0/* CapTableVersion.DefaultVersion*/);
			ClientData.PullData(this.GetType());

			bool fromEV = enterpriseValues != null && enterpriseValues.Length > 0;
			Dictionary<int, decimal> PerTotal = null;

			// Calculate number of iterations
			int loops;
			if (fromEV)
				loops = enterpriseValues.Length;
			else
			{
				if (prms.EVIncrement == 0)
					prms.EVIncrement = ((decimal)prms.EndEV - (decimal)prms.StartEV) * ((decimal).01);

				// Calculate number of iterations

				if (prms.EVIncrement == 0)
					prms.EVIncrement = ((decimal)prms.EndEV - (decimal)prms.StartEV) * ((decimal).01);

				loops = (int)((prms.EndEV - prms.StartEV) / prms.EVIncrement) + 1;


				if ((bool)prms.IsWidget)
				{
					if (loops > 50)
					{
						prms.EVIncrement = prms.EVIncrement * 2;
						loops = (int)((prms.EndEV - prms.StartEV) / prms.EVIncrement) + 1;
					}
				}
			}

			LoadWiBaseData(prms, (decimal)prms.StartEV);

			// Create all outcomes list 
			AllOutcomes = new List<OutcomesOverEVItem>();
			AllEV = new List<decimal>();

			// Run the wi calc
			short j = 0;
			Dictionary<int, Guid> SeriesGuids = null;
			Dictionary<int, Guid> COGuids = new Dictionary<int, Guid>();

			//	For personal outcome, get investors and controlled party list once
			List<Investor> investors = null;
			Dictionary<int, List<Investor>> cp = null;
			PersonalOutcomeData pd = null;
			if (calcPersonalOutcome)
			{
				investors = PersonalOutcomeData.GetInvestorList(prms.ClientID.Value, ClientData);
				cp = PersonalOutcomeData.GetControlledPartyLists(prms.ClientID.Value, investors, ClientData);
			}

			for (int i = 0; i < loops; i++)
			{
				PerTotal = null;
				j = 0;

				// Get current ev
				decimal ev = fromEV ? enterpriseValues[i] : (decimal)prms.StartEV + (i * (decimal)prms.EVIncrement);
				AllEV.Add(ev);

				// Setup wicalc
				wiCalc = null;
				
				wiCalc = new CapTableAnalyticsCalcEngine((int)prms.ClientID, (int)prms.ScenarioID, ClientData.capControlsRepository);
				if (SeriesGuids != null)
					wiCalc.SeriesGuids = SeriesGuids;

				wiCalc.forEV = true;
				wiCalc.OVEnterpriseValue = ev;
				wiCalc.ExitDate = scenario.CloseDate;

				adjustments.TotalCarveOut = 0;
				adjustments.EnterpriseValue = ev;
				adjustments.CalculateTotals();
				scenario.EnterpriseValue = ev;

				outcomes.ResetValues();
				exericses.ResetIncludeList();
				outcomes.ClearWarrantDebtPref();

				// Run calc
				wiCalc.RunCalc((int)scenario.ScenarioID, adjustments, exericses, outcomes, scenario);
				if (calcPersonalOutcome)
				{
					pd = new PersonalOutcomeData(prms.ClientID.Value, ClientData);
					pd.FromWICalc(wiCalc, investors, showControl, cp);
				}

				// Agg by series
				Dictionary<int, decimal> SeriesCash = new Dictionary<int, decimal>();
				wiCalc.ExercisesObj.AggregateBySeriesEV(wiCalc.SeriesGuids, (wiCalc.Liquidation) ? 0 : wiCalc.PricePerCommonShare, wiCalc.OutcomesObj, wiCalc.AdjustmentsObj, wiCalc.Liquidation, SeriesCash);

				SeriesGuids = wiCalc.SeriesGuids;

				Outcomes = new List<TAEVItem>();
				Other = new List<TAEVItem>();

				if (calcPersonalOutcome)
				{
					j = 0;
					Outcomes.AddRange(
					pd.ParentList.Select(pl => new TAEVItem(
						clientID: prms.ClientID.Value,
						desc: pl.InvestorName,
						amt: pl.InvProceeds,
						shares: 0,
						color: ReportHelper.NextColor(j, out j),
						calcDesc: null,
						uniqueID: investors.Where(iv => iv.AffiliateID == pl.AffiliateID).First().AffiliateGUID,
						seriesID: 0,
						totShares: 0,
						pps: 0,
						fromID: null,
						pricePerUnit: null,
						type: TAEVTypes.Investor,
						investorID : investors.Where(iv => iv.AffiliateID == pl.AffiliateID).First().AffiliateID
					)
					{ InvCostBasis = pl.InvCostBasis }));
				}

				// Parse outcomes
				if (wiCalc.Liquidation)
				{
					LastLiq = wiCalc.EnterpriseValue;
					foreach (KeyValuePair<string, Outcome> val in wiCalc.Outcomes)
					{
						Outcome o = val.Value;
						if (o.IsPrefered)
						{
							// Look for cost basis
							if (o.FromID != null)
							{
								DebtDetail dt = null;

								if (wiCalc.AdjustmentsObj.DebtAggBySeries.ContainsKey((int)o.FromID))
								{
									dt = wiCalc.AdjustmentsObj.DebtAggBySeries[(int)o.FromID];
									o.CostBasis = dt.Principal;
								}
								else if (wiCalc.AdjustmentsObj.DebtAggPrefBySeries.ContainsKey((int)o.FromID))
								{
									dt = wiCalc.AdjustmentsObj.DebtAggPrefBySeries[(int)o.FromID];
									o.CostBasis = dt.Principal;
								}
							}

							bool redemption = (o.RedemptionTotal >= o.LpTotal);
							string desc;
							if (o.LiquidationDecision == OptDecision.Liquidation)
								desc = "Liquidation";
							else if (o.LiquidationDecision == OptDecision.Redemption)
								desc = "Redemption";
							else if (o.LiquidationDecision == OptDecision.ProRata)
								desc = "Allocated Pro-Rata";
							else
								desc = "Out of the Money";

							decimal total = o.PoTotal;
							if (!(bool)prms.IncludeCB)
							{
								total -= o.CostBasis;
							}

							if (o.FromID != null)
							{
								if (SeriesCash.ContainsKey((int)o.FromID))
								{
									total += SeriesCash[(int)o.FromID];
								}
							}
							Outcomes.Add(new TAEVItem((int)prms.ClientID, o.SeriesName, total, (redemption) ? o.RedemptionTotal : o.LpTotal, ReportHelper.NextColor(j, out j), desc, o.UniqueID, ((o.FromID == null) ? o.SeriesID : (int)o.FromID), 0, wiCalc.PricePerCommonShare, o.FromID));
						}
						else if (o.IssueType == SecurityIssueTypes.RestrictedStock || o.IssueType == SecurityIssueTypes.RestrictedUnits)
						{
							decimal total = 0;
							if (!(bool)prms.IncludeCB)
							{
								total -= o.CostBasis;
							}
							Outcomes.Add(new TAEVItem((int)prms.ClientID, o.SeriesName, total, o.Restricted, ReportHelper.NextColor(j, out j), o.SeriesName, o.UniqueID, o.SeriesID, 0, wiCalc.PricePerCommonShare, null));
						}
					}
				}
				else
				{
					foreach (KeyValuePair<string, Outcome> val in wiCalc.Outcomes)
					{
						Outcome o = val.Value;
						if ((o.IsPrefered))
						{
							// Look for cost basis
							if (o.FromID != null)
							{
								DebtDetail dt = null;

								if (wiCalc.AdjustmentsObj.DebtAggBySeries.ContainsKey((int)o.FromID))
								{
									dt = wiCalc.AdjustmentsObj.DebtAggBySeries[(int)o.FromID];
									o.CostBasis = dt.Principal;
								}
								else if (wiCalc.AdjustmentsObj.DebtAggPrefBySeries.ContainsKey((int)o.FromID))
								{
									dt = wiCalc.AdjustmentsObj.DebtAggPrefBySeries[(int)o.FromID];
									o.CostBasis = dt.Principal;
								}
							}

							// Client id is for the totals sum
							decimal total = o.OptTotal;
							if (!(bool)prms.IncludeCB)
							{
								total -= o.CostBasis;
							}
							if (o.FromID != null)
							{
								if (SeriesCash.ContainsKey((int)o.FromID))
								{
									total += SeriesCash[(int)o.FromID];
								}
							}
							Outcomes.Add(new TAEVItem((int)prms.ClientID, o.SeriesName, total, o.OptCommonShares, ReportHelper.NextColor(j, out j), o.CalcChoiceText, o.UniqueID, ((o.FromID == null) ? o.SeriesID : (int)o.FromID), 0, wiCalc.PricePerCommonShare, o.FromID));
						}
						else if (o.IssueType == SecurityIssueTypes.RestrictedStock || o.IssueType == SecurityIssueTypes.RestrictedUnits)
						{
							decimal total = wiCalc.PricePerCommonShare * o.Restricted;
							if (!(bool)prms.IncludeCB)
							{
								total -= o.CostBasis;
							}
							Outcomes.Add(new TAEVItem((int)prms.ClientID, o.SeriesName, total, o.Restricted, ReportHelper.NextColor(j, out j), o.SeriesName, o.UniqueID, o.SeriesID, 0, wiCalc.PricePerCommonShare, null));
						}
					}
				}

				// Add all options to common
				foreach (KeyValuePair<int, Exercise> kvp in wiCalc.ExercisesObj.OptionAggListSeries)
				{
					Exercise e = kvp.Value;
					decimal total = (e.Shares * ((wiCalc.Liquidation) ? 0 : wiCalc.PricePerCommonShare));

					if (!(bool)prms.IncludeCB)
					{
						total -= e.CostBasis;
					}
					Outcomes.Add(new TAEVItem((int)prms.ClientID, e.SeriesName, total, e.Shares, ReportHelper.NextColor(j, out j), (total > 0) ? "Exercised" : "Out of the money", e.UniqueID, e.SeriesID, wiCalc.ExercisesObj.OptionAggListSeriesTotal[kvp.Key], wiCalc.PricePerCommonShare, null));
				}
				// Add all warrants to common
				foreach (KeyValuePair<int, Exercise> kvp in wiCalc.ExercisesObj.WarAggListSeries)
				{
					Exercise e = kvp.Value;
					decimal total = (e.Shares * ((wiCalc.Liquidation) ? 0 : wiCalc.PricePerCommonShare));

					if (!(bool)prms.IncludeCB)
					{
						total -= e.CostBasis;
					}


					Outcomes.Add(new TAEVItem((int)prms.ClientID, e.SeriesName, total, e.Shares, ReportHelper.NextColor(j, out j), (total > 0) ? "Exercised" : "Out of the money", e.UniqueID, e.SeriesID, (e.ConvertsToCommon) ? wiCalc.ExercisesObj.OptionAggListSeriesTotal[kvp.Key] : 0, wiCalc.PricePerCommonShare, null));
				}

				// Add all Sars
				foreach (KeyValuePair<int, Exercise> kvp in wiCalc.ExercisesObj.SarAggListSeries)
				{
					Exercise e = kvp.Value;
					Outcomes.Add(new TAEVItem((int)prms.ClientID, e.SeriesName, e.SARTotalCash, e.Rights, ReportHelper.NextColor(j, out j), (e.SARTotalCash > 0) ? "Exercised" : "Out of the money", e.UniqueID, e.SeriesID, wiCalc.ExercisesObj.OptionAggListSeriesTotal[kvp.Key], wiCalc.PricePerCommonShare, null));
				}

				// Add all Con debt to common
				foreach (KeyValuePair<int, Exercise> kvp in wiCalc.ExercisesObj.ConAggListSeries)
				{
					Exercise e = kvp.Value;

					decimal total = ((((wiCalc.Liquidation || e.Include == false) ? 0 : wiCalc.PricePerCommonShare) * e.ConShares) + e.TotalConDebtToPay);

					if (!(bool)prms.IncludeCB)
					{
						total -= e.CostBasis;

						if (wiCalc.DistE < 0)
						{
							total = 0 - e.CostBasis;

							if (PerTotal == null)
								PerTotal = wiCalc.BuildCODebtAlloc();

							decimal rem = wiCalc.DistE + wiCalc.AdjustmentsObj.TotalCarveOut + wiCalc.AdjustmentsObj.DebtVal;

							total += (rem * PerTotal[e.SeriesID]);
						}
					}

					Outcomes.Add(new TAEVItem((int)prms.ClientID, e.SeriesName, total, e.ConShares, ReportHelper.NextColor(j, out j), "", e.UniqueID, e.SeriesID, 0, wiCalc.PricePerCommonShare, null));
				}

				// Add Carveouts
				foreach (OutcomeScenarioCarveOut osc in wiCalc.Scenario.CarveOuts)
				{
					Guid coID;
					if (!COGuids.ContainsKey(osc.CarveOutID))
					{
						coID = Guid.NewGuid();
						COGuids.Add(osc.CarveOutID, coID);
					}
					else
						coID = COGuids[osc.CarveOutID];

					Outcomes.Add(new TAEVItem((int)prms.ClientID, osc.SeriesName, (wiCalc.Liquidation) ? osc.AllocationAmount : osc.TotalAdjustment, 0, ReportHelper.NextColor(j, out j), "", coID, osc.SecuritySeriesID, 0, wiCalc.PricePerCommonShare, null));
				}

				// Add common
				decimal totalC = (((wiCalc.Liquidation) ? 0 : wiCalc.PricePerCommonShare) * wiCalc.CommonShares);
				if (!(bool)prms.IncludeCB)
				{
					totalC -= wiCalc.OutcomesObj.CommonCostBasis;
				}
				Outcomes.Add(new TAEVItem((int)prms.ClientID, wiCalc.OutcomesObj.CommonSeriesName, totalC, wiCalc.CommonShares, ReportHelper.NextColor(j, out j), (totalC > 0) ? "In the money" : "Out of the money", GetOtherGUID(OtherTypes.Common), wiCalc.OutcomesObj.CommonSeriesID, 0, wiCalc.PricePerCommonShare, null));

				bool hasPrefered = (wiCalc.OutcomesObj.PrefCount != 0);
				bool hasOption = (wiCalc.ExercisesOptions.Count != 0);
				bool hasWarrant = (wiCalc.ExercisesWarrants.Count != 0);
				bool hasSAR = (wiCalc.ExercisesSARS.Count != 0);
				bool hasCon = (wiCalc.ExercisesDebt.Count != 0);
				bool hasRestricted = (wiCalc.OutcomesObj.HasRestricted);

				// Build total dollars
				if (!wiCalc.Liquidation)
				{
					//                    Other.Add(new TAEVItem(prms.ClientID, "Common (Before any conversions)", wiCalc.PricePerCommonShare * wiCalc.CommonShares, wiCalc.CommonShares, ReportHelper.NextColor(j, out j), "",  GetOtherGUID (OtherTypes.Common), 0));
					//                    if (hasRestricted)
					//                        Other.Add(new TAEVItem(prms.ClientID, "Restricted Common", wiCalc.PricePerCommonShare * wiCalc.RestrictedCommon, wiCalc.RestrictedCommon, ReportHelper.NextColor(j, out j), "", GetOtherGUID(OtherTypes.Restricted),0));
				}
				else
				{
					//                    Other.Add(new TAEVItem(prms.ClientID, "Common (Before any conversions)", 0, wiCalc.CommonShares, ReportHelper.NextColor(j, out j), "", GetOtherGUID(OtherTypes.Common),0));
					//                    if (hasRestricted)
					//                        Other.Add(new TAEVItem(prms.ClientID, "Restricted Common", 0, wiCalc.RestrictedCommon, ReportHelper.NextColor(j, out j), "", GetOtherGUID(OtherTypes.Restricted),0));
				}
				//                if (hasOption)
				//                    Other.Add(new TAEVItem(prms.ClientID, "Options", (wiCalc.PricePerCommonShare * wiCalc.ExercisesObj.TotalSharesFromOpt) - wiCalc.ExercisesObj.TotalProceedsFromOptInclude, wiCalc.ExercisesObj.TotalSharesFromOpt, ReportHelper.NextColor(j, out j), "", GetOtherGUID(OtherTypes.Options),0));

				//                if (hasWarrant)
				//                    Other.Add(new TAEVItem(prms.ClientID, "Warrants", (wiCalc.PricePerCommonShare * wiCalc.ExercisesObj.TotalSharesFromWar) - wiCalc.ExercisesObj.TotalProceedsFromWarInclude, wiCalc.ExercisesObj.TotalSharesFromWar, ReportHelper.NextColor(j, out j), "", GetOtherGUID(OtherTypes.Warrants),0));

				//                if (hasCon)
				//                    Other.Add(new TAEVItem(prms.ClientID, "Convertible Debt", (wiCalc.PricePerCommonShare * wiCalc.ExercisesObj.TotalSharesFromCon) + wiCalc.ExercisesObj.TotalConDebtToPay, wiCalc.ExercisesObj.TotalSharesFromCon, ReportHelper.NextColor(j, out j), "", GetOtherGUID(OtherTypes.ConDebt),0));

				//                if (hasSAR)
				//                    Other.Add(new TAEVItem(prms.ClientID, "Appreciation Rights", wiCalc.ExercisesObj.TotalSarsPayoutInclude, (decimal?)null, ReportHelper.NextColor(j, out j), "", GetOtherGUID(OtherTypes.Sars),0));

				OutcomesOverEVItem ov = new OutcomesOverEVItem();
				ov.Outcomes = Outcomes;
				ov.Other = Other;

				AllOutcomes.Add(ov);

				if ((Outcomes.Count + Other.Count) > MaxOut)
				{
					MaxOut = (Outcomes.Count + Other.Count);
					MaxOutList = AllOutcomes.Count - 1;
				}
			}
		}
		public DataTable GetScenarios(OutcomeOverEVParams prms, Guid userID)
		{
			DataAccess da = new DataAccess();

			Dictionary<string, object> paramList = new Dictionary<string, object>();
			paramList.Add("@nClientID", prms.ClientID);
			paramList.Add("@gUserID", userID);
			return da.ReturnRecordset("spGetClientOutcomeScenarios", paramList);
		}
		public static Guid GetOtherGUID(OtherTypes ot)
		{
			Guid rt = new Guid();
			switch (ot)
			{
				case OtherTypes.Common:
					{
						rt = new Guid("41489D09-3861-443C-B73D-B879501B99C0");
						break;
					}
				case OtherTypes.Restricted:
					{
						rt = new Guid("5F33D168-CF0C-48E1-AFB1-385DE7D5C576");
						break;
					}
				case OtherTypes.Options:
					{
						rt = new Guid("7CAE2F68-6E52-4A7A-936D-67F16741A9CC");
						break;
					}
				case OtherTypes.Warrants:
					{
						rt = new Guid("05029441-F94A-4AED-A0B9-31B30404D7D2");
						break;
					}
				case OtherTypes.ConDebt:
					{
						rt = new Guid("1872A6A2-67CB-4366-B069-EE670B4AD930");
						break;
					}
				case OtherTypes.Sars:
					{
						rt = new Guid("9CE9A627-FD6A-47BD-89D8-6C8B83CE58FA");
						break;
					}

			}

			return rt;
		}
	}
}
