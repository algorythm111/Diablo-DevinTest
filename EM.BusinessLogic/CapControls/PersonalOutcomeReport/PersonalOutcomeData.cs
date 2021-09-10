using System;
using System.Collections.Generic;
using System.Data;
using EM.BusinessLogic.CapControls.DataProcedures;
using EM.BusinessLogic.CapControls.Common;
using EM.BusinessLogic.CapControls.Enum;

//using CapControls.Common;
//using CapControls.ProcedureMapping;
using System.Linq;
using System.Threading;
using EM.BusinessLogic.Analytics.CapTableAnalyticsCalc;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.Utilities.Extensions;

namespace EM.BusinessLogic.CapControls
{
	public class Investor
	{
		public int AffiliateID { get; set; }
		public string Name { get; set; }
		public Guid AffiliateGUID { get; set; }
	}
	public class CarveOutDetail
	{
		public string SeriesID { get; set; }
		public string SeriesName { get; set; }
		public string Name { get; set; }
		public string Method { get; set; }
		public decimal Proceeds { get; set; }
	}
	public class SarsDetail
	{
		public string ID { get; set; }
		public DateTime IssueDate { get; set; }
		public decimal Issued { get; set; }
		public decimal Available { get; set; }
		public string SeriesName { get; set; }
		public string SeriesID { get; set; }
		public decimal Price { get; set; }
		public decimal Proceeds { get; set; }
		public decimal ExCurrently { get; set; }
		public decimal CostBasis { get; set; }
		public decimal ExPrevious { get; set; }
	}
	public class NonConDetail
	{
		public string SeriesID { get; set; }
		public string SeriesName { get; set; }
		public decimal Principal { get; set; }
		public decimal Interest { get; set; }
		public DateTime ComDate { get; set; }
		public DateTime MatDate { get; set; }
		public string CalcMethod { get; set; }
		public decimal Proceeds { get; set; }
		public string ID { get; set; }
	}
	public class ExerciseDetail
	{
		public string ID { get; set; }
		public DateTime IssueDate { get; set; }
		public decimal Issued { get; set; }
		public decimal Available { get; set; }
		public string SeriesName { get; set; }
		public string SeriesID { get; set; }
		public decimal Price { get; set; }
		public decimal Proceeds { get; set; }
		public decimal ExCurrently { get; set; }
		public decimal CostBasis { get; set; }
		public decimal ExPrevious { get; set; }
		public bool IsAPFApplied { get; set; }
		public string VestMultiple { get; set; }
	}
	public class ExerciseConDetail
	{
		public string ID { get; set; }
		public DateTime IssueDate { get; set; }
		public decimal Issued { get; set; }
		public decimal Principal { get; set; }
		public decimal Interest { get; set; }
		public string SeriesID { get; set; }
		public string SeriesName { get; set; }
		public decimal Price { get; set; }
		public decimal AsConvert { get; set; }
		public decimal PrevConverted { get; set; }
		public decimal Proceeds { get; set; }
		public decimal CostBasis { get; set; }
		public string ConDecision { get; set; }
	}
	public class SeriesSummaryData
	{
		public int AffiliateID { get; set; }
		public string AffiliateName { get; set; }
		public decimal Shares { get; set; }
		public decimal Ownership { get; set; }
		public decimal Proceeds { get; set; }
		public decimal CostBasis { get; set; }
		public string SeriesName { get; set; }
		public int Ordinal { get; set; }
	}
	public class PrefDetailData
	{
		public string ID { get; set; }
		public DateTime IssueDate { get; set; }
		public string CalcChoiceText { get; set; }
		public decimal OptCommonShares { get; set; }
		public decimal OptBasePreference { get; set; }
		public decimal OptDividend { get; set; }
		public decimal OptProRata { get; set; }
		public decimal OptTotal { get; set; }
		public decimal CostBasis { get; set; }
		public string SeriesName { get; set; }
		public string SeriesID { get; set; }
	}
	public class AffiliateData
	{
		public string InvestorName { get; set; }
		public List<CarveOutDetail> Carveout { get; set; }
		public Dictionary<string, SeriesSummaryData> SeriesSummaryDict { get; set; }
		public List<SeriesSummaryData> SeriesSummary { get; set; }
		public List<NonConDetail> ExNonConDetail { get; set; }
		public List<PrefDetailData> PrefDetail { get; set; }
		public List<SarsDetail> SarsDetail { get; set; }
		public List<ExerciseDetail> ExDetail { get; set; }
		public List<ExerciseConDetail> ExConDetail { get; set; }
		public List<Outcome> CommonDetail { get; set; }
		public List<Outcome> RestrictDetail { get; set; }

		public int Ordinal { get; set; }
		public decimal InvShares { get; set; }
		public decimal InvProceeds { get; set; }
		public decimal InvCostBasis { get; set; }

		public AffiliateData()
		{
			Carveout = new List<CarveOutDetail>();
			SeriesSummaryDict = new Dictionary<string, SeriesSummaryData>();
			ExNonConDetail = new List<NonConDetail>();
			PrefDetail = new List<PrefDetailData>();
			SarsDetail = new List<SarsDetail>();
			ExDetail = new List<ExerciseDetail>();
			ExConDetail = new List<ExerciseConDetail>();
			CommonDetail = new List<Outcome>();
			RestrictDetail = new List<Outcome>();
		}
		public void ConvertSummary()
		{
			// Calculate totals and convert to list
			SeriesSummary = new List<SeriesSummaryData>();
			foreach (KeyValuePair<string, SeriesSummaryData> kv in SeriesSummaryDict)
			{
				SeriesSummary.Add(kv.Value);
			}
		}
		public bool HasOwnership()
		{
			if ((Carveout.Count > 0)) return true;
			if ((ExNonConDetail.Count > 0)) return true;
			if ((PrefDetail.Count > 0)) return true;
			if ((SarsDetail.Count > 0)) return true;
			if ((ExDetail.Count > 0)) return true;
			if ((ExConDetail.Count > 0)) return true;
			if ((CommonDetail.Count > 0)) return true;
			if ((RestrictDetail.Count > 0)) return true;

			return false;
		}
	}
	public class ParentAffData
	{
		public Dictionary<int, AffiliateData> AffList;
		public List<AffiliateData> lstAffList;
		public List<SeriesSummaryData> ControlSummary;

		public int AffiliateID { get; set; }
		public string InvestorName { get; set; }
		public decimal InvShares { get; set; }
		public decimal InvProceeds { get; set; }
		public decimal InvCostBasis { get; set; }

