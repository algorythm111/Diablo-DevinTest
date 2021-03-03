using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using EM.BusinessLogic.CapControls.Enum;
using EM.BusinessLogic.CapControls.ClientData;
using EM.BusinessLogic.CapControls.AnalyticsCalculation;
using NewRelic.Api.Agent;
using EM.BusinessLogic.CapControls.DataProcedures;

namespace EM.BusinessLogic.CapControls.Common
{
	[Serializable]
	public class Adjustments
	{
		public int ClientID { get; set; }
		private DateTime closeDate;
		public decimal DebtVal { get; set; }
		public int ScenarioID { get; set; }
		private List<Adjustment> displayList;
		public List<Adjustment> AdjustmentList { get; set; }
		public Dictionary<string, DebtDetail> DebtDetail { get; set; }
		public Dictionary<string, DebtDetail> DebtDetailPref { get; set; }
		public Dictionary<decimal, DebtDetail> DebtAgg { get; set; }
		public Dictionary<decimal, DebtDetail> DebtAggPref { get; set; }
		public Dictionary<string, DebtDetail> DebtAggBySeries { get; set; }
		public Dictionary<string, DebtDetail> DebtAggPrefBySeries { get; set; }
		public Dictionary<string, DebtDetail> DebtAggByInvestor { get; set; }
		public Dictionary<string, DebtDetail> DebtAggPrefByInvestor { get; set; }
		public decimal TotalPositiveAdjustments { get; set; }
		public decimal TotalNegativeAdjustments { get; set; }
		public decimal TotalNegativeAdjustmentsNoDebt { get; set; }
		public decimal TotalAdjustedEnterpriseValue { get; set; }
		private decimal enterpriseValue;
		public int TotalPositive { get; set; }
		public int TotalNegative { get; set; }
		public decimal TotalCarveOut { get; set; }
		public int TotalNonConDebtByPrice { get; set; }
		public int TotalConDebtByPrice { get; set; }
		public int TotalNonConDebtBySeries { get; set; }
		public int TotalConDebtBySeries { get; set; }

		public decimal EnterpriseValue
		{
			get { return enterpriseValue; }
			set
			{
				enterpriseValue = value;
				RecalcTAEV();
			}
		}

		public Adjustments()
		{
			AdjustmentList = new List<Adjustment>();
			displayList = new List<Adjustment>();
			TotalCarveOut = 0;
		}
		public Adjustments(int curClientID, decimal curEnterpriseValue, int curScenarioID, DateTime curCloseDate, bool curLoadDebt, decimal curTotalCarveout, DataTable dtCSAdj, DataTable dtDebtDet, int capTableVersionId, AllClientData clientData = null)
		{
			TotalCarveOut = 0;
			ClientID = curClientID;
			ScenarioID = curScenarioID;
			enterpriseValue = curEnterpriseValue;
			closeDate = curCloseDate;
			TotalCarveOut = curTotalCarveout;
			AdjustmentList = new List<Adjustment>();
			displayList = new List<Adjustment>();
			LoadAdjustments(curLoadDebt, dtCSAdj, dtDebtDet, capTableVersionId, clientData);
		}

