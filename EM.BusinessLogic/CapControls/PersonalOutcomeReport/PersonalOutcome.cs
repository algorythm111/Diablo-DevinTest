using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.CapControls
{
    public class PersonalOutcome
    {
		public string CompanyName { get; set; }
		public string ScenarioName { get; set; }
		/// <summary>
		/// //////////////////
		/// </summary>

		public List<InvestorDTO> InvestorList { get; set; }

		public class InvestorDTO
		{
			public InvestorInformation investorInfo { get; set; }
			public ClosingInformation closingInfo { get; set; }
			public List<SummaryDTO> SummaryList;
			public List<CarveOutDTO> CarveOutList;
			public List<CommonStockDTO> CommonStockList;
			public List<WarrantDTO> WarrantList;
			public List<ConvertibleDebtDTO> ConvertableDebtList;
			public List<OptionPlanDTO> OptionPlanList;
			public List<PreferredStockDTO> PreferredStockList;
			public List<SAFEDTO> SAFEList;
			public List<SARDTO> SARList;
			public InvestorDTO() { }
		}

		public class InvestorInformation
		{
			public string Name { get; set; }
			public string AddressLine1 { get; set; }
			public string AddressList2 { get; set; }
			public string AddressList3 { get; set; }
			public string AddressList4 { get; set; }
			public string City { get; set; }
			public string State { get; set; }
			public string ZipCode { get; set; }
			public string Country { get; set; }

			public InvestorInformation(string name, string addressLine1, string addressList2, string addressList3, string addressList4, string city, string state, string zipCode, string country)
            {
				Name = name;
				AddressLine1 = addressLine1;
				AddressList2 = addressList2;
				AddressList3 = addressList3;
				AddressList4 = addressList4;
				City = city;
				State = state;
				ZipCode = zipCode;
				Country = country;

			}
		}

		public class ClosingInformation
        {
			public DateTime ProjectedExitDate { get; set; }
			public decimal EnterpriseValue { get; set; }
			public decimal ProjectedDistributableAmount { get; set; }
			public decimal ProjectedPricePerShare { get; set; }

			public ClosingInformation(DateTime projectedExitDate, decimal enterpriseValue, decimal projectedDistributableAmount, decimal projectedPricePerShare)
            {
				ProjectedExitDate = projectedExitDate;
				EnterpriseValue = enterpriseValue;
				ProjectedDistributableAmount = projectedDistributableAmount;
				ProjectedPricePerShare = projectedPricePerShare;

			}
		}

		public class SummaryDTO
		{
			public string IssuanceName { get; set; }
			public decimal Shares { get; set; }
			public decimal Proceeds { get; set; }
			public decimal CostBasis { get; set; }
			public string CalcedReturn { get; set; } //"nm" or "#.#x"

			public SummaryDTO (string issuanceName, decimal shares, decimal proceeds, decimal costBasis, string calcedReturn)
            {
				IssuanceName = issuanceName;
				Shares = shares;
				Proceeds = proceeds;
				CostBasis = costBasis;
				CalcedReturn = calcedReturn;
			}

		}

		public class CarveOutDTO
		{
			public string CarveOutName { get; set; }
			public string Method { get; set; }
			public decimal Proceeds { get; set; }

			public CarveOutDTO (string carveOutName, string method, decimal proceeds)
            {
				CarveOutName = carveOutName;
				Method = method;
				Proceeds = proceeds;
			}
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
			public string CalcedReturn { get; set; } //only on Total row "#.#x"

			public CommonStockDTO(string securityName, DateTime issuedDate, decimal sharesIssued, decimal issuePrice, decimal pricePerShare, decimal proceeds, decimal costBasis, string calcedReturn)
            {
				SecurityName = securityName;
				IssuedDate = issuedDate;
				SharesIssued = sharesIssued;
				IssuePrice = issuePrice;
				PricePerShare = pricePerShare;
				Proceeds = proceeds;
				CostBasis = costBasis;
				CalcedReturn = calcedReturn;

			}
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
			public string CalcedReturn { get; set; } //"#.#x

			public WarrantDTO(string warrantName, DateTime issuedDate, decimal shares, decimal sharePrice, decimal pricePerShare, decimal costBasis, decimal proceeds, string calcedReturn)
            {
				WarrantName = warrantName;
				IssuedDate = issuedDate;
				Shares = shares;
				SharePrice = sharePrice;
				PricePerShare = pricePerShare;
				CostBasis = costBasis;
				Proceeds = proceeds;
				CalcedReturn = calcedReturn;
			}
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
			public string CalcedReturn { get; set; } //"#.#x

			public ConvertibleDebtDTO (string debtName, DateTime issuedDate, decimal principal, decimal conversionPrice, decimal accruedInterest, string optimalDecision, decimal asConverteShares
									   , decimal proceeds, string calcedReturn)
            {
				DebtName = debtName;
				IssuedDate = issuedDate;
				Principal = principal;
				ConversionPrice = conversionPrice;
				AccruedInterest = accruedInterest;
				OptimalDecision = optimalDecision;
				AsConverteShares = asConverteShares;
				Proceeds = proceeds;
				CalcedReturn = calcedReturn;
			}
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
			public string CalcedReturn { get; set; } //"#.#x

			public  OptionPlanDTO(string planName, DateTime issueDate, decimal sharesGranted, decimal grantPrice, decimal vested, decimal exercisable, decimal costBasis, decimal proceeds
								  , string calcedReturn)
            {
				PlanName = planName;
				IssueDate = issueDate;
				SharesGranted = sharesGranted;
				GrantPrice = grantPrice;
				Vested = vested;
				Exercisable = exercisable;
				CostBasis = costBasis;
				Proceeds = proceeds;
				CalcedReturn = calcedReturn;
			}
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
			public string CalcedReturn { get; set; } //"#.#x

			public PreferredStockDTO(string preferredName, DateTime issuedDate, decimal sharesIssued, decimal issuePrice, string optimalDecision, decimal costBasis, decimal proceeds
									 , string calcedReturn)
            {
				PreferredName = preferredName;
				IssuedDate = issuedDate;
				SharesIssued = sharesIssued;
				IssuePrice = issuePrice;
				OptimalDecision = optimalDecision;
				CostBasis = costBasis;
				Proceeds =proceeds;
				CalcedReturn = calcedReturn;
			}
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
			public string CalcedReturn { get; set; } //"#.#x

			public SAFEDTO(string safeName, DateTime issuedDate, decimal principal, decimal conversionPrice, string optimalDecision, decimal asConverteShares, decimal proceeds, string calcedReturn)
            {
				SAFEName = safeName;
				IssuedDate = issuedDate;
				Principal = principal;
				ConversionPrice = conversionPrice;
				OptimalDecision = optimalDecision;
				AsConverteShares = asConverteShares;
				Proceeds = proceeds;
				CalcedReturn = calcedReturn;
            }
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
			public string CalcedReturn { get; set; } //"#.#x

			public  SARDTO(string sarName, DateTime issuedDate, decimal sharesGranted, decimal grantPrice, decimal vested, decimal exercisable, decimal costBasis, decimal proceeds
						   , string calcedReturn)
            {
				SARName = sarName;
				IssuedDate = issuedDate;
				SharesGranted = sharesGranted;
				GrantPrice = grantPrice;
				Vested = vested;
				Exercisable = exercisable;
				CostBasis = costBasis;
				Proceeds = proceeds;
				CalcedReturn = calcedReturn;
			}
		}
	}

}