		public ParentAffData()
		{
			AffList = new Dictionary<int, AffiliateData>();
			lstAffList = new List<AffiliateData>();
			ControlSummary = new List<SeriesSummaryData>();
		}
		public void GetControlledParties(int clientID, int affiliateID, bool showControl, string InvestorName, List<Investor> controlledParties = null)
		{
			int nOrd = 1;
			AffList = new Dictionary<int, AffiliateData>();
			lstAffList = new List<AffiliateData>();

			// Add the parent
			AffiliateData ad = new AffiliateData();
			ad.InvestorName = InvestorName;
			ad.Ordinal = nOrd;
			AffList.Add((int)affiliateID, ad);
			lstAffList.Add(ad);

			if (showControl)
			{
				//	If controlledParties wasn't passed, we need to get them
				if (controlledParties == null)
				{
					var allCp = PersonalOutcomeData.GetControlledPartyLists(clientID);
					controlledParties = allCp.ContainsKey(affiliateID) ? allCp[affiliateID] : new List<Investor>();
				}

				controlledParties.ForEach(p =>
				{
					ad = new AffiliateData() { InvestorName = p.Name, Ordinal = ++nOrd };
					AffList.Add(p.AffiliateID, ad);
					lstAffList.Add(ad);
				});
			}
		}
		public void SumChildren()
		{
			InvShares = 0;
			InvProceeds = 0;
			InvCostBasis = 0;

			foreach (AffiliateData ad in lstAffList)
			{
				InvShares += ad.InvShares;
				InvProceeds += ad.InvProceeds;
				InvCostBasis += ad.InvCostBasis;
			}
		}
	}
	public class PersonalOutcomeData
	{
		public CapTableAnalyticsCalcEngine wiCalc { get; set; }
		public List<CarveOutDetail> Carveout { get; set; }
		public string InvestorName { get; set; }
		public string ScenarioName { get; set; }
		public DataTable InvestorDT { get; set; }
		public decimal TotalProceeds { get; set; }
		public decimal TotalCostBasis { get; set; }
		public Dictionary<int, ParentAffData> ParentDict;
		public List<ParentAffData> ParentList;
		public PersonalOutcomeParentParams tParams { get; set; }
		public bool LoadParent { get; set; }
		ManualResetEvent tEvent;
		int tID;
		public AllClientData ClientData { get; set; }
        public ICapControlsRepository CapControlsRepository { get; set; }

		public SiteExceptionDetail ExceptionDetail { get; set; }

		public PersonalOutcomeData()
		{
		}

