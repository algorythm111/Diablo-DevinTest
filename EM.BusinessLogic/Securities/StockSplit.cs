using System;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Securities.Enums;
using EM.BusinessLogic.Securities.Validation;
using FluentValidation.Results;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Securities
{
    public class StockSplit : BaseEntity
    {
        public DateTime SplitRecordDate { get; set; }
        public decimal ConversionFactorPostSplit { get; set; }
        public decimal ConversionFactorPreSplit { get; set; }
        public RoundingRule FractionalShareRounding { get; set; }
        public RoundingRule StockPriceRounding { get; set; }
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
        public SplitType? SplitType { get; set; }

        [Trace]
        public ValidationResult Validate()
        {
            var validator = new StockSplitValidator();
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }
    }
}
