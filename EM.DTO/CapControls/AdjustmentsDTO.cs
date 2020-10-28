using System;
using System.Collections.Generic;

namespace EM.DTO.CapControls
{
    public class AdjustmentsDTO
    {
		public int ClientID { get; set; }
		private DateTime closeDate;
		public decimal DebtVal { get; set; }
		public int ScenarioID { get; set; }
		private List<AdjustmentDTO> displayList;
		public List<AdjustmentDTO> AdjustmentList { get; set; }
		public Dictionary<int, DebtDetailDTO> DebtDetail { get; set; }
		public Dictionary<int, DebtDetailDTO> DebtDetailPref { get; set; }
		public Dictionary<decimal, DebtDetailDTO> DebtAgg { get; set; }
		public Dictionary<decimal, DebtDetailDTO> DebtAggPref { get; set; }
		public Dictionary<int, DebtDetailDTO> DebtAggBySeries { get; set; }
		public Dictionary<int, DebtDetailDTO> DebtAggPrefBySeries { get; set; }
		public Dictionary<string, DebtDetailDTO> DebtAggByInvestor { get; set; }
		public Dictionary<string, DebtDetailDTO> DebtAggPrefByInvestor { get; set; }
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