        public PersonalOutcomeData(PersonalOutcomeParentParams prms, bool loadParent, ICapControlsRepository capControlsRepository)
        {
            CapControlsRepository = capControlsRepository;

             if (ClientData == null)
                  ClientData = new AllClientData(prms.ClientID.ToInt(), capControlsRepository);
			 ClientData.scenarioIdForReport = prms.ScenarioID;
             ClientData.PullData(this.GetType());

			// Build Required data tables
			GetData(prms, loadParent);
        }
		public PersonalOutcomeData(int clientId, AllClientData clientData, int? scenarioId)
		{
			ClientData = clientData;
			if (ClientData == null)
				ClientData = new AllClientData(clientId, 0);
			ClientData.scenarioIdForReport = scenarioId == null ? 0 : scenarioId;
			ClientData.PullData(this.GetType());
		}
		public PersonalOutcomeData(ManualResetEvent ev, int id)
		{
			tEvent = ev;
			tID = id;
		}
		public PersonalOutcomeData(PersonalOutcomeParentParams prms, bool loadParent)
		{
            // Build Required data tables
			GetData(prms, loadParent);
		}
		public void ThreadRunner()
		{
			try
			{
				GetData(tParams, LoadParent);
				tEvent.Set();
			}
			catch (Exception ex)
			{
				CapWebHelper.SendExceptionEmail(ex, ExceptionDetail);
			}
			finally
			{
				tEvent.Set();
			}
		}
		private void GetData(PersonalOutcomeParentParams prms, bool loadParent, CapTableAnalyticsCalcEngine calced = null)
		{
			// Run the wi calc
			wiCalc = calced ?? new CapTableAnalyticsCalcEngine(prms.ClientID.Value, prms.ScenarioID.Value, CapControlsRepository);
			if (calced == null)
				wiCalc.RunCalc((int)prms.ScenarioID, ClientData);

            List<Investor> investors = null;
            Dictionary<int, List<Investor>> cp = null;
            //PersonalOutcomeData pd = null;
			investors = GetInvestorList(ClientData.ClientId, ClientData);
            cp = GetControlledPartyLists(ClientData.ClientId, investors, ClientData);

            ParentDict = new Dictionary<int, ParentAffData>();
            ParentList = new List<ParentAffData>();
            investors.ForEach(i =>
            {
                ParentAffData pad = new ParentAffData()
                {
                    AffiliateID = i.AffiliateID,
                    InvestorName = i.Name
					};

                pad.GetControlledParties(ClientData.ClientId, pad.AffiliateID, false, pad.InvestorName, cp[i.AffiliateID]);
                ParentDict.Add(pad.AffiliateID, pad);
                ParentList.Add(pad);
                
            });

			decimal pps = 0;
			if (wiCalc.PricePerCommonShare > 0)
				pps = wiCalc.PricePerCommonShare;

            int affiliateID = calced != null ? 0 : prms.AffiliateID.Value;
			bool showAll = calced != null ? true : prms.ShowAll.Value;
			BuildPersonalOutcomes(affiliateID, pps, showAll);

			// Sum all parents with children
			foreach (KeyValuePair<int, ParentAffData> kvp in ParentDict)
			{
				ParentAffData pad = kvp.Value;
				pad.SumChildren();
			}
		}
		public void GetSeniorityPercentages(int seniority)
		{
			foreach (KeyValuePair<string, Outcome> v in wiCalc.OutcomesObj.OutcomeList)
			{
				Outcome o = v.Value;
				if (o.Seniority == seniority)
				{
					string key = wiCalc.OutcomesObj.BuildSeriesKey(o);
					if (wiCalc.OutcomesObj.SeriesOutcomeList[key].PoTotal > 0)
					{
						o.PoPercentage = ((o.RedemptionTotal >= o.LpTotal) ? o.RedemptionTotal : o.LpTotal) / wiCalc.OutcomesObj.SeriesOutcomeList[key].PoTotal;
						o.PoTotal = wiCalc.OutcomesObj.SeriesOutcomeList[key].PoTotal * o.PoPercentage;
					}
					else
						o.PoTotal = 0;
				}
			}

			int maxSeniority = wiCalc.OutcomesObj.MaxSeniority;

			for (int i = 1; i < maxSeniority + 1; i++)
			{
				foreach (KeyValuePair<string, Outcome> v in wiCalc.OutcomesObj.OutcomeList)
				{
				}
			}
		}
		public void HandlePartialFunding(PrefDetailData pd, string key, Outcome o)
		{
			Outcome dec = wiCalc.OutcomesObj.SeriesOutcomeList[key];

			if (dec.LiquidationDecision == OptDecision.Liquidation)
			{
				pd.OptDividend = o.LpDividends;
				pd.OptBasePreference = o.LpBasePreference;
				pd.OptTotal = o.LpTotal;
				pd.CalcChoiceText = "Liquidation";
			}
			else if (dec.LiquidationDecision == OptDecision.Redemption)
			{
				pd.OptDividend = o.RedemptionDividend;
				pd.OptBasePreference = o.RedemptionBasePreference;
				pd.OptTotal = o.RedemptionTotal;
				pd.CalcChoiceText = "Redemption";
			}
			else if (dec.LiquidationDecision == OptDecision.ProRata)
			{
				pd.OptDividend = 0;
				pd.OptBasePreference = 0;
				o.PoPercentage = ((o.RedemptionTotal >= o.LpTotal) ? o.RedemptionTotal : o.LpTotal) / wiCalc.GrpTotal[o.Seniority];
				pd.OptTotal = wiCalc.GrpPayout[o.Seniority] * o.PoPercentage;
				pd.CalcChoiceText = "Allocated Pro-Rata";
			}
			else
			{
				o.OptDividend = 0;
				o.OptBasePreference = 0;
				o.PoPercentage = 0;
				o.OptTotal = 0;
				pd.CalcChoiceText = "Out of the Money";
			}

			pd.OptProRata = 0;
		}
		public void BuildCarveout()
		{
			// Build carveout data
			foreach (OutcomeScenarioCarveOut ocs in wiCalc.Scenario.CarveOuts)
			{
				SecuritySeriesInformation si = new SecuritySeriesInformation();
				si.ClientID = wiCalc.CompanyId;

				si.Load(ocs.SecuritySeriesID, ClientData);

				if (si.CarveOutAlloc != null)
				{
					if (si.CarveOutAlloc.Count > 0)
					{
						foreach (CarveOutAllocation coa in si.CarveOutAlloc)
						{
							foreach (KeyValuePair<int, ParentAffData> kvpar in ParentDict)
							{
								foreach (KeyValuePair<int, AffiliateData> kvp in kvpar.Value.AffList)
								{
									AffiliateData ad = kvp.Value;

									if (coa.AffiliateID == kvp.Key)
									{
										CarveOutDetail cod = new CarveOutDetail();
										cod.Name = ocs.SeriesName;
										cod.Method = ocs.CODesc;
										cod.Proceeds = (coa.Allocation / 100) * ocs.AllocationAmount;
										cod.SeriesID = ocs.SecuritySeriesID;
										cod.SeriesName = ocs.SeriesName;

										ad.Carveout.Add(cod);

										// Build series summary dataset
										if (ad.SeriesSummaryDict.ContainsKey(cod.SeriesID))
										{
											SeriesSummaryData sd = ad.SeriesSummaryDict[cod.SeriesID];
											sd.Proceeds += cod.Proceeds;
											ad.InvProceeds += cod.Proceeds;
										}
										else
										{
											SeriesSummaryData sd = new SeriesSummaryData();
											sd.AffiliateID = kvp.Key;
											sd.AffiliateName = ad.InvestorName;

											sd.Proceeds = cod.Proceeds;
											sd.SeriesName = cod.SeriesName;
											ad.InvProceeds += cod.Proceeds;
											ad.SeriesSummaryDict.Add(cod.SeriesID, sd);
											sd.Ordinal = ad.Ordinal;
											kvpar.Value.ControlSummary.Add(sd);
										}
										break;
									}
								}
							}
						}
					}
				}
			}
		}
		public void BuildNonConDebt()
		{
			// Build non-con debt
			foreach (KeyValuePair<string, DebtDetail> kv in wiCalc.AdjustmentsObj.DebtDetail)
			{
				DebtDetail dd = kv.Value;

				if (dd.SecIssueType == SecurityIssueTypes.Debt)
				{
					foreach (KeyValuePair<int, ParentAffData> kvpar in ParentDict)
					{
						foreach (KeyValuePair<int, AffiliateData> kvp in kvpar.Value.AffList)
						{
							AffiliateData ad = kvp.Value;

							if (dd.AffiliateID == kvp.Key)
							{
								NonConDetail ncd = new NonConDetail();
								ncd.SeriesID = dd.SeriesID;
								ncd.SeriesName = dd.DebtDesc;
								ncd.Principal = dd.Principal;
								ncd.Interest = dd.Interest;
								ncd.MatDate = dd.MaturityDate;
								ncd.ComDate = dd.StartDate;

								ncd.Proceeds = dd.OustandingDebtValue;
								/*                                
																if (dd.CalcType == DebtCalcType.Amortize)
																	ncd.Proceeds = dd.OustandingDebtValue;
																else
																	ncd.Proceeds = dd.Principal + dd.Interest;*/

								ncd.ID = dd.ID;
								if (dd.CalcType == DebtCalcType.Amortize)
									ncd.CalcMethod = dd.CalcType.ToString();
								else
									ncd.CalcMethod = (dd.PayType == DebtPaymentType.InterestAccrues) ? "Interest Accrues / " + dd.CalcType.ToString() : "Interest Paid" + " / " + dd.CalcType.ToString();

								ad.ExNonConDetail.Add(ncd);

								// Build series summary dataset
								if (ad.SeriesSummaryDict.ContainsKey(ncd.SeriesID))
								{
									SeriesSummaryData sd = ad.SeriesSummaryDict[ncd.SeriesID];
									sd.Proceeds += ncd.Proceeds;
									sd.CostBasis += ncd.Principal;
									ad.InvProceeds += ncd.Proceeds;
									ad.InvCostBasis += ncd.Principal;
								}
								else
								{
									SeriesSummaryData sd = new SeriesSummaryData();
									sd.AffiliateID = kvp.Key;
									sd.AffiliateName = ad.InvestorName;

									sd.Proceeds += ncd.Proceeds;
									sd.CostBasis = ncd.Principal;
									sd.SeriesName = ncd.SeriesName;
									ad.InvProceeds += ncd.Proceeds;
									ad.InvCostBasis += ncd.Principal;
									ad.SeriesSummaryDict.Add(ncd.SeriesID, sd);
									sd.Ordinal = ad.Ordinal;
									kvpar.Value.ControlSummary.Add(sd);
								}
							}
						}
					}
				}
			}
		}
		public void BuildWarPref(decimal pps)
		{
			// Get all exercisable warrants to preferred
			foreach (KeyValuePair<string, Outcome> kv in wiCalc.OutcomesObj.WarrantBaseList)
			{
				foreach (KeyValuePair<int, ParentAffData> kvpar in ParentDict)
				{
					foreach (KeyValuePair<int, AffiliateData> kvp in kvpar.Value.AffList)
					{
						AffiliateData ad = kvp.Value;
						if (kv.Value.InvestorID == kvp.Key && kv.Value.FromID != null)
						{
							//                    string key = wiCalc.OutcomesObj.BuildNewSeriesKey((int)kv.Value.FromID);
							string key = wiCalc.OutcomesObj.BuildNewSeriesKey(kv.Value.SeriesID, "W" + kv.Value.FromPrice.ToString());


							if (wiCalc.OutcomesObj.SeriesOutcomeList.ContainsKey(key))
							{
								Outcome o = wiCalc.OutcomesObj.SeriesOutcomeList[key];
								kv.Value.CalcChoice = o.CalcChoice;
								kv.Value.PriceCommonShare = pps;

								kv.Value.CalculateTotals(false);

								Exercise e = wiCalc.ExercisesObj.BaseList[kv.Value.IssueID];

								// Cost basis should be unconverted shares
								kv.Value.CostBasis = e.Shares * e.Price;

								//if (kv.Value.IsRedeemable)
								//	kv.Value.CostBasis = e.Shares * e.Price;
								//else
								//	kv.Value.CostBasis = kv.Value.CcpCommonShares * e.Price;

								// Removed the line below because it was causing waterfall investor data to exclude warrant proceeds.
								//                                kv.Value.SeriesID = (int)kv.Value.FromID;
								kv.Value.ID = e.ID;

								PrefDetailData pd = new PrefDetailData();
								pd.ID = kv.Value.ID;
								pd.IssueDate = kv.Value.IssueDate;
								pd.CalcChoiceText = kv.Value.CalcChoiceText;
								pd.OptCommonShares = kv.Value.CcpCommonShares;
								pd.OptBasePreference = kv.Value.OptBasePreference;
								pd.OptDividend = kv.Value.OptDividend;
								pd.OptProRata = kv.Value.OptProrata;
								pd.OptTotal = kv.Value.OptTotal;
								pd.CostBasis = kv.Value.CostBasis;
								pd.SeriesName = kv.Value.SeriesName;
								pd.SeriesID = kv.Value.SeriesID;

								if (wiCalc.Liquidation)
								{
									Outcome dec = wiCalc.OutcomesObj.SeriesOutcomeList[key];

									HandlePartialFunding(pd, key, kv.Value);

									if ((dec.LiquidationDecision != OptDecision.OutMoney))
										ad.PrefDetail.Add(pd);

								}
								else
									ad.PrefDetail.Add(pd);

								// Build series summary dataset
								if (ad.SeriesSummaryDict.ContainsKey(kv.Value.FromID))
								{
									SeriesSummaryData sd = ad.SeriesSummaryDict[kv.Value.FromID];
									sd.CostBasis += pd.CostBasis;
									sd.Shares += pd.OptCommonShares;
									sd.Proceeds += pd.OptTotal;
									ad.InvShares += pd.OptCommonShares;
									ad.InvCostBasis += pd.CostBasis;
									ad.InvProceeds += pd.OptTotal;
								}
								else
								{
									SeriesSummaryData sd = new SeriesSummaryData();
									sd.AffiliateID = kvp.Key;
									sd.AffiliateName = ad.InvestorName;

									sd.CostBasis = pd.CostBasis;
									sd.Shares = pd.OptCommonShares;
									sd.Proceeds = pd.OptTotal;
									sd.SeriesName = pd.SeriesName;
									ad.InvShares += pd.OptCommonShares;
									ad.InvCostBasis += pd.CostBasis;
									ad.InvProceeds += pd.OptTotal;
									ad.SeriesSummaryDict.Add(kv.Value.FromID, sd);
									sd.Ordinal = ad.Ordinal;
									kvpar.Value.ControlSummary.Add(sd);
								}
							}
						}
					}
				}
			}
		}
		public void BuildConDebtPref(decimal pps)
		{
			// Get all con debt to preferred
			foreach (KeyValuePair<string, Outcome> kv in wiCalc.OutcomesObj.ConBaseList)
			{
				foreach (KeyValuePair<int, ParentAffData> kvpar in ParentDict)
				{
					foreach (KeyValuePair<int, AffiliateData> kvp in kvpar.Value.AffList)
					{
						AffiliateData ad = kvp.Value;
						if (kv.Value.InvestorID == kvp.Key && kv.Value.FromID != null)
						{
							//                    string key = wiCalc.OutcomesObj.BuildNewSeriesKey((int)kv.Value.FromID);
							string key = wiCalc.OutcomesObj.BuildNewSeriesKey(kv.Value.SeriesID, "C" + kv.Value.FromPrice.ToString());

							if (wiCalc.OutcomesObj.SeriesOutcomeList.ContainsKey(key))
							{
								Outcome o = wiCalc.OutcomesObj.SeriesOutcomeList[key];
								kv.Value.CalcChoice = o.CalcChoice;
								kv.Value.PriceCommonShare = pps;

								kv.Value.CalculateTotals(false);

								//The Issue ID will not exist in the BaseList if the Maturity Date has already been met.
								if (wiCalc.ExercisesObj.BaseList.ContainsKey(kv.Value.IssueID))
								{
									Exercise e = wiCalc.ExercisesObj.BaseList[kv.Value.IssueID];
									if (kv.Value.IsRedeemable)
										kv.Value.CostBasis = e.ConShares * e.Price;
									else
										kv.Value.CostBasis = kv.Value.CcpCommonShares * e.Price;

									// Removed the line below because it was causing waterfall investor data to exclude warrant proceeds.
									//                                kv.Value.SeriesID = (int)kv.Value.FromID;
									kv.Value.ID = e.ID;

									PrefDetailData pd = new PrefDetailData();
									pd.ID = kv.Value.ID;
									pd.IssueDate = kv.Value.IssueDate;
									pd.CalcChoiceText = kv.Value.CalcChoiceText;
									pd.OptCommonShares = kv.Value.CcpCommonShares;
									pd.OptBasePreference = kv.Value.OptBasePreference;
									pd.OptDividend = kv.Value.OptDividend;
									pd.OptProRata = kv.Value.OptProrata;
									pd.OptTotal = kv.Value.OptTotal;
									pd.CostBasis = kv.Value.CostBasis;
									pd.SeriesName = kv.Value.SeriesName;
									pd.SeriesID = kv.Value.SeriesID;

									if (wiCalc.Liquidation)
									{
										Outcome dec = wiCalc.OutcomesObj.SeriesOutcomeList[key];

										HandlePartialFunding(pd, key, kv.Value);

										if ((dec.LiquidationDecision != OptDecision.OutMoney))
											ad.PrefDetail.Add(pd);

									}
									else
										ad.PrefDetail.Add(pd);

									// Build series summary dataset
									if (ad.SeriesSummaryDict.ContainsKey(kv.Value.FromID))
									{
										SeriesSummaryData sd = ad.SeriesSummaryDict[kv.Value.FromID];

										sd.CostBasis += pd.CostBasis;
										sd.Shares += pd.OptCommonShares;
										sd.Proceeds += pd.OptTotal;
										ad.InvShares += pd.OptCommonShares;
										ad.InvProceeds += pd.OptTotal;
										ad.InvCostBasis += pd.CostBasis;
									}
									else
									{
										SeriesSummaryData sd = new SeriesSummaryData();
										sd.AffiliateID = kvp.Key;
										sd.AffiliateName = ad.InvestorName;

										sd.CostBasis = pd.CostBasis;
										sd.Shares = pd.OptCommonShares;
										sd.Proceeds = pd.OptTotal;
										sd.SeriesName = pd.SeriesName;
										ad.InvShares += pd.OptCommonShares;
										ad.InvProceeds += pd.OptTotal;
										ad.InvCostBasis += pd.CostBasis;
										ad.SeriesSummaryDict.Add(kv.Value.FromID, sd);
										sd.Ordinal = ad.Ordinal;
										kvpar.Value.ControlSummary.Add(sd);
									}

									// Handle remainder when full amount doesn't convert

									if ((e.ConUnconverted - e.ConAvailableToConvert) > 0)
									{
										HandleConRemainder(e, kv.Value.IssueID, ad, kvp.Key, kvpar, false);
									}
								}
							}
						}
					}
				}
			}

		}
		public void HandleConRemainder(Exercise e, string issueID, AffiliateData ad, int affID, KeyValuePair<int, ParentAffData> kvpar, bool com)
		{
			DebtDetail dt = null;

			if (com)
				dt = wiCalc.AdjustmentsObj.DebtDetail[issueID];
			else
				dt = wiCalc.AdjustmentsObj.DebtDetailPref[issueID];

			ExerciseConDetail ed = new ExerciseConDetail();
			ed.ID = e.ID;
			ed.SeriesID = e.SeriesID;
			ed.SeriesName = e.SeriesName;
			ed.IssueDate = e.IssueDate;
			ed.Principal = dt.Principal;
			ed.Interest = dt.Interest;
			ed.Price = e.Price;
			ed.SeriesName = e.SeriesName;
			ed.AsConvert = e.Shares;

			ed.Proceeds = e.ConUnconverted - e.ConAvailableToConvert;
			//                                                    ed.Proceeds = wiCalc.Exercises[e.Price].ConAvailableToConvert;
			ed.CostBasis = 0;
			ed.ConDecision = "Debt to be Paid in Cash";

			ad.ExConDetail.Add(ed);

			// Build series summary dataset
			if (ad.SeriesSummaryDict.ContainsKey(ed.SeriesID))
			{
				SeriesSummaryData sd = ad.SeriesSummaryDict[ed.SeriesID];
				sd.Proceeds += ed.Proceeds;
				sd.CostBasis += ed.CostBasis;
				sd.Shares += ed.AsConvert;
				ad.InvShares += ed.AsConvert;
				ad.InvProceeds += ed.Proceeds;
				ad.InvCostBasis += ed.CostBasis;
			}
			else
			{
				SeriesSummaryData sd = new SeriesSummaryData();
				sd.AffiliateID = affID;
				sd.AffiliateName = ad.InvestorName;

				sd.Proceeds = ed.Proceeds;
				sd.CostBasis = ed.CostBasis;
				sd.Shares = ed.AsConvert;
				sd.SeriesName = ed.SeriesName;
				ad.InvShares += ed.AsConvert;
				ad.InvProceeds += ed.Proceeds;
				ad.InvCostBasis += ed.CostBasis;

				ad.SeriesSummaryDict.Add(ed.SeriesID, sd);
				sd.Ordinal = ad.Ordinal;
				kvpar.Value.ControlSummary.Add(sd);
			}

		}
		public void BuildExercise(decimal pps, bool showAll)
		{
			foreach (KeyValuePair<string, Exercise> v in wiCalc.ExercisesObj.BaseList)
			{
				Exercise e = v.Value;
				e.CalculateTotals(pps);
				foreach (KeyValuePair<int, ParentAffData> kvpar in ParentDict)
				{
					foreach (KeyValuePair<int, AffiliateData> kvp in kvpar.Value.AffList)
					{
						AffiliateData ad = kvp.Value;
						if (e.InvestorID == kvp.Key)
						{
							if ((e.ExType == ExerciseTypes.SARS) && (!wiCalc.Liquidation || showAll))
							{
								SarsDetail ed = new SarsDetail();
								ed.ID = e.ID;
								ed.IssueDate = e.IssueDate;
								ed.Issued = e.Issued;
								ed.SeriesID = e.SeriesID;
								ed.SeriesName = e.SeriesName;
								ed.Available = e.Rights;
								ed.Price = e.Price;
								ed.ExPrevious = e.ExPrevious;

								if (wiCalc.Exercises[e.Price].Include)
								{
									ed.Proceeds = (pps - ed.Price) * e.Rights;
									ed.ExCurrently = e.Rights;
									ed.CostBasis = e.Rights * e.Price;

									// Build series summary dataset
									if (ad.SeriesSummaryDict.ContainsKey(ed.SeriesID))
									{
										SeriesSummaryData sd = ad.SeriesSummaryDict[ed.SeriesID];
										sd.Proceeds += ed.Proceeds;
										sd.CostBasis += ed.CostBasis;
										sd.Shares += ed.Available;
										ad.InvShares += ed.Available;
										ad.InvCostBasis += ed.CostBasis;
										ad.InvProceeds += ed.Proceeds;
									}
									else
									{
										SeriesSummaryData sd = new SeriesSummaryData();
										sd.AffiliateID = kvp.Key;
										sd.AffiliateName = ad.InvestorName;

										sd.Proceeds = ed.Proceeds;
										sd.CostBasis = ed.CostBasis;
										sd.Shares = ed.Available;
										sd.SeriesName = ed.SeriesName;
										ad.InvShares += ed.Available;
										ad.InvCostBasis += ed.CostBasis;
										ad.InvProceeds += ed.Proceeds;

										ad.SeriesSummaryDict.Add(ed.SeriesID, sd);
										sd.Ordinal = ad.Ordinal;
										kvpar.Value.ControlSummary.Add(sd);
									}

									ad.SarsDetail.Add(ed);
								}
								else
								{
									if (showAll)
									{
										//ed.CostBasis = e.Rights * e.Price;
										ad.SarsDetail.Add(ed);
									}
								}

							}
							// Con debt to common
							if (((e.ConvertsToCommon) || (e.ExType == ExerciseTypes.ConDebt)))
							{
								if (((e.ExType == ExerciseTypes.Option || e.ExType == ExerciseTypes.Warrant)) && (!wiCalc.Liquidation || showAll))
								{
									ExerciseDetail ed = new ExerciseDetail();
									ed.ID = e.ID;
									ed.IssueDate = e.IssueDate;
									ed.Issued = e.Issued;
									ed.SeriesID = e.SeriesID;
									ed.SeriesName = e.SeriesName;
									ed.Available = e.Shares;
									ed.Price = e.AwardType.Contains("PIU")? e.PIUGrantPrice : e.Price;
									ed.ExPrevious = e.ExPrevious;
                                    ed.IsAPFApplied = e.IsAPFApplied;
									if (e.VestTriggerMultiple > 1)
									{
										ed.VestMultiple = e.VestTriggerMultiple + "x (" + 
														(e.AwardType.Contains("PIU") ? e.PIUGrantPrice / e.VestTriggerMultiple : e.Price / e.VestTriggerMultiple) 
														+ ") ";										
									}

									bool incSum = false;
									if (wiCalc.Exercises[e.Price].Include)
									{
										incSum = true;										
										ed.Proceeds = e.Shares * pps;
										ed.ExCurrently = e.Shares;
										ed.CostBasis = e.Shares * (e.AwardType.Contains("PIU") ? e.PIUGrantPrice : e.Price);
										ad.ExDetail.Add(ed);
									}
									else
									{
										// Per Danny Calculate cost basis 
										// Per Charles, override Danny decision above and do not 
										// calculate cost basis
										if (showAll)
										{
											incSum = true;
											//                                            ed.CostBasis = e.Shares * e.Price;
											ad.ExDetail.Add(ed);
										}
									}


									if (incSum || showAll)
									{
										// Build series summary dataset
										if (ad.SeriesSummaryDict.ContainsKey(ed.SeriesID))
										{
											SeriesSummaryData sd = ad.SeriesSummaryDict[ed.SeriesID];
											sd.Proceeds += ed.Proceeds;
											sd.CostBasis += ed.CostBasis;
											sd.Shares += ed.Available;
											ad.InvProceeds += ed.Proceeds;
											ad.InvCostBasis += ed.CostBasis;
											ad.InvShares += ed.Available;
										}
										else
										{
											SeriesSummaryData sd = new SeriesSummaryData();
											sd.AffiliateID = kvp.Key;
											sd.AffiliateName = ad.InvestorName;

											sd.Proceeds = ed.Proceeds;
											sd.CostBasis = ed.CostBasis;
											sd.Shares = ed.Available;
											sd.SeriesName = ed.SeriesName;
											ad.InvProceeds += ed.Proceeds;
											ad.InvCostBasis += ed.CostBasis;
											ad.InvShares += ed.Available;

											ad.SeriesSummaryDict.Add(ed.SeriesID, sd);
											sd.Ordinal = ad.Ordinal;
											kvpar.Value.ControlSummary.Add(sd);
										}
									}
								}
								else if (e.ExType == ExerciseTypes.ConDebt)
								{
									string key = wiCalc.ExercisesObj.BuildConvertsKey(e);
									bool conPrefNotConvert = false;
									if (!e.ConvertsToCommon)
									{
										conPrefNotConvert = !wiCalc.ExercisesObj.DebtPrefAggList[key].Include;
									}
									if ((e.ConvertsToCommon) || (conPrefNotConvert))
									{
										bool contains = false;

										if ((e.ConvertsToCommon)
											//&& (!wiCalc.Liquidation)
											)
											contains = wiCalc.AdjustmentsObj.DebtDetail.ContainsKey(v.Key);
										else
											contains = wiCalc.AdjustmentsObj.DebtDetailPref.ContainsKey(v.Key);

										if (contains)
										{
											DebtDetail dt = null;

											if (e.ConvertsToCommon)
												dt = wiCalc.AdjustmentsObj.DebtDetail[v.Key];
											else
												dt = wiCalc.AdjustmentsObj.DebtDetailPref[v.Key];

											ExerciseConDetail ed = new ExerciseConDetail();
											ed.ID = e.ID;
											ed.SeriesID = e.SeriesID;
											ed.SeriesName = e.SeriesName;
											ed.IssueDate = e.IssueDate;
											ed.Principal = dt.Principal;
											ed.Interest = dt.Interest;
											ed.Price = e.Price;
											ed.SeriesName = e.SeriesName;
											ed.AsConvert = e.Shares;

											bool include = false;

											if (!e.ConvertsToCommon)
												include = wiCalc.ExercisesObj.DebtPrefAggList[key].Include;
											else
												include = wiCalc.Exercises[e.Price].Include;

											if (include)
											{
												ed.Proceeds = e.ConAvailableToConvert;
												ed.Proceeds = e.ConProceeds;
												ed.CostBasis = dt.Principal;
												ed.ConDecision = "Debt to be Converted";
												ed.AsConvert = e.ConShares;

												if ((e.ConUnconverted - e.ConAvailableToConvert) > 0)
												{
													HandleConRemainder(e, v.Key, ad, kvp.Key, kvpar, true);
												}
											}
											else
											{
												if (!e.ConvertsToCommon)
													ed.Proceeds = dt.OustandingDebtValue;
												else
													ed.Proceeds = dt.OustandingDebtValue;
												//                                                    ed.Proceeds = wiCalc.Exercises[e.Price].ConAvailableToConvert;
												ed.CostBasis = dt.Principal;
												ed.ConDecision = "Debt to be Paid in Cash";
											}

											ad.ExConDetail.Add(ed);

											// Build series summary dataset
											if (ad.SeriesSummaryDict.ContainsKey(ed.SeriesID))
											{
												SeriesSummaryData sd = ad.SeriesSummaryDict[ed.SeriesID];
												sd.Proceeds += ed.Proceeds;
												sd.CostBasis += ed.CostBasis;
												sd.Shares += ed.AsConvert;
												ad.InvShares += ed.AsConvert;
												ad.InvProceeds += ed.Proceeds;
												ad.InvCostBasis += ed.CostBasis;
											}
											else
											{
												SeriesSummaryData sd = new SeriesSummaryData();
												sd.AffiliateID = kvp.Key;
												sd.AffiliateName = ad.InvestorName;

												sd.Proceeds = ed.Proceeds;
												sd.CostBasis = ed.CostBasis;
												sd.Shares = ed.AsConvert;
												sd.SeriesName = ed.SeriesName;
												ad.InvShares += ed.AsConvert;
												ad.InvProceeds += ed.Proceeds;
												ad.InvCostBasis += ed.CostBasis;

												ad.SeriesSummaryDict.Add(ed.SeriesID, sd);
												sd.Ordinal = ad.Ordinal;
												kvpar.Value.ControlSummary.Add(sd);
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
		public void BuildPersonalOutcomes(int affiliateID, decimal pps, bool showAll)
		{
			//            ControlSummary = new List<SeriesSummaryData>();

			if (wiCalc.Liquidation)
				pps = 0;

			BuildCarveout();
			BuildNonConDebt();

			BuildComRest(pps, showAll);

			// Get all exercisable warrants to preferred
			BuildWarPref(pps);

			// Get all exercisable debts to preferred
			BuildConDebtPref(pps);

			// Loop through all exercises
			BuildExercise(pps, showAll);

			// Convert all summary dicts
			foreach (KeyValuePair<int, ParentAffData> kvpar in ParentDict)
			{
				foreach (KeyValuePair<int, AffiliateData> kvp in kvpar.Value.AffList)
				{
					kvp.Value.ConvertSummary();
				}
			}
		}
		public void BuildComRest(decimal pps, bool showAll)
		{
			string commID = "";
			string commName = "";
			// Loop through all outcomes and look for affiliate

			foreach (KeyValuePair<string, Outcome> v in wiCalc.OutcomesObj.OutcomeList)
			{
				Outcome o = v.Value;

				if ((o.IssueType == SecurityIssueTypes.Common || o.IssueType == SecurityIssueTypes.CommonUnits) && string.IsNullOrEmpty(commID))
				{
					commID = o.SeriesID;
					commName = o.SeriesName;
				}
				foreach (KeyValuePair<int, ParentAffData> kvpar in ParentDict)
				{
					foreach (KeyValuePair<int, AffiliateData> kvp in kvpar.Value.AffList)
					{
						AffiliateData ad = kvp.Value;
						// Found affiliate
						if (o.InvestorID == kvp.Key)
						{
							o.PriceCommonShare = pps;
							PrefDetailData pd = new PrefDetailData();

							// Find the decision
							string key = wiCalc.OutcomesObj.BuildSeriesKey(o);
							o.CalcChoice = wiCalc.OutcomesObj.SeriesOutcomeList[key].CalcChoice;
							o.CalculateTotals(false);

							if ((o.IssueType == SecurityIssueTypes.Common || o.IssueType == SecurityIssueTypes.CommonUnits) && (!wiCalc.Liquidation || showAll))
								ad.CommonDetail.Add(o);
							else if ((o.IssueType == SecurityIssueTypes.RestrictedStock || o.IssueType == SecurityIssueTypes.RestrictedUnits) && (!wiCalc.Liquidation || showAll))
								ad.RestrictDetail.Add(o);
							else if (o.IssueType == SecurityIssueTypes.PreferredStock || o.IssueType == SecurityIssueTypes.PreferredUnits)
							{

								pd.ID = o.ID;
								pd.IssueDate = o.IssueDate;
								pd.CalcChoiceText = o.CalcChoiceText;
								pd.OptCommonShares = o.CcpCommonShares;
								pd.OptBasePreference = o.OptBasePreference;
								pd.OptDividend = o.OptDividend;
								pd.OptProRata = o.OptProrata;
								pd.OptTotal = o.OptTotal;
								pd.CostBasis = o.CostBasis;
								pd.SeriesName = o.SeriesName;
								pd.SeriesID = o.SeriesID;

								if (wiCalc.Liquidation)
								{
									Outcome dec = wiCalc.OutcomesObj.SeriesOutcomeList[key];
									pd.OptCommonShares = o.CcpCommonShares;

									HandlePartialFunding(pd, key, o);

									if ((dec.LiquidationDecision != OptDecision.OutMoney || showAll))
									{
										if (dec.LiquidationDecision == OptDecision.OutMoney)
										{
											pd.OptDividend = 0;
											pd.OptBasePreference = 0;
											pd.OptTotal = 0;
											pd.CalcChoiceText = "Out of the Money";
										}

										ad.PrefDetail.Add(pd);
									}
								}
								else
								{
									ad.PrefDetail.Add(pd);
								}

								// Per danny manufacture fake row
								if ((o.StockDivPaysIn != null) && (!wiCalc.Liquidation || showAll))
								{
									// Add to common
									if ((bool)o.StockDivPaysIn)
									{
										ad.CommonDetail.Add(o);

										// Build series summary dataset
										if (ad.SeriesSummaryDict.ContainsKey(commID))
										{
											SeriesSummaryData sd = ad.SeriesSummaryDict[commID];

											sd.CostBasis += o.orgLpDividend;
											sd.Shares += o.StockDivPIK;
											sd.Proceeds += o.StockDivPIK * o.PriceCommonShare;
											ad.InvCostBasis += o.orgLpDividend;
											ad.InvProceeds += o.StockDivPIK * o.PriceCommonShare;
											ad.InvShares += o.StockDivPIK;
										}
										else
										{
											SeriesSummaryData sd = new SeriesSummaryData();
											sd.AffiliateID = kvp.Key;
											sd.AffiliateName = ad.InvestorName;

											sd.CostBasis = o.orgLpDividend;
											sd.Shares = o.StockDivPIK;
											sd.Proceeds = o.StockDivPIK * o.PriceCommonShare;
											sd.SeriesName = commName;
											ad.InvCostBasis += o.orgLpDividend;
											ad.InvProceeds += o.StockDivPIK * o.PriceCommonShare;
											ad.InvShares += o.StockDivPIK;
											ad.SeriesSummaryDict.Add(commID, sd);
											sd.Ordinal = ad.Ordinal;
											kvpar.Value.ControlSummary.Add(sd);
										}
									}
								}
							}

							// Add to summary
							decimal serCostBasis = o.CostBasis;
							decimal serShares = 0;
							decimal serProceeds = 0;
							bool addToSum = false;

							if ((o.IssueType == SecurityIssueTypes.Common || o.IssueType == SecurityIssueTypes.CommonUnits) && (!wiCalc.Liquidation || showAll))
							{
								serShares = o.Common;
								serProceeds = o.PriceCommonShare * o.Common;
								addToSum = true;
							}
							else if ((o.IssueType == SecurityIssueTypes.RestrictedStock || o.IssueType == SecurityIssueTypes.RestrictedUnits) && (!wiCalc.Liquidation || showAll))
							{
								serShares = o.Restricted;
								serProceeds = o.PriceCommonShare * o.Restricted;
								addToSum = true;
							}
							else if ((o.IssueType == SecurityIssueTypes.PreferredStock || o.IssueType == SecurityIssueTypes.PreferredUnits))
							{
								serShares = pd.OptCommonShares;
								serProceeds = pd.OptTotal;
								addToSum = true;
								if (wiCalc.Liquidation)
									if (wiCalc.OutcomesObj.SeriesOutcomeList[key].LiquidationDecision == OptDecision.OutMoney)
										if (!showAll)
											addToSum = false;
							}

							// Build series summary dataset
							if (addToSum)
							{
								if (ad.SeriesSummaryDict.ContainsKey(o.SeriesID))
								{
									SeriesSummaryData sd = ad.SeriesSummaryDict[o.SeriesID];

									sd.CostBasis += serCostBasis;
									sd.Shares += serShares;
									sd.Proceeds += serProceeds;
									ad.InvShares += serShares;
									ad.InvCostBasis += serCostBasis;
									ad.InvProceeds += serProceeds;
								}
								else
								{
									SeriesSummaryData sd = new SeriesSummaryData();
									sd.AffiliateID = kvp.Key;
									sd.AffiliateName = ad.InvestorName;

									sd.CostBasis = serCostBasis;
									sd.Shares = serShares;
									sd.Proceeds = serProceeds;
									sd.SeriesName = o.SeriesName;
									ad.InvShares += serShares;
									ad.InvCostBasis += serCostBasis;
									ad.InvProceeds += serProceeds;

									ad.SeriesSummaryDict.Add(o.SeriesID, sd);
									sd.Ordinal = ad.Ordinal;
									kvpar.Value.ControlSummary.Add(sd);
								}
							}
						}
					}
				}
			}
		}
		public DataTable GetScenarios(PersonalOutcomeParentParams prms, Guid userID)
		{
			DataAccess da = new DataAccess();

			Dictionary<string, object> paramList = new Dictionary<string, object>();
			paramList.Add("@nClientID", prms.ClientID);
			paramList.Add("@gUserID", userID);
			return da.ReturnRecordset("spGetClientOutcomeScenarios", paramList);
		}
		public DataTable GetInvestors(PersonalOutcomeParentParams prms, bool useParams)
		{
			DataAccess da = new DataAccess();
			Dictionary<string, object> paramList = new Dictionary<string, object>();
			paramList.Add("@nClientID", prms.ClientID);
			paramList.Add("@capTableVersionId", 0);
			string procName = "spGetInvestorInformation";
			if (useParams)
			{
				if (prms.AffiliateID.HasValue)
				{
					paramList.Add("@nAffiliateID", prms.AffiliateID);
				}
				else if (prms.AffiliateList.Count > 0)
				{
					paramList.Add("@xAffiliateList", CapWebHelper.ListToXml(prms.AffiliateList, "affiliate", "client", "affiliateID"));
					procName = "spGetInvestorListByAffiliate";
				}
			}
			return da.ReturnRecordset(procName, paramList);
		}
		//private void GetOwnershipSummaryData(PersonalOutcomeParentParams prms)
		//{
		//	// Create new data table
		//	InvestorDT = new DataTable();
		//	InvestorDT.Columns.Add("ClientID", System.Type.GetType("System.Int32"));
		//	InvestorDT.Columns.Add("InvestorName", System.Type.GetType("System.String"));
		//	InvestorDT.Columns.Add("Outstanding", System.Type.GetType("System.Decimal"));
		//	InvestorDT.Columns.Add("Vested", System.Type.GetType("System.Decimal"));
		//	InvestorDT.Columns.Add("Fully", System.Type.GetType("System.Decimal"));
		//	InvestorDT.Columns.Add("Color", System.Type.GetType("System.String"));
		//	InvestorDT.Columns.Add("Controlled", System.Type.GetType("System.Int16"));
		//	InvestorDT.Columns.Add("ControllingID", System.Type.GetType("System.Int32"));
		//	InvestorDT.Columns.Add("Proceeds", System.Type.GetType("System.Decimal"));
		//	InvestorDT.Columns.Add("CostBasis", System.Type.GetType("System.Decimal"));

		//	// Build the captable
		//	OutcomeScenarioForReports os = new OutcomeScenarioForReports((int)prms.ClientID, prms.ScenarioID, false);

		//	DateTime calcDate = os.CloseDate;
		//	CapTableBuilder ct = new CapTableBuilder((int)prms.ClientID, calcDate);
		//	short i = 0;

		//	foreach (CapTableBuilder.SheetData sdRow in ct.CapTableSheetData)
		//	{
		//		if (((sdRow.RowType == CapTableBuilder.SheetRowTypes.Investor)
		//			|| (sdRow.RowType == CapTableBuilder.SheetRowTypes.ControlledParty)
		//			) && sdRow.InvestorID == prms.AffiliateID)
		//		{
		//			DataRow newRow = InvestorDT.NewRow();
		//			newRow["ClientID"] = prms.ClientID;

		//			newRow["InvestorName"] = sdRow.Name;
		//			newRow["Controlled"] = 0;

		//			if (sdRow.ControllingPartyID != null)
		//				newRow["ControllingID"] = sdRow.ControllingPartyID;
		//			else
		//				newRow["ControllingID"] = 0;

		//			if (!(sdRow.RowType == CapTableBuilder.SheetRowTypes.ControlledParty))
		//				newRow["Color"] = ReportHelper.NextColor(i, out i);
		//			else
		//			{
		//				newRow["Controlled"] = 1;
		//			}

		//			newRow["Outstanding"] = sdRow.IssuedPercent;
		//			newRow["Vested"] = sdRow.VestedPercent;
		//			newRow["Fully"] = sdRow.DilutedPercent;
		//			newRow["Proceeds"] = TotalProceeds;
		//			newRow["CostBasis"] = TotalCostBasis;

		//			InvestorDT.Rows.Add(newRow);

		//			break;
		//		}
		//	}
		//}

		public static List<Investor> GetInvestorList(int clientId, AllClientData clientData = null)
		{

			if (clientData == null)
				clientData = new AllClientData(clientId, 0);
			clientData.PullData(typeof(PersonalOutcomeData));

			var calcProcs = new AnalyticsCalculation.CalcProcedures(clientId, clientData, 0);
			return clientData.v_cc_client_affiliateData.Select(ca => new Investor()
			{
				AffiliateID = ca.AffiliateID,
				Name = calcProcs.fnGetFullName(ca.EntityName, ca.FirstName, ca.MiddleName, ca.LastName, ca.Suffix),
				AffiliateGUID = Guid.NewGuid()
			}).ToList();
		}

		public static Dictionary<int, List<Investor>> GetControlledPartyLists(int clientId, List<Investor> investors = null, AllClientData clientData = null)
		{

			var cp = new CapControls.DataProcedures.WfaProcData(clientId, clientData, 0)
				.spGetAllControlledParties();

			//	If no list was passed, use the distinct list of AffiliateId's
			if (investors == null)
				investors = cp.Select(c => c.AffiliateId).Distinct().Select(i => new Investor() { AffiliateID = i }).ToList();

			//	Combine results
			return investors.Select(i => new
			{
				AffiliateId = i.AffiliateID,
				Party = cp
					.Where(c => c.AffiliateId == i.AffiliateID)
					.Select(c => new Investor() { AffiliateID = c.ControlledAffiliateId, Name = c.InvestorName })
					.OrderBy(c => c.AffiliateID).ToList()
			}).OrderBy(d => d.AffiliateId).ToDictionary(k => k.AffiliateId, v => v.Party.ToList());
		}

		public void FromWICalc(CapTableAnalyticsCalcEngine calced, List<Investor> investors, bool showControl, Dictionary<int, List<Investor>> controlledParties)
		{
			ParentDict = new Dictionary<int, ParentAffData>();
			ParentList = new List<ParentAffData>();
			investors.ForEach(i =>
			{
				ParentAffData pad = new ParentAffData()
				{
					AffiliateID = i.AffiliateID,
					InvestorName = i.Name
				};
				ParentDict.Add(pad.AffiliateID, pad);
				ParentList.Add(pad);
				pad.GetControlledParties(calced.CompanyId, pad.AffiliateID, showControl, pad.InvestorName, controlledParties[i.AffiliateID]);
			});
			GetData(null, false, calced);

		}
	}
}