		[Trace]
		private void LoadAdjustments(bool loadDebt, DataTable dtCSAdj, DataTable dtDebtDet, int capTableVersionId, AllClientData clientData = null)
		{
			if (dtCSAdj == null || (loadDebt && dtDebtDet == null))
			{
				if (clientData == null)
					clientData = new AllClientData(ClientID, capTableVersionId);
				clientData.PullData(this.GetType());
			}

			List<ClientScenarioAdjustmentsTable> dataCsa;
			if (dtCSAdj == null)
				dataCsa = clientData.v_cc_ClientScenarioAdjustmentsData.Where(csa => csa.ScenarioID == ScenarioID).ToList();
			else
				dataCsa = ClientScenarioAdjustmentsTable.FromDataTable(dtCSAdj);

			AdjustmentList.Clear();
			AdjustmentList.AddRange(dataCsa.Select(csa => new Adjustment
				(csa.AdjustmentID, csa.AdjustmentDescription ?? "", csa.Amount, csa.IsPositive ? AdjustmentTypes.Positive : AdjustmentTypes.Negative)));

			// Get debt if exists
			if (loadDebt)
			{
				TotalNonConDebtByPrice = TotalConDebtByPrice = 0;
				if (dtDebtDet == null)
					dtDebtDet = CalcProcedures.ToDataTable<SeriesDebtDetail>(new CalcProcedures(ClientID, clientData, capTableVersionId).spGetSeriesDebtDetail(ScenarioID, null, closeDate));

				DebtVal = 0;
				//                DebtAgg.Clear();

				// Build the aggregate
				Dictionary<string, DebtDetail> debtDetail = new Dictionary<string, DebtDetail>();
				Dictionary<string, DebtDetail> debtDetailPref = new Dictionary<string, DebtDetail>();

				int totalConDebt = 0;
				int totalNonConDebt = 0;
				int totalConDebtBySeries = 0;
				int totalNonConDebtBySeries = 0;
				int totalConDebtByInvestor = 0;
				int totalNonConDebtByInvestor = 0;
				decimal totalDebtValue = 0;

				DebtsDividends.CalculateDebtsOverTime(dtDebtDet, closeDate, ClientID, capTableVersionId, out debtDetail, out debtDetailPref, out totalDebtValue, clientData);

				DebtDetail = debtDetail;
				DebtDetailPref = debtDetailPref;
				DebtVal = totalDebtValue;

				DebtAgg = DebtsDividends.AggDebtsByPrice(debtDetail, out totalConDebt, out totalNonConDebt);
				TotalConDebtByPrice = totalConDebt;
				TotalNonConDebtByPrice = totalNonConDebt;

				DebtAggPref = DebtsDividends.AggDebtsByPrice(debtDetailPref, out totalConDebt, out totalNonConDebt);
				TotalConDebtByPrice += totalConDebt;
				TotalNonConDebtByPrice += totalNonConDebt;

				DebtAggBySeries = DebtsDividends.AggDebtsBySeries(debtDetail, out totalConDebtBySeries, out totalNonConDebtBySeries);
				TotalConDebtBySeries = totalConDebtBySeries;
				TotalNonConDebtBySeries = totalNonConDebtBySeries;

				DebtAggPrefBySeries = DebtsDividends.AggDebtsBySeries(debtDetailPref, out totalConDebtBySeries, out totalNonConDebtBySeries);
				TotalConDebtBySeries += totalConDebtBySeries;
				//                TotalNonConDebtBySeries = totalNonConDebtBySeries;

				DebtAggByInvestor = DebtsDividends.AggDebtsByInvestor(debtDetail, out totalConDebtByInvestor, out totalNonConDebtByInvestor);
				DebtAggPrefByInvestor = DebtsDividends.AggDebtsByInvestor(debtDetailPref, out totalConDebtByInvestor, out totalNonConDebtByInvestor);

				DebtAggPref = DebtsDividends.AggDebtsByPrice(debtDetailPref, out totalConDebtBySeries, out totalNonConDebtBySeries);
				TotalConDebtBySeries += totalConDebtBySeries;
				TotalNonConDebtBySeries += totalNonConDebtBySeries;

				//                if (DebtVal > 0)
				//                    AdjustmentList.Add(new Adjustment(null, "Cap Table Debt", DebtVal, AdjustmentTypes.Negative));

				CalculateTotals();
			}
		}

		[Transaction]
		public void AddDefaults()
		{
			AdjustmentList.Add(new Adjustment(null, "Cash in Bank", 0, AdjustmentTypes.Positive));
			AdjustmentList.Add(new Adjustment(null, "Repayment of Officer Loans", 0, AdjustmentTypes.Positive));
			AdjustmentList.Add(new Adjustment(null, "Retire Unlisted Debt", 0, AdjustmentTypes.Negative));
			AdjustmentList.Add(new Adjustment(null, "Attorney Fees", 0, AdjustmentTypes.Negative));
			AdjustmentList.Add(new Adjustment(null, "Accountant Fees", 0, AdjustmentTypes.Negative));
			AdjustmentList.Add(new Adjustment(null, "Broker Fees", 0, AdjustmentTypes.Negative));
			AdjustmentList.Add(new Adjustment(null, "Declared but Unpaid Dividends", 0, AdjustmentTypes.Negative));


			CalculateTotals();
		}

