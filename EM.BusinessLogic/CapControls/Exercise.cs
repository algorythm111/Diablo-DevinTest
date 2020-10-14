using System;

namespace EM.BusinessLogic.CapControls
{

    public class Exercise
    {

        public decimal Price { get; set; }
        public decimal Shares { get; set; }
        public decimal Amount { get; set; }
        public decimal Rights { get; set; }
        public decimal SARTotalCash { get; set; }
        public decimal SARAmount { get; set; }
        public bool Include { get; set; }
        public byte ExType { get; set; } //ExerciseTypes enum
        public decimal ConShares { get; set; }
        public decimal ConProceeds { get; set; }
        public decimal ConAvailableToConvert { get; set; }
        public decimal ConUnconverted { get; set; }
        public int? ConvertsInto { get; set; }
        public bool ConvertsToCommon { get; set; }
        public int ConvertsSeniority { get; set; }
        public string ConvertsSeriesName { get; set; }
        public decimal TotalConDebtToPay { get; set; }
        public decimal ConAsIfConvertetal { get; set; }
        public DateTime IssueDate { get; set; }
        public decimal Issued { get; set; }
        public int InvestorID { get; set; }
        public int SeriesID { get; set; }
        public string SeriesName { get; set; }
        public string ID { get; set; }
        public decimal ExPrevious { get; set; }
        public Guid UniqueID { get; set; }
        public decimal CostBasis { get; set; }
    }
}
