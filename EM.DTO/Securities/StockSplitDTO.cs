using System;

namespace EM.DTO.Securities
{
    public class StockSplitDTO
    {
        public int Id { get; set; }
        public DateTime SplitRecordDate { get; set; }
        public decimal ConversionFactorPostSplit { get; set; }
        public decimal ConversionFactorPreSplit { get; set; }
        public string FractionalShareRounding { get; set; } //enum
        public string StockPriceRounding { get; set; } //enum
        public int PriceRoundingPrecision { get; set; }
        public DateTime DeclarationDate { get; set; }
        public DateTime PayableDate { get; set; }
        public DateTime ExDate { get; set; }
        public bool ApprovedForProcessing { get; set; }
        public DateTime ApprovalDate { get; set; }
        public decimal? ApprovalUser { get; set; }
        public decimal Numerator { get; set; }
        public decimal Denominator { get; set; }
        public DateTime? ProcessingBeginDate { get; set; }
        public DateTime? ProcessingEndDate { get; set; }
        public string JobStatus { get; set; }
        public string SplitType { get; set; }
        
    }
}