		[Transaction]
		public void CalculateTotals()
		{
			TotalPositive = 0;
			TotalNegative = 0;
			TotalNegativeAdjustments = 0;
			TotalPositiveAdjustments = 0;


			// Sum positive and negative
			foreach (Adjustment eva in AdjustmentList)
			{
				if (!eva.MarkForDelete)
				{
					if (eva.AdjustmentType == AdjustmentTypes.Positive)
					{
						TotalPositive++;
						TotalPositiveAdjustments += eva.AdjustmentAmount;
					}

					if (eva.AdjustmentType == AdjustmentTypes.Negative)
					{
						if (eva.Description != "Cap Table Debt")
						{
							TotalNegative++;
							TotalNegativeAdjustmentsNoDebt += eva.AdjustmentAmount;
						}
						TotalNegativeAdjustments += eva.AdjustmentAmount;
					}
				}
			}

			RecalcTAEV();
		}

		[Transaction]
		public void Delete(Guid internalID)
		{
			foreach (Adjustment t in AdjustmentList)
			{
				if (t.InternalID == internalID)
				{
					t.MarkForDelete = true;
					break;
				}
			}
			CalculateTotals();
		}

		[Transaction]
		public void Save(int curScenarioID, bool saveAsNew)
		{
			DataAccess dt = new DataAccess();
			Dictionary<string, object> paramList = new Dictionary<string, object>();

			foreach (Adjustment t in AdjustmentList)
			{
				if (!t.MarkForDelete)
				{
					paramList.Clear();

					// Save it 
					paramList.Add("@nClientID", ClientID);
					paramList.Add("@nScenarioID", curScenarioID);

					if ((t.AdjustmentID != null) && (!saveAsNew))
						paramList.Add("@nAdjustmentID", t.AdjustmentID);

					paramList.Add("@sDescription", t.Description);
					paramList.Add("@nAmount", t.AdjustmentAmount);
					paramList.Add("@bIsPositive", (t.AdjustmentType == AdjustmentTypes.Positive));

					dt.ExecuteQuery("spEditClientScenarioAdjustments", paramList, true);
				}
				else
				{
					if ((t.AdjustmentID != null) && (t.MarkForDelete))
					{
						// Delete it
						paramList.Clear();

						// Save it 
						paramList.Add("@nClientID", ClientID);
						paramList.Add("@nScenarioID", curScenarioID);

						if (t.AdjustmentID != null)
							paramList.Add("@nAdjustmentID", t.AdjustmentID);

						dt.ExecuteQuery("spDeleteClientScenarioAdjustments", paramList, true);
					}
				}
			}
		}

		[Transaction]
		public List<Adjustment> GetDisplayList()
		{
			displayList.Clear();

			foreach (Adjustment t in AdjustmentList)
			{
				if (!t.MarkForDelete)
					displayList.Add(t);

			}

			return displayList;
		}

		[Transaction]
		public decimal GetNonConDebtAmount()
		{
			// Sum up con and non-con debt
			decimal val = 0;


			foreach (KeyValuePair<string, DebtDetail> v in DebtDetail)
			{
				DebtDetail dd = v.Value;

				if (dd.SecIssueType != SecurityIssueTypes.ConDebt)
					val += dd.OustandingDebtValue;
			}
			foreach (KeyValuePair<string, DebtDetail> v in DebtDetailPref)
			{
				DebtDetail dd = v.Value;

				if (dd.SecIssueType != SecurityIssueTypes.ConDebt)
					val += dd.OustandingDebtValue;
			}

			return val;
		}

		[Transaction]
		public decimal GetConDebtAmount()
		{
			// Sum up con and non-con debt
			decimal val = 0;

			//            foreach (KeyValuePair <decimal, DebtDetail> v in DebtAgg)
			foreach (KeyValuePair<string, DebtDetail> v in DebtDetail)
			{
				DebtDetail dd = v.Value;
				if (dd.SecIssueType == SecurityIssueTypes.ConDebt)
					val += dd.OustandingDebtValue;
			}
			//            foreach (KeyValuePair<decimal, DebtDetail> v in DebtAggPref)
			foreach (KeyValuePair<string, DebtDetail> v in DebtDetailPref)
			{
				DebtDetail dd = v.Value;
				if (dd.SecIssueType == SecurityIssueTypes.ConDebt)
					val += dd.OustandingDebtValue;
			}

			return val;
		}

		[Transaction]
		public void RecalcTAEV()
		{
			TotalAdjustedEnterpriseValue = enterpriseValue + TotalPositiveAdjustments - TotalNegativeAdjustments - TotalCarveOut - DebtVal;
			//			TotalAdjustedEnterpriseValue = enterpriseValue + TotalPositiveAdjustments - TotalNegativeAdjustments - TotalCarveOut - Math.Round (DebtVal, 0); 
		}
	}
}


