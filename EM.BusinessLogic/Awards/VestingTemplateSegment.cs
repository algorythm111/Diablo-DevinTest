using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Validation;
using EM.BusinessLogic.Common.Enums;
using FluentValidation.Results;

namespace EM.BusinessLogic.Awards
{
    public class VestingTemplateSegment
    {
        public int SegmentNumber { get; set; }
        public VestFrequency VestFrequency { get; set; }
        public decimal PeriodicUnits { get; set; }
        public CommonDateType PeriodicUnitType { get; set; }
        public decimal VestingPercent { get; set; }

        public bool IsValid { get; set; }
        public ValidationResult Validate()
        {
            var validator = new VestingTemplateSegmentValidator();
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }

    }
}
