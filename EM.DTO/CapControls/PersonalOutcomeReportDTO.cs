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

		public List<InvestorDTO> InvestorList { get; set; }

		public class InvestorDTO
		{
            public InvestorInformation investorInfo { get; set; }
            public ClosingInformation closingInfo { get; set; }
            public List<SummaryDTO> SummaryList;
            public List<CommonDTO> CommonList;
            public List<RestrictDTO> RestrictList;
            public List<CarveOutDTO> CarveOutList;
            public List<ExerciseDTO> ExerciseList;
            //public List<WarrantDTO> WarrantList;
            public List<ConvertibleDTO> ConvertableList;
            //public List<OptionPlanDTO> OptionPlanList;
            public List<PreferredDTO> PreferredList;
            public List<SAFEDTO> SAFEList;
            public List<SARDTO> SARList;
            public List<TotalDTO> TotalList;
            public bool IsAPFAppliedOnAnyExercise;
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
		}

		public class ClosingInformation
		{
			public DateTime ProjectedExitDate { get; set; }
			public decimal EnterpriseValue { get; set; }
			public decimal ProjectedDistributableAmount { get; set; }
			public decimal ProjectedPricePerShare { get; set; }
		}

        public class SummaryDTO
        {
            public int Id { get; set; }
            public string IssuanceName { get; set; }
            public decimal? Shares { get; set; }
            public decimal Proceeds { get; set; }
            public decimal CostBasis { get; set; }
            public string CalcedReturn { get; set; } //"nm" or "#.#x"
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
        }

        public class CarveOutDTO
        {
            public int Id { get; set; }
            public string CarveOutName { get; set; }
            public string Method { get; set; }
            public decimal Proceeds { get; set; }
		}

        public class CommonDTO
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public DateTime? IssuedDate { get; set; }
            public decimal SharesIssued { get; set; }
            public decimal? PricePerShare { get; set; }
            public decimal Proceeds { get; set; }
            public decimal CostBasis { get; set; }
            public string CalcedReturn { get; set; } //only on Total row "#.#x"
        }

        public class RestrictDTO
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public DateTime? IssuedDate { get; set; }
            public decimal SharesIssued { get; set; }
            public decimal? PricePerShare { get; set; }
            public decimal Proceeds { get; set; }
            public decimal CostBasis { get; set; }
            public string CalcedReturn { get; set; } //only on Total row "#.#x"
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
		}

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
		//}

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
        }

        //tentative, don't have mock up yet for SAR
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
		}
	}

}
