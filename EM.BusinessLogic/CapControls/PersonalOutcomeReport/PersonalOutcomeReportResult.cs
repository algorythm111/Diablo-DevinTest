using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.CapControls.PersonalOutcomeReport
{
	public class PersonalOutcomeReportResult
	{
		public string CompanyName { get; set; }
		public string ScenarioName { get; set; }
		/// <summary>
		/// //////////////////
		/// </summary>

		public List<Investor> InvestorList { get; set; }

		public class Investor
		{
			//public InvestorInformation { get; set; }
			public DateTime ProjectedExitDate { get; set; }
			public decimal EnterpriseValue { get; set; }
			public decimal ProjectedDistributableAmount { get; set; }
			public decimal ProjectedPricePerShare { get; set; }

			public List<Summary> SummaryList;
			public List<CarveOut> CarveOutList;
			public List<CommonStock> CommonStockList;
			public List<Warrant> WarrantList;
			public List<ConvertibleDebt> ConvertableDebtList;
			public List<OptionPlan> OptionPlanList;
			public List<PreferredStock> PreferredStockList;
			public List<SAFE> SAFEList;
			public List<SAR> SARList;
		}

		public class Summary
		{ 
			public string IssuanceName { get; set; }
			public decimal Shares { get; set; }
			public decimal Proceeds { get; set; }
			public decimal CostBasis { get; set; }
			//public decimal Return { get; set; } //"nm" or "#.#x"

		}

		public class CarveOut
		{
			public string CarveOutName { get; set; }
			public string Method { get; set; }
			public decimal Proceeds { get; set; }
		}

		public class CommonStock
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

		public class Warrant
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

		public class ConvertibleDebt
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

		public class OptionPlan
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

		public class PreferredStock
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

		public class SAFE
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
		public class SAR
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

		public PersonalOutcomeReportResult ()
        {

        }
	}
}
