using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.CapControls.Common;
using EM.Utilities.Extensions;

namespace EM.BusinessLogic.CapControls
{
    public class PersonalOutcome
    {
        public string CompanyName { get; set; }
		public string ScenarioName { get; set; }

		public List<InvestorDTO> InvestorList { get; set; }

        public static string GetNumbers(string input)
        {
            return new string(input.Where(c => char.IsDigit(c)).ToArray());
        }

        public static string CalcReturn(decimal costBasis, decimal proceeds)
        {
            if (costBasis == 0)
                return "nm";
            else
                return (proceeds / costBasis).ToString("0.#") + "x";
        }

        public PersonalOutcome()
        {
			InvestorList = new List<InvestorDTO>();
        }

		public class InvestorDTO
		{
			public InvestorInformation investorInfo { get; set; }
			public ClosingInformation closingInfo { get; set; }
			public List<SummaryDTO> SummaryList;
            public List<TotalDTO> TotalList;
            public List<CarveOutDTO> CarveOutList;
            public List<CommonDTO> CommonList;
            public List<RestrictDTO> RestrictList;
            public List<ExerciseDTO> ExerciseList;
			//public List<WarrantDTO> WarrantList;
			public List<ConvertibleDTO> ConvertableList;
			//public List<OptionPlanDTO> OptionPlanList;
			public List<PreferredDTO> PreferredList;
			public List<SAFEDTO> SAFEList;
			public List<SARDTO> SARList;
            public bool IsAPFAppliedOnAnyExercise;

            public InvestorDTO()
            {
				SummaryList = new List<SummaryDTO>();
                TotalList = new List<TotalDTO>();
                CarveOutList = new List<CarveOutDTO>();
                CommonList = new List<CommonDTO>();
                ExerciseList = new List<ExerciseDTO>();
				//WarrantList = new List<WarrantDTO>();
				ConvertableList = new List<ConvertibleDTO>();
				//OptionPlanList = new List<OptionPlanDTO>();
				PreferredList = new List<PreferredDTO>();
				SAFEList = new List<SAFEDTO>();
                SARList = new List<SARDTO>();
            }
		}

		public class InvestorInformation
		{
            public int Id { get; set; }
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
            public int Id { get; set; }
            public string IssuanceName { get; set; }
			public decimal? Shares { get; set; }
			public decimal Proceeds { get; set; }
			public decimal CostBasis { get; set; }
			public string CalcedReturn { get; set; } //"nm" or "#.#x"

			public SummaryDTO (string issuanceName, decimal? shares, decimal proceeds, decimal costBasis)
            {
				IssuanceName = issuanceName;
				Shares = shares;
				Proceeds = proceeds;
				CostBasis = costBasis;
				CalcedReturn = CalcReturn(costBasis, proceeds);
			}

		}

        public class TotalDTO
        {
            public int Id { get; set; }
            public string IssuanceName { get; set; }
            public decimal? Shares { get; set; }
            public decimal Proceeds { get; set; }
            public decimal CostBasis { get; set; }
            public string CalcedReturn { get; set; } //"nm" or "#.#x"
            public decimal Vested { get; set; }
            public decimal ExercisedCurrently { get; set; }
            public decimal ExercisedPreviously { get; set; }
            public decimal Principal { get; set; }
            public decimal AccruedInterest { get; set; }
            public decimal AsConvertedShares { get; set; }

            public TotalDTO(string issuanceName, decimal? shares, decimal proceeds, decimal costBasis)
            {
                IssuanceName = issuanceName;
                Shares = shares;
                Proceeds = proceeds;
                CostBasis = costBasis;
                CalcedReturn = CalcReturn(costBasis, proceeds);
            }

        }

        public class CarveOutDTO
		{
            public int Id { get; set; }
            public string CarveOutName { get; set; }
			public string Method { get; set; }
			public decimal Proceeds { get; set; }

			public CarveOutDTO (string id, string carveOutName, string method, decimal proceeds)
            {
                Id = GetNumbers(id).ToInt();
				CarveOutName = carveOutName;
				Method = method;
				Proceeds = proceeds;
			}
		}

        public class CommonDTO
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public DateTime? IssuedDate { get; set; }
            public decimal SharesIssued { get; set; }
            //public decimal? IssuePrice { get; set; }
            public decimal? PricePerShare { get; set; }
            public decimal Proceeds { get; set; }
            public decimal CostBasis { get; set; }
            public string CalcedReturn { get; set; } //only on Total row "#.#x"

            public CommonDTO()
            {
                SharesIssued = 0;
                // IssuePrice = 0;
                PricePerShare = 0;
                Proceeds = 0;
                CostBasis = 0;
            }

            public CommonDTO(Outcome rec)
            {
                Id = GetNumbers(rec.SeriesID).ToInt();
                Name = rec.SeriesName;
                IssuedDate = rec.IssueDate;
                PricePerShare = rec.PriceCommonShare;

                if (rec.StockDivPaysIn == true)
                {
                    SharesIssued = rec.StockDivPIK;
                    CostBasis = rec.orgLpDividend;
                    Proceeds = rec.StockDivPIK * rec.PriceCommonShare;
                }
                else
                {
                    SharesIssued = rec.Common;
                    CostBasis = rec.CostBasis;
                    Proceeds = rec.Common * rec.PriceCommonShare * rec.ConvFactor;
                }

                CalcedReturn = CalcReturn(CostBasis, Proceeds);
            }

            public CommonDTO(string id, string securityName, DateTime? issuedDate, decimal sharesIssued, decimal? issuePrice, decimal? pricePerShare, decimal proceeds, decimal costBasis, string calcedReturn)
            {
                Id = GetNumbers(id).ToInt();
                Name = securityName;
                IssuedDate = issuedDate;
                SharesIssued = sharesIssued;
                //  IssuePrice = issuePrice;
                PricePerShare = pricePerShare;
                Proceeds = proceeds;
                CostBasis = costBasis;
                CalcedReturn = calcedReturn;
            }
        }

        public class RestrictDTO
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public DateTime? IssuedDate { get; set; }
            public decimal SharesIssued { get; set; }
            //public decimal? IssuePrice { get; set; }
            public decimal? PricePerShare { get; set; }
            public decimal Proceeds { get; set; }
            public decimal CostBasis { get; set; }
            public string CalcedReturn { get; set; } //only on Total row "#.#x"

            public RestrictDTO()
            {
                SharesIssued = 0;
                // IssuePrice = 0;
                PricePerShare = 0;
                Proceeds = 0;
                CostBasis = 0;
            }

            public RestrictDTO(Outcome rec)
            {
                Id = GetNumbers(rec.SeriesID).ToInt();
                Name = rec.SeriesName;
                IssuedDate = rec.IssueDate;
                SharesIssued = rec.Common;
                PricePerShare = rec.PriceCommonShare;
                Proceeds = rec.Common * rec.PriceCommonShare * rec.ConvFactor; //rec.ConverteCommonAmount;
                CostBasis = rec.CostBasis;
                CalcedReturn = CalcReturn(rec.CostBasis, rec.ConverteCommonAmount);
            }

