using System;
using System.Collections.Generic;

namespace EM.BusinessLogic.CapControls
{
    public class Adjustments
    {
		public int ClientID { get; set; }
		private DateTime closeDate;
		public decimal DebtVal { get; set; }
		public int ScenarioID { get; set; }
		private List<Adjustment> displayList;
		public List<Adjustment> AdjustmentList { get; set; }
		public Dictionary<int, DebtDetail> DebtDetail { get; set; }
		public Dictionary<int, DebtDetail> DebtDetailPref { get; set; }
		public Dictionary<decimal, DebtDetail> DebtAgg { get; set; }
		public Dictionary<decimal, DebtDetail> DebtAggPref { get; set; }
		public Dictionary<int, DebtDetail> DebtAggBySeries { get; set; }
		public Dictionary<int, DebtDetail> DebtAggPrefBySeries { get; set; }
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
				TotalAdjustedEnterpriseValue = enterpriseValue + TotalPositiveAdjustments - TotalNegativeAdjustments - TotalCarveOut - DebtVal;
			}
		}
	}
}
