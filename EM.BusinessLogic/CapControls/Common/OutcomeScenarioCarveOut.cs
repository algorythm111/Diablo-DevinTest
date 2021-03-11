using System;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.CapControls.ClientData;
using EM.BusinessLogic.CapControls.DataProcedures;
using EM.BusinessLogic.CapControls.Enum;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.CapControls.Common
{
	public class OutcomeScenarioCarveOut
	{
		public int ClientID { get; set; }
		public int? ScenarioID { get; set; }
		public int CarveOutID { get; set; }
		public decimal? CustomAmount { get; set; }
		public string Description { get; set; }
		public string SeriesName { get; set; }
		public decimal? PercentCustom { get; set; }
		public decimal? PercentCustomDisplay { get; set; }
		public decimal? FixedAmount { get; set; }
		public decimal? PercentEV { get; set; }
		public string CODesc { get; set; }
		public decimal TotalAdjustment { get; set; }
		public decimal AllocationAmount { get; set; }
		public bool IsProposed { get; set; }
		public bool IsExisting { get; set; }
		public bool IsOverride { get; set; }
		public string SecuritySeriesID { get; set; }
		public CarveoutType COType { get; set; } //CarveoutType enum
		public CarveoutVariesType COVType { get; set; } //CarveoutVariesType enum
		public List<CarveoutRange> Ranges { get; set; }
		public List<int> IncludeSeries { get; set; }
		public bool IsLiquidation { get; set; }

		public OutcomeScenarioCarveOut()
		{
		}
		public OutcomeScenarioCarveOut(int curClientID, int? curScenarioID, int curCarveOutID,
										decimal? curAmount, string curDesc, string curSecName,
										decimal? curPerCust, decimal? curFixedAmount, decimal? curPercentEV,
										bool curIsProposed, bool curIsExisting, bool curIsOverride,
										string curSecuritySeriesID, CarveoutType coType, CarveoutVariesType coVType,
										AllClientData clientData = null)
		{
			COType = coType;
			COVType = coVType;

			ClientID = curClientID;
			ScenarioID = curScenarioID;
			CarveOutID = curCarveOutID;
			CustomAmount = curAmount;
			Description = curDesc;
			SeriesName = curSecName;
			if (curPerCust != null)
			{
				PercentCustom = curPerCust;
				PercentCustomDisplay = curPerCust * 100;
			}
			FixedAmount = curFixedAmount;
			PercentEV = curPercentEV;
			IsProposed = curIsProposed;
			IsExisting = curIsExisting;
			IsOverride = curIsOverride;
			SecuritySeriesID = curSecuritySeriesID;

			if (COType == CarveoutType.FixedAmountAcross || COType == CarveoutType.PercentEVDEAcross)
				LoadRanges(clientData);

			LoadIncludeExclude();
		}

		[Trace]
		private void LoadIncludeExclude()
		{
			//DataAccess da = new DataAccess();
			//Dictionary<string, object> paramList = new Dictionary<string, object>();

			//paramList.Add("@nClientID", ClientID);
			//paramList.Add("@nSecuritySeriesID", SecuritySeriesID);
			//DataTable dt = da.ReturnRecordset("spGetCarveoutIncludes", paramList);

			//if (dt.Rows.Count > 0)
			//{
			//    IncludeSeries = new List<int>();

			//    foreach (DataRow row in dt.Rows)
			//        IncludeSeries.Add(Convert.ToInt32 (row["incSecuritySeriesID"]));
			//}
		}

		[Trace]
		private void LoadRanges(AllClientData clientData)
		{
			//if (clientData == null)
			//	clientData = new AllClientData(ClientID, CapTableVersion.DefaultVersion);
			if (clientData == null)
				clientData = new AllClientData(ClientID, 0);

			clientData.PullData(TableNames.v_cc_carve_out_ranges_with_proposed);

			Ranges = new List<CarveoutRange>();
			Ranges.AddRange(
				clientData.v_cc_carve_out_ranges_with_proposedData
					.Where(d => d.SecuritySeriesID == SecuritySeriesID)
					.OrderBy(d => d.StartV)
					.Select(cor => new CarveoutRange(cor.StartV, cor.EndV, cor.COValue)));
		}

		[Trace]
		public decimal GetAdjustmentAmount(decimal ev, decimal de, Dictionary<string, Outcome> outList)
		{
			decimal total = 0;

			if (COType == CarveoutType.PercentCustomValue)
			{
				if (CustomAmount != null)
					total = (decimal)CustomAmount * (decimal)PercentCustom;
				CODesc = String.Format("{0:P2}", PercentCustom) + " of " + Description;
			}
			else if (COType == CarveoutType.FixedAmount)
			{
				total = (decimal)FixedAmount;
				CODesc = "Fixed Carve-Out";
			}
			else if (COType == CarveoutType.PercentEVDE)
			{
				total = ((COVType == CarveoutVariesType.EnterpriseValue) ? ev : de) * (decimal)PercentEV;
				CODesc = String.Format("{0:P2}", PercentEV) + ((COVType == CarveoutVariesType.EnterpriseValue) ? " of Enterprise Value" : " of Distributable Equity Net of Carve-Out");
			}
			else if (COType == CarveoutType.FixedAmountAcross)
			{
				total = FindRangeValue(((COVType == CarveoutVariesType.EnterpriseValue) ? ev : de));
				CODesc = "Fixed Carve-Out varying by" + ((COVType == CarveoutVariesType.EnterpriseValue) ? " Enterprise Value" : " Distributable Equity Net of Carve-Out");
			}
			else if (COType == CarveoutType.PercentEVDEAcross)
			{
				decimal per = 0;
				per = FindRangeValue(((COVType == CarveoutVariesType.EnterpriseValue) ? ev : de));
				total = ((COVType == CarveoutVariesType.EnterpriseValue) ? ev : de) * per;
				CODesc = String.Format("{0:P2}", per) + ((COVType == CarveoutVariesType.EnterpriseValue) ? " of Enterprise Value" : " of Distributable Equity Net of Carve-Out");
			}

			if (total < 0)
				total = 0;

			AllocationAmount = total;
			TotalAdjustment = total;
			return total;
		}

		[Trace]
		private decimal FindRangeValue(decimal searchVal)
		{
			decimal val = 0;
			decimal sVal = Math.Round(searchVal, 0, MidpointRounding.AwayFromZero);
			bool bFnd = false;

			foreach (CarveoutRange cr in Ranges)
			{
				if (sVal >= cr.StartV && (sVal <= cr.EndV || cr.EndV == null))
				{
					val = cr.COValue;
					bFnd = true;
					break;
				}
			}

			if (!bFnd)
				if (Ranges.Count > 0)
					val = Ranges[Ranges.Count - 1].COValue;

			return val;
		}

		[Transaction]
		public void Save()
		{
			DataAccess da = new DataAccess();
			Dictionary<string, object> paramList = new Dictionary<string, object>();

			paramList.Add("@nClientID", ClientID);
			paramList.Add("@nScenarioID", ScenarioID);
			paramList.Add("@nCarveOutID", CarveOutID);
			paramList.Add("@nAmount", CustomAmount);
			da.ExecuteQuery("spEditOutcomeScenarioCarveOut", paramList, false);
		}

		[Transaction]
		public void Delete()
		{
			DataAccess da = new DataAccess();
			Dictionary<string, object> paramList = new Dictionary<string, object>();

			paramList.Add("@nClientID", ClientID);
			paramList.Add("@nScenarioID", ScenarioID);
			paramList.Add("@nCarveOutID", CarveOutID);
			da.ExecuteQuery("spDeleteOutcomeScenarioCarveOut", paramList, false);
		}
	}
}