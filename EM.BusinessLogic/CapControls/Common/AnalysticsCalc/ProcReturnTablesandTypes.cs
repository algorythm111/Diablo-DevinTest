using System;
using System.Linq;
using System.Collections.Generic;
using System.Data;
using EM.BusinessLogic.CapControls.Common.AnalyticsCalc;
using EM.BusinessLogic.CapControls.Enum;
using NewRelic.Api.Agent;

//	This file contains types that are returned by stored procedures or for
//	internal types that can't be anonymous for one reason or another
namespace EM.BusinessLogic.CapControls.AnalyticsCalculation
{

	public class NewIssues
	{
		public string SecuritySeriesID { get; set; }
		public int AffiliateID { get; set; }
		public decimal UnitsIssued { get; set; }
		public string ClientProvidedID { get; set; }
		public DateTime? OriginalIssueDate { get; set; }
		public DateTime? CancellationDate { get; set; }
		public byte SeriesIssueStatusID { get; set; }
		public DateTime? VestStartDate { get; set; }
		public int? AttachmentGroupID { get; set; }
		public string TaxID { get; set; }
		public string LegalName { get; set; }
		public decimal? CostBasis { get; set; }
		public bool IsRestricted { get; set; }
		public DateTime? CiOriginalIssueDate { get; set; }
		public DateTime? GiExpirationDate { get; set; }
		public DateTime? GiTerminationDate { get; set; }
		public decimal? GiExercisePrice { get; set; }
		public SecurityMacTypes SecurityIssueMacroTypeID { get; set; }
		public SecurityIssueTypes SecurityIssueTypeID { get; set; }
		public string PoOWScheduleID { get; set; }
		public DateTime? SariExpirationDate { get; set; }
		public decimal? SariExercisePrice { get; set; }
		public byte? SariType { get; set; }
		public decimal? DiDebtIssued { get; set; }
		public string IssueID { get; set; }
		public Guid IssueGUID { get; set; }
		public override string ToString()
		{
			string d12 = Utility.DecimalFormat(12);
			var d12List = new int[] { 2, 16, 21, 23 }
				.Select(id => new SpecialFormat(id, d12)).ToArray();
			string format = Utility.BuildFormatString(25, d12List);
			return string.Format(format,
				SecuritySeriesID, AffiliateID, UnitsIssued, ClientProvidedID, OriginalIssueDate, CancellationDate,
				SeriesIssueStatusID, VestStartDate, AttachmentGroupID, TaxID, LegalName, CostBasis, IsRestricted ? 1 : 0, CiOriginalIssueDate,
				GiExpirationDate, GiTerminationDate, GiExercisePrice, (byte)SecurityIssueMacroTypeID, (byte)SecurityIssueTypeID, PoOWScheduleID,
				SariExpirationDate, SariExercisePrice, SariType, DiDebtIssued, IssueID);
		}
	}

    public class CascadeOptionAnalysis
    {
        public string IssueID { get; set; }   // 0
        public string IssueName { get; set; }   // 1
        public int? InvestorID { get; set; }    // 2
        public string InvestorName { get; set; }    // 3
        public string SecuritySeriesID { get; set; }  // 4
        public string SecuritySeriesName { get; set; }  // 5
        public decimal? ExercisePrice { get; set; } // 6
        public decimal? NumberOfOptions { get; set; }   // 7
        public byte GrantType { get; set; } // 8
        public decimal? NumberOfRights { get; set; }    // 9
        public string WarrantConvertsInto { get; set; }   // 10
        public bool? WarrantIntoCommon { get; set; }    // 11
        public byte? WarrantIntoSeniority { get; set; } // 12
        public string WarrantIntoSeriesName { get; set; }   // 13
        public DateTime? OriginalIssueDate { get; set; }    // 14
        public decimal? UnitsIssued { get; set; }   // 15
        public string ClientProvidedID { get; set; }    // 16
        public decimal? ExPrevious { get; set; }    // 17
        public bool? IsAPFApplied { get; set; }
        public string AwardType { get; set; }
        public decimal? VestTriggerMultiple { get; set; }
        public decimal? PIUGrantPrice { get; set; }

        public override string ToString()
        {
            //	Create decimal formats
            string d12 = Utility.DecimalFormat(12);

            //	0-based "id's" of properties that will need decimal format
            var d12List = new int[] { 6, 7, 9, 15, 17 }.Select(id => new SpecialFormat(id, d12));

            //	Concatenate the format list
            var formatList = d12List.ToArray();

            //	Build format string
            string format = Utility.BuildFormatString(18, formatList);
            return string.Format(format, IssueID, IssueName, InvestorID, InvestorName, SecuritySeriesID, SecuritySeriesName,
                ExercisePrice, NumberOfOptions, GrantType, NumberOfRights, WarrantConvertsInto, WarrantIntoCommon,
                WarrantIntoSeniority, WarrantIntoSeriesName, OriginalIssueDate, UnitsIssued, ClientProvidedID, ExPrevious, 
                IsAPFApplied, AwardType, VestTriggerMultiple, PIUGrantPrice);
        }
    }

    public class CascadeOutcomeBaseData
    {
        public string IssueID { get; set; }    // 0
        public string IssueName { get; set; }   // 1
        public int InvestorID { get; set; } // 2
        public string InvestorName { get; set; }    // 3
        public string SecuritySeriesID { get; set; }   // 4
        public string SecuritySeriesName { get; set; }  // 5
        public decimal RedemptionDividend { get; set; } // 6
        public decimal LiquidationDividend { get; set; }    // 7
        public decimal ConvertedDividend { get; set; }  // 8
        public byte? DivCalcTypeID { get; set; }    // 9
        public byte? CalcFrequency { get; set; }    // 10
        public byte? DivPaymentTypeID { get; set; } // 11
        public DateTime? DivStartDate { get; set; } // 12
        public byte? DaysInYear { get; set; }   // 13
        public decimal RedemptionDividendPrin { get; set; } // 14
        public decimal LiquidationDividendPrin { get; set; }    // 15
        public decimal ConvertedDividendPrin { get; set; }  // 16
        public decimal RedemptionLiquidation { get; set; }  // 17
        public decimal BaseLiquidation { get; set; }    // 18
        public decimal ConvertedLiquidation { get; set; }   // 19
        public decimal NumberOfPreferred { get; set; }  // 20
        public decimal NumberOfCommon { get; set; } // 21
        public decimal NumberOfRestricted { get; set; } // 22
        public bool? IsPreferred { get; set; }  // 23
        public bool? IsRestricted { get; set; } // 24
        public byte? Seniority { get; set; }    // 25
        public bool IsParticipating { get; set; }   // 26
        public decimal? PercentCap { get; set; }    // 27
        public decimal? FixedCap { get; set; }  // 28
        public decimal? SeriesCap { get; set; } // 29
        public bool? IncludeDivCap { get; set; }    // 30
        public byte? PaysInID { get; set; } // 31
        public decimal? StockPaymentType { get; set; }  // 32
        public DateTime? OriginalIssueDate { get; set; }    // 33
        public SecurityIssueTypes SecurityIssueTypeID { get; set; } // 34
        public decimal? CostBasis { get; set; } // 35
        public string ClientProvidedID { get; set; }    // 36
        public decimal? PricePerUnit { get; set; }  // 37
        public bool? IsRedeemableOnly { get; set; } // 38
        public decimal ConvFactor { get; set; } // 39
        public decimal? RedeemableShares { get; set; }  // 40

        [Transaction]
        public override string ToString()
        {

            //	Create decimal formats
            string d1 = Utility.DecimalFormat(1);
            string d6 = Utility.DecimalFormat(6);
            string d12 = Utility.DecimalFormat(12);
            string d10 = Utility.DecimalFormat(10);
            string d11 = Utility.DecimalFormat(11);

            //	0-based "id's" of properties that will need decimal format
            var d1List = new int[] { 6, 7, 8 }.Select(id => new SpecialFormat(id, d1));
            var d6List = new int[] { 17, 18, 19, 29 }.Select(id => new SpecialFormat(id, d6));
            var d10List = new int[] { 21, 22 }.Select(id => new SpecialFormat(id, d10));
            var d11List = new int[] { 14, 15, 16, 20 }.Select(id => new SpecialFormat(id, d11));
            var d12List = new int[] { 27, 28, 32, 35, 37, 39, 40 }.Select(id => new SpecialFormat(id, d12));

            //	Concatenate the format list
            var formatList = d1List.Concat(d6List).Concat(d10List).Concat(d11List).Concat(d12List).ToArray();

            //	Build format string
            string format = Utility.BuildFormatString(41, formatList);
            return string.Format(format,
                IssueID, IssueName, InvestorID, InvestorName, SecuritySeriesID, SecuritySeriesName, RedemptionDividend,
                LiquidationDividend, ConvertedDividend, DivCalcTypeID, CalcFrequency, DivPaymentTypeID, DivStartDate,
                DaysInYear, RedemptionDividendPrin, LiquidationDividendPrin, ConvertedDividendPrin, RedemptionLiquidation,
                BaseLiquidation, ConvertedLiquidation, NumberOfPreferred, NumberOfCommon, NumberOfRestricted, IsPreferred,
                IsRestricted, Seniority, IsParticipating, PercentCap, FixedCap, SeriesCap, IncludeDivCap, PaysInID, StockPaymentType,
                OriginalIssueDate, (byte)SecurityIssueTypeID, CostBasis, ClientProvidedID, PricePerUnit, IsRedeemableOnly, ConvFactor, RedeemableShares);
        }
    }

    public class tempInclusionDates
    {
        public string IssueID { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public SeriesIssueStatus SeriesIssueStatusID { get; set; }
        public decimal? UnitsExercised { get; set; }
        public decimal TotalUnits { get; set; }

        [Transaction]
        public override string ToString()
        {
            string d12 = Utility.DecimalFormat(12);
            var d12List = new int[] { 4, 5 }
                .Select(id => new SpecialFormat(id, d12)).ToArray();
            string format = Utility.BuildFormatString(6, d12List);
            return string.Format(format, IssueID, StartDate, EndDate, (int)SeriesIssueStatusID, UnitsExercised, TotalUnits);
        }
    }

    public class VestedUnitsIssueLevel
    {
        public int? AffiliateID { get; set; }
        public string IssueID { get; set; }
        public decimal VestedUnits { get; set; }
        public override string ToString()
        {
            string d12 = Utility.DecimalFormat(12);
            string format = Utility.BuildFormatString(3, new SpecialFormat(2, d12));
            return string.Format(format, AffiliateID, IssueID, VestedUnits);
        }
    }
    public class VestedUnits
    {
        public string IssueID { get; set; }
        public int AffiliateID { get; set; }
        public string ScheduleID { get; set; }
        public short Ordinal { get; set; }
        public decimal UnitsVested { get; set; }

        [Transaction]
        public override string ToString()
        {
            string d12 = Utility.DecimalFormat(12);
            string format = Utility.BuildFormatString(5, new SpecialFormat(4, d12));
            return string.Format(format, IssueID, AffiliateID, ScheduleID, Ordinal, UnitsVested);
        }
    }
    public class VestedUnitsScheduleLevel
    {
        public short? Ordinal { get; set; }
        public string Name { get; set; }
        public DateTime? OriginalIssueDate { get; set; }
        public decimal? UnitsIssued { get; set; }
        public decimal? PercentAllowedToVest { get; set; }
        public short? StartMonth { get; set; }
        public short? EndMonth { get; set; }
        public bool? IsInstantlyVesting { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal? UnitsToVest { get; set; }
        public decimal? AvailableToExercise { get; set; }
        public string IssueID { get; set; }
        public int? AffiliateID { get; set; }
        public string SecuritySeriesID { get; set; }

        [Transaction]
        public override string ToString()
        {
            string d12 = Utility.DecimalFormat(12);
            var d12List = new int[] { 10, 11 }
                .Select(id => new SpecialFormat(id, d12)).ToArray();
            string format = Utility.BuildFormatString(15, d12List);
            return string.Format(format,
                Ordinal, Name, OriginalIssueDate, UnitsIssued, PercentAllowedToVest, StartMonth, EndMonth, IsInstantlyVesting,
                StartDate, EndDate, UnitsToVest, AvailableToExercise, IssueID, AffiliateID, SecuritySeriesID);
        }
    }
    public class SeriesDebtDetail
    {
        public string SecuritySeriesID { get; set; }
        public Guid SecuritySeriesGUID { get; set; }
        public string IssueID { get; set; }
        public DebtPaymentType PaymentTypeID { get; set; }
        public DebtCalcType CalcTypeID { get; set; }
        public decimal Principal { get; set; }
        public DebtFreqency FrequencyID { get; set; }
        public bool IsAmortized { get; set; }
        public string DebtName { get; set; }
        public decimal ConvertPPS { get; set; }
        public string ConvertSeriesID { get; set; }
        public decimal ConvertDiscount { get; set; }
        public bool? ConvertInterestCT { get; set; }
        public decimal TotalUnits { get; set; }
        public SecurityIssueTypes SecurityIssueTypeID { get; set; }
        public decimal? DebtConverted { get; set; }
        public decimal? DebtUnconverted { get; set; }
        public decimal UnitsIssued { get; set; }
        public string Name { get; set; }
        public byte IsConvertible { get; set; }
        public bool DebtIntoCommon { get; set; }
        public DateTime? ComDate { get; set; }
        public DateTime MaturityDate { get; set; }
        public int AffiliateID { get; set; }
        public string ClientProvidedID { get; set; }
        public DateTime? OriginalIssueDate { get; set; }
        public string SeriesIssueStatusDesc { get; set; }
        public DebtDaysYears DaysInYear { get; set; }
        public string DebtType { get; set; }

        [Transaction]
        public override string ToString()
        {
            string d12 = Utility.DecimalFormat(12);
            var d12List = new int[] { 4, 8, 10, 12, 14, 15, 16 }
                .Select(id => new SpecialFormat(id, d12)).ToArray();
            string format = Utility.BuildFormatString(27, d12List);
            return string.Format(format, SecuritySeriesID, IssueID, (byte)PaymentTypeID, (byte)CalcTypeID, Principal, (byte)FrequencyID, IsAmortized, DebtName,
                                    ConvertPPS, ConvertSeriesID, ConvertDiscount, ConvertInterestCT, TotalUnits, (byte)SecurityIssueTypeID, DebtConverted,
                                    DebtUnconverted, UnitsIssued, Name, IsConvertible, DebtIntoCommon, ComDate, MaturityDate, AffiliateID,
                                    ClientProvidedID, OriginalIssueDate, SeriesIssueStatusDesc, (byte)DaysInYear, DebtType);
        }
    }
    public class CascadeOptionAnalysisDebt
    {
        public string IssueID { get; set; }
        public string SecuritySeriesID { get; set; }
        public DebtCalcType CalcTypeID { get; set; }
        public decimal ConvertPPS { get; set; }
        public DebtPaymentType PaymentTypeID { get; set; }
        public int InvestorID { get; set; }
        public decimal Principal { get; set; }
        public DebtFreqency FrequencyID { get; set; }
        public bool IsAmortized { get; set; }
        public string ConvertSeriesID { get; set; }
        public decimal ConvertDiscount { get; set; }
        public bool? ConvertIntersectCT { get; set; }
        public decimal? DebtConverted { get; set; }
        public decimal? DebtUnconverted { get; set; }
        public bool DebtIntoCommon { get; set; }
        public byte? DebtIntoSeniority { get; set; }
        public string DebtIntoSeriesName { get; set; }
        public DateTime? OriginalIssueDate { get; set; }
        public string SecuritySeriesName { get; set; }
        public string ClientProvidedID { get; set; }
        public decimal UnitsIssued { get; set; }
        public decimal ExPrevious { get; set; }
        public bool IsAPFApplied { get; set; }

        [Transaction]
        public override string ToString()
        {
            string d12 = Utility.DecimalFormat(12);
            var d12List = new int[] { 3, 6, 10, 12, 13, 20, 21 }
                .Select(id => new SpecialFormat(id, d12)).ToArray();
            string format = Utility.BuildFormatString(22, d12List);
            return string.Format(format, IssueID, SecuritySeriesID, (byte)CalcTypeID, ConvertPPS, (byte)PaymentTypeID, InvestorID, Principal,
                                        (byte)FrequencyID, IsAmortized, ConvertSeriesID, ConvertDiscount, ConvertIntersectCT, DebtConverted,
                                        DebtUnconverted, DebtIntoCommon, DebtIntoSeniority, DebtIntoSeriesName, OriginalIssueDate,
                                        SecuritySeriesName, ClientProvidedID, UnitsIssued, ExPrevious, IsAPFApplied);
        }
    }

    public class CascadeOutcomeConvertDebt
    {
        public string IssueID { get; set; }
        public int InvestorID { get; set; }
        public string InvestorName { get; set; }
        public string PreferredSeriesID { get; set; }
        public string DebtSeriesID { get; set; }
        public string SecuritySeriesName { get; set; }
        public decimal RedemptionDividend { get; set; }
        public decimal LiquidationDividend { get; set; }
        public decimal ConvertedDividend { get; set; }
        public decimal RedemptionLiquidation { get; set; }
        public decimal BaseLiquidation { get; set; }
        public decimal ConvertedLiquidation { get; set; }
        public decimal NumberOfPreferred { get; set; }
        public decimal NumberOfCommon { get; set; }
        public decimal NumberOfRestricted { get; set; }
        public bool IsPreferred { get; set; }
        public bool IsRestricted { get; set; }
        public byte Seniority { get; set; }
        public bool IsParticipating { get; set; }
        public decimal? PercentCap { get; set; }
        public decimal? FixedCap { get; set; }
        public decimal? SeriesCap { get; set; }
        public bool? IncludeDivCap { get; set; }
        public decimal ExercisePrice { get; set; }
        public decimal BasePrefPrice { get; set; }
        public decimal ConDelta { get; set; }
        public byte? PaysInID { get; set; }
        public decimal? StockPaymentType { get; set; }
        public DateTime OriginalIssueDate { get; set; }
        public bool IsRedeemableOnly { get; set; }
        public SecurityIssueTypes SeriesIssueType { get; set; }
        public decimal ConvFactor { get; set; }
        public decimal PricePerUnit { get; set; }

        [Transaction]
        public override string ToString()
        {
            string d12 = Utility.DecimalFormat(12);
            var d12List = new int[] { 6, 7, 8, 9, 10, 11, 12, 13, 14, 19, 20, 21, 23, 24, 25, 27, 31, 32 }
                .Select(id => new SpecialFormat(id, d12)).ToArray();
            string format = Utility.BuildFormatString(33, d12List);
            return string.Format(format, IssueID, InvestorID, InvestorName, PreferredSeriesID, DebtSeriesID, SecuritySeriesName,
                                    RedemptionDividend, LiquidationDividend, ConvertedDividend, RedemptionLiquidation, BaseLiquidation, ConvertedLiquidation,
                                    NumberOfPreferred, NumberOfCommon, NumberOfRestricted, IsPreferred, IsRestricted, Seniority, IsParticipating,
                                    PercentCap, FixedCap, SeriesCap, IncludeDivCap, ExercisePrice, BasePrefPrice, ConDelta, PaysInID, StockPaymentType,
                                    OriginalIssueDate, IsRedeemableOnly, (int)SeriesIssueType, ConvFactor, PricePerUnit);
        }
    }
    public class CascadeOutcomeConvertWarrant
    {
        public string IssueID { get; set; }    // 0
        public int InvestorID { get; set; } // 1
        public string InvestorName { get; set; }    // 2
        public string PreferredSeriesID { get; set; }  // 3
        public string WarrantSeriesID { get; set; }    // 4
        public string SecuritySeriesName { get; set; }  // 5
        public decimal RedemptionDividend { get; set; } // 6
        public decimal LiquidationDividend { get; set; }    // 7
        public decimal ConvertedDividend { get; set; }  // 8
        public decimal RedemptionLiquidation { get; set; }  // 9
        public decimal BaseLiquidation { get; set; }    // 10
        public decimal ConvertedLiquidation { get; set; }   // 11
        public decimal NumberOfPreferred { get; set; }  // 12
        public decimal NumberOfCommon { get; set; } // 13
        public decimal NumberOfRestricted { get; set; } // 14
        public bool IsPreferred { get; set; }   // 15
        public bool IsRestricted { get; set; }  // 16
        public byte Seniority { get; set; } // 17
        public bool IsParticipating { get; set; }   // 18
        public decimal? PercentCap { get; set; }    // 19
        public decimal? FixedCap { get; set; }  // 20
        public decimal? SeriesCap { get; set; } // 21
        public bool? IncludeDivCap { get; set; }    // 22
        public decimal ExercisePrice { get; set; }  // 23
        public decimal BasePrefPrice { get; set; }  // 24
        public decimal WarDelta { get; set; }   // 25
        public byte? PaysInID { get; set; } // 26
        public decimal? StockPaymentType { get; set; }  // 27
        public DateTime OriginalIssueDate { get; set; } // 28
        public bool IsRedeemableOnly { get; set; }  // 29
        public SeriesIssueStatus SeriesIssueStatusID { get; set; }  // 30
        public int SeriesIssueType { get; set; }    // 31
        public decimal ConvFactor { get; set; } // 32
        public decimal PricePerUnit { get; set; }   // 33

        [Transaction]
        public override string ToString()
        {
            string d1 = Utility.DecimalFormat(1);
            string d6 = Utility.DecimalFormat(6);
            string d10 = Utility.DecimalFormat(10);
            string d12 = Utility.DecimalFormat(12);

            var d1List = new int[] { 6, 7, 8, 13, 14 }.Select(id => new SpecialFormat(id, d1));
            var d6List = new int[] { 9, 10, 11, 12, 21 }.Select(id => new SpecialFormat(id, d6));
            var d10List = new int[] { 24, 25 }.Select(id => new SpecialFormat(id, d10));
            var d12List = new int[] { 19, 20, 23, 27, 32, 33 }.Select(id => new SpecialFormat(id, d12));

            var list = d1List.Concat(d6List).Concat(d10List).Concat(d12List).ToArray();

            string format = Utility.BuildFormatString(34, list);
            return string.Format(format, IssueID, InvestorID, InvestorName, PreferredSeriesID, WarrantSeriesID, SecuritySeriesName,
                                    RedemptionDividend, LiquidationDividend, ConvertedDividend, RedemptionLiquidation, BaseLiquidation, ConvertedLiquidation,
                                    NumberOfPreferred, NumberOfCommon, NumberOfRestricted, IsPreferred, IsRestricted, Seniority, IsParticipating,
                                    PercentCap, FixedCap, SeriesCap, IncludeDivCap, ExercisePrice, BasePrefPrice, WarDelta, PaysInID, StockPaymentType,
                                    OriginalIssueDate, IsRedeemableOnly, (byte)SeriesIssueStatusID, SeriesIssueType, ConvFactor, PricePerUnit);
        }
    }


    public class VestedUnitsIssueCache
    {
        private string _issueID;
        private int? _affiliateID;
        private DateTime? _calcDate;
        private int? _scenarioID;
        private DateTime? _terminationDate;
        private List<VestedUnitsIssueLevel> _cache;

        [Transaction]
        public bool IsCached(string issueID, int? affiliateID, DateTime? calcDate, int? scenarioID, DateTime? terminationDate)
        {
            return _cache != null && issueID == _issueID && affiliateID == _affiliateID &&
                calcDate == _calcDate && scenarioID == _scenarioID && terminationDate == _terminationDate;
        }

        [Transaction]
        public List<VestedUnitsIssueLevel> GetCache(string issueID, int? affiliateID, DateTime? calcDate, int? scenarioID, DateTime? terminationDate)
        {
            return IsCached(issueID, affiliateID, calcDate, scenarioID, terminationDate) ? _cache : null;
        }

        [Transaction]
        public void SetCache(string issueID, int? affiliateID, DateTime? calcDate, int? scenarioID, DateTime? terminationDate, List<VestedUnitsIssueLevel> data)
        {
            _issueID = issueID;
            _affiliateID = affiliateID;
            _calcDate = calcDate;
            _scenarioID = scenarioID;
            _terminationDate = terminationDate;
            _cache = data;
        }
    }
}