using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.CapControls
{
    public class PersonalOutcomeReportDTO
	{
		public string CompanyName { get; set; }
		public string ScenarioName { get; set; }
		/// <summary>
		/// //////////////////
		/// </summary>

		public List<InvestorDTO> InvestorList { get; set; }

		public class InvestorDTO
		{
			//public InvestorInformation { get; set; }
			public DateTime ProjectedExitDate { get; set; }
			public decimal EnterpriseValue { get; set; }
			public decimal ProjectedDistributableAmount { get; set; }
			public decimal ProjectedPricePerShare { get; set; }

			public List<SummaryDTO> SummaryList;
			public List<CarveOutDTO> CarveOutList;
			public List<CommonStockDTO> CommonStockList;
			public List<WarrantDTO> WarrantList;
			public List<ConvertibleDebtDTO> ConvertableDebtList;
			public List<OptionPlanDTO> OptionPlanList;
			public List<PreferredStockDTO> PreferredStockList;
			public List<SAFEDTO> SAFEList;
			public List<SARDTO> SARList;
		}

		public class SummaryDTO
		{
			public string IssuanceName { get; set; }
			public decimal Shares { get; set; }
			public decimal Proceeds { get; set; }
			public decimal CostBasis { get; set; }
			//public decimal Return { get; set; } //"nm" or "#.#x"

		}

		public class CarveOutDTO
		{
			public string CarveOutName { get; set; }
			public string Method { get; set; }
			public decimal Proceeds { get; set; }
		}

		public class CommonStockDTO
		{
			public string SecurityName { get; set; }
			public DateTime IssuedDate { get; set; }
			public decimal SharesIssued { get; set; }
			public decimal IssuePrice { get; set; }
			public decimal PricePerShare { get; set; }
			public decimal Proceeds { get; set; }
			public decimal CostBasis { get; set; }
			//public decimal Return { get; set; } //only on Total row "#.#x"
		}

		public class WarrantDTO
		{
			public string WarrantName { get; set; }
			public DateTime IssuedDate { get; set; }
			public decimal Shares { get; set; }
			public decimal SharePrice { get; set; }
			public decimal PricePerShare { get; set; }
			public decimal CostBasis { get; set; }
			public decimal Proceeds { get; set; }
			//public decimal Return { get; set; } //"#.#x
		}

		public class ConvertibleDebtDTO
		{
			public string DebtName { get; set; }
			public DateTime IssuedDate { get; set; }
			public decimal Principal { get; set; }
			public decimal ConversionPrice { get; set; }
			public decimal AccruedInterest { get; set; }
			public string OptimalDecision { get; set; }
			public decimal AsConverteShares { get; set; }
			public decimal Proceeds { get; set; }
			//public decimal Return { get; set; } //"#.#x
		}

		public class OptionPlanDTO
		{
			public string PlanName { get; set; }
			public DateTime IssueDate { get; set; }
			public decimal SharesGranted { get; set; }
			public decimal GrantPrice { get; set; }
			public decimal Vested { get; set; }
			public decimal Exercisable { get; set; }
			public decimal CostBasis { get; set; }
			public decimal Proceeds { get; set; }
			//public decimal Return { get; set; } //"#.#x
		}

		public class PreferredStockDTO
		{
			public string PreferredName { get; set; }
			public DateTime IssuedDate { get; set; }
			public decimal SharesIssued { get; set; }
			public decimal IssuePrice { get; set; }
			public string OptimalDecision { get; set; }
			public decimal CostBasis { get; set; }
			public decimal Proceeds { get; set; }
			//public decimal Return { get; set; } //"#.#x
		}

		public class SAFEDTO
		{
			public string SAFEName { get; set; }
			public DateTime IssuedDate { get; set; }
			public decimal Principal { get; set; }
			public decimal ConversionPrice { get; set; }
			public string OptimalDecision { get; set; }
			public decimal AsConverteShares { get; set; }
			public decimal Proceeds { get; set; }
			//public decimal Return { get; set; } //"#.#x
		}

		//tentative, don't have mock up yet for SAR
		public class SARDTO
		{
			public string SARName { get; set; }
			public DateTime IssuedDate { get; set; }
			public decimal SharesGranted { get; set; }
			public decimal GrantPrice { get; set; }
			public decimal Vested { get; set; }
			public decimal Exercisable { get; set; }
			public decimal CostBasis { get; set; }
			public decimal Proceeds { get; set; }
			//public decimal Return { get; set; } //"#.#x
		}

	}

}