            public RestrictDTO(string id, string securityName, DateTime? issuedDate, decimal sharesIssued, decimal? issuePrice, decimal? pricePerShare, decimal proceeds, decimal costBasis, string calcedReturn)
            {
                Id = GetNumbers(id).ToInt();
                Name = securityName;
                IssuedDate = issuedDate;
                SharesIssued = sharesIssued;
                //  IssuePrice = issuePrice;
                PricePerShare = pricePerShare;
                Proceeds = proceeds;
                CostBasis = costBasis;
                CalcedReturn = calcedReturn;
            }
        }

        public class ExerciseDTO
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public DateTime? IssuedDate { get; set; }
            public decimal Issued { get; set; }
            public decimal Vested { get; set; }
			public decimal? IssuePrice { get; set; }
            public decimal? PricePerShare { get; set; }
            public decimal Proceeds { get; set; }
            public decimal ExercisedCurrently { get; set; }
			public decimal CostBasis { get; set; }
            public decimal ExercisedPreviously { get; set; }
			public string CalcedReturn { get; set; } //only on Total row "#.#x"
            public bool IsAPFApplied { get; set; }
            public string VestMultiple { get; set; }

            public ExerciseDTO()
            {
                Issued = 0;
                IssuePrice = 0;
                PricePerShare = 0;
                Proceeds = 0;
                ExercisedCurrently = 0;
                CostBasis = 0;
                ExercisedPreviously = 0;
                IsAPFApplied = false;
            }
            public ExerciseDTO(string securityName, DateTime? issuedDate, decimal sharesIssued, decimal? issuePrice, decimal? pricePerShare, decimal proceeds, decimal exercisedCurrently, decimal costBasis, decimal exercisedPreviously, string calcedReturn, bool isApfApplied = false)
            {
                Name = securityName;
                IssuedDate = issuedDate;
                Issued = sharesIssued;
                IssuePrice = issuePrice;
                PricePerShare = pricePerShare;
                Proceeds = proceeds;
                ExercisedCurrently = exercisedCurrently;
                CostBasis = costBasis;
                ExercisedPreviously = exercisedPreviously;
                CalcedReturn = calcedReturn;
                IsAPFApplied = isApfApplied;
            }

            public ExerciseDTO(ExerciseDetail rec)
            {
                Id = GetNumbers(rec.SeriesID).ToInt();
                Name = rec.SeriesName + (rec.IsAPFApplied?" *":"");
                IssuedDate = rec.IssueDate;
                Issued = rec.Issued;
                PricePerShare = rec.Price;
                Proceeds = rec.Proceeds;
                ExercisedCurrently = rec.ExCurrently;
                CostBasis = rec.CostBasis;
                ExercisedPreviously = rec.ExPrevious;
                Vested = rec.Available;
                CalcedReturn = CalcReturn(rec.CostBasis, rec.Proceeds);
                IsAPFApplied = rec.IsAPFApplied;
                VestMultiple = rec.VestMultiple;
            }
        }

        // SARs are treated differently in CC vs EM.  Need to see if the SARs are displayed and where in EM currently
		public class SARDTO
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public DateTime? IssuedDate { get; set; }
            public decimal SharesGranted { get; set; }
            public decimal? GrantPrice { get; set; }
            public decimal Vested { get; set; }
            public decimal Exercisable { get; set; }
            public decimal CostBasis { get; set; }
            public decimal Proceeds { get; set; }
            public string CalcedReturn { get; set; } //"#.#x

            public SARDTO()
            {
                SharesGranted = 0;
                GrantPrice = 0;
                Vested = 0;
                Exercisable = 0;
                CostBasis = 0;
                Proceeds = 0;
            }

            public SARDTO(SarsDetail rec)
            {
                Id = GetNumbers(rec.SeriesID).ToInt();
                Name = rec.SeriesName;
                IssuedDate = rec.IssueDate;
                SharesGranted = rec.Issued;
                GrantPrice = rec.Price;
                Vested = rec.Available;
                Exercisable = rec.Available;
                CostBasis = rec.CostBasis;
                Proceeds = rec.Proceeds;
                CalcedReturn = CalcReturn(rec.CostBasis, rec.Proceeds);
            }

            public SARDTO(string sarName, DateTime? issuedDate, decimal sharesGranted, decimal? grantPrice, decimal vested, decimal exercisable, decimal costBasis, decimal proceeds
                , string calcedReturn)
            {
                Name = sarName;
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

        public class ConvertibleDTO
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public DateTime? IssuedDate { get; set; }
            public decimal Issued { get; set; }
			public decimal Principal { get; set; }
            public decimal? ConversionPrice { get; set; }
            public decimal AccruedInterest { get; set; }
            public string OptimalDecision { get; set; }
            public decimal AsConvertedShares { get; set; }
            public decimal Proceeds { get; set; }
            public decimal CostBasis { get; set; }
			public string CalcedReturn { get; set; } //"#.#x

            public ConvertibleDTO()
            {
                Issued = 0;
                Principal = 0;
                ConversionPrice = 0;
                AccruedInterest = 0;
                AsConvertedShares = 0;
                Proceeds = 0;
                CostBasis = 0;
            }

            public ConvertibleDTO(ExerciseConDetail rec)
            {
                Id = GetNumbers(rec.SeriesID).ToInt();
                Name = rec.SeriesName;
                IssuedDate = rec.IssueDate;
                Issued = rec.Issued;
                Principal = rec.Principal;
                ConversionPrice = rec.Price;
                AccruedInterest = rec.Interest;
                OptimalDecision = rec.ConDecision;
                AsConvertedShares = rec.AsConvert;
                Proceeds = rec.Proceeds;
                CostBasis = rec.CostBasis;
                CalcedReturn = CalcReturn(rec.CostBasis, rec.Proceeds);
            }

			public ConvertibleDTO(string exerciseName, DateTime? issuedDate, decimal sharesIssued, decimal principal, decimal? conversionPrice, decimal accruedInterest, string optimalDecision, decimal asConvertedShares
                , decimal proceeds, decimal costBasis, string calcedReturn)
            {
                Name = exerciseName;
                IssuedDate = issuedDate;
                Issued = sharesIssued;
                Principal = principal;
                ConversionPrice = conversionPrice;
                AccruedInterest = accruedInterest;
                OptimalDecision = optimalDecision;
                AsConvertedShares = asConvertedShares;
                Proceeds = proceeds;
                CostBasis = costBasis;
                CalcedReturn = calcedReturn;
            }
        }

        public class PreferredDTO
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public DateTime? IssuedDate { get; set; }
            public decimal Issued { get; set; }
            public decimal IssuePrice { get; set; }
            public string OptimalDecision { get; set; }
            public decimal Proceeds { get; set; }
            public decimal CostBasis { get; set; }
            public string CalcedReturn { get; set; } //"#.#x

            public PreferredDTO()
            {
                Issued = 0;
                IssuePrice = 0;
                Proceeds = 0;
                CostBasis = 0;
            }

            public PreferredDTO(PrefDetailData rec)
            {
                Id = GetNumbers(rec.SeriesID).ToInt();
                Name = rec.SeriesName;
                IssuedDate = rec.IssueDate;
                Issued = rec.OptCommonShares;
                //IssuePrice = rec.OptBasePreference/rec.OptCommonShares;
                OptimalDecision = rec.CalcChoiceText;
                Proceeds = rec.OptTotal;
                CostBasis = rec.CostBasis;
                CalcedReturn = CalcReturn(rec.CostBasis, rec.OptTotal); 
            }

            public PreferredDTO(string preferredName, DateTime? issuedDate, decimal sharesIssued, decimal issuePrice, string optimalDecision, decimal proceeds, decimal costBasis, string calcedReturn)
            {
                Name = preferredName;
                IssuedDate = issuedDate;
                Issued = sharesIssued;
                IssuePrice = issuePrice;
                OptimalDecision = optimalDecision;
                Proceeds = proceeds;
                CostBasis = costBasis;
                CalcedReturn = calcedReturn;
            }
        }

        public class SAFEDTO
        {
            public int Id { get; set; }
            public string SAFEName { get; set; }
            public DateTime? IssuedDate { get; set; }
            public decimal Principal { get; set; }
            public decimal? ConversionPrice { get; set; }
            public string OptimalDecision { get; set; }
            public decimal AsConverteShares { get; set; }
            public decimal Proceeds { get; set; }
            public string CalcedReturn { get; set; } //"#.#x

            public SAFEDTO(int id, string safeName, DateTime? issuedDate, decimal principal, decimal? conversionPrice, string optimalDecision, decimal asConverteShares, decimal proceeds, string calcedReturn)
            {
                Id = id;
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



        //public class WarrantDTO
        //{
        //	public string WarrantName { get; set; }
        //	public DateTime? IssuedDate { get; set; }
        //	public decimal Shares { get; set; }
        //	public decimal? SharePrice { get; set; }
        //	public decimal? PricePerShare { get; set; }
        //	public decimal CostBasis { get; set; }
        //	public decimal Proceeds { get; set; }
        //	public string CalcedReturn { get; set; } //"#.#x

        //	public WarrantDTO(string warrantName, DateTime? issuedDate, decimal shares, decimal? sharePrice, decimal? pricePerShare, decimal costBasis, decimal proceeds, string calcedReturn)
        //          {
        //		WarrantName = warrantName;
        //		IssuedDate = issuedDate;
        //		Shares = shares;
        //		SharePrice = sharePrice;
        //		PricePerShare = pricePerShare;
        //		CostBasis = costBasis;
        //		Proceeds = proceeds;
        //		CalcedReturn = calcedReturn;
        //	}
        //}

        //public class ConvertibleDebtDTO
        //{
        //	public string DebtName { get; set; }
        //	public DateTime? IssuedDate { get; set; }
        //	public decimal Principal { get; set; }
        //	public decimal? ConversionPrice { get; set; }
        //	public decimal AccruedInterest { get; set; }
        //	public string OptimalDecision { get; set; }
        //	public decimal AsConverteShares { get; set; }
        //	public decimal Proceeds { get; set; }
        //	public string CalcedReturn { get; set; } //"#.#x

        //	public ConvertibleDebtDTO (string debtName, DateTime? issuedDate, decimal principal, decimal? conversionPrice, decimal accruedInterest, string optimalDecision, decimal asConverteShares
        //							   , decimal proceeds, string calcedReturn)
        //          {
        //		DebtName = debtName;
        //		IssuedDate = issuedDate;
        //		Principal = principal;
        //		ConversionPrice = conversionPrice;
        //		AccruedInterest = accruedInterest;
        //		OptimalDecision = optimalDecision;
        //		AsConverteShares = asConverteShares;
        //		Proceeds = proceeds;
        //		CalcedReturn = calcedReturn;
        //	}
        //}

        //public class OptionPlanDTO
        //{
        //	public string PlanName { get; set; }
        //	public DateTime? IssueDate { get; set; }
        //	public decimal SharesGranted { get; set; }
        //	public decimal? GrantPrice { get; set; }
        //	public decimal Vested { get; set; }
        //	public decimal Exercisable { get; set; }
        //	public decimal CostBasis { get; set; }
        //	public decimal Proceeds { get; set; }
        //	public string CalcedReturn { get; set; } //"#.#x

        //	public  OptionPlanDTO(string planName, DateTime? issueDate, decimal sharesGranted, decimal? grantPrice, decimal vested, decimal exercisable, decimal costBasis, decimal proceeds
        //						  , string calcedReturn)
        //          {
        //		PlanName = planName;
        //		IssueDate = issueDate;
        //		SharesGranted = sharesGranted;
        //		GrantPrice = grantPrice;
        //		Vested = vested;
        //		Exercisable = exercisable;
        //		CostBasis = costBasis;
        //		Proceeds = proceeds;
        //		CalcedReturn = calcedReturn;
        //	}
        //}

        //public class PreferredStockDTO
        //{
        //	public string PreferredName { get; set; }
        //	public DateTime? IssuedDate { get; set; }
        //	public decimal SharesIssued { get; set; }
        //	public decimal? IssuePrice { get; set; }
        //	public string OptimalDecision { get; set; }
        //	public decimal CostBasis { get; set; }
        //	public decimal Proceeds { get; set; }
        //	public string CalcedReturn { get; set; } //"#.#x

        //	public PreferredStockDTO(string preferredName, DateTime? issuedDate, decimal sharesIssued, decimal? issuePrice, string optimalDecision, decimal costBasis, decimal proceeds
        //							 , string calcedReturn)
        //          {
        //		PreferredName = preferredName;
        //		IssuedDate = issuedDate;
        //		SharesIssued = sharesIssued;
        //		IssuePrice = issuePrice;
        //		OptimalDecision = optimalDecision;
        //		CostBasis = costBasis;
        //		Proceeds =proceeds;
        //		CalcedReturn = calcedReturn;
        //	}
        //}

        //tentative, don't have mock up yet for SAR
    }

}
