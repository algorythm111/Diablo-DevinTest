using EM.BusinessLogic.Securities.Validation;
using FluentValidation.Results;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Securities
{
    public class BlackoutAssignment
    {
        public bool AllEquityHolders { get; set; }
        public bool NamedExecutives { get; set; }
        public bool Officers { get; set; }
        public bool Insiders { get; set; }
        public bool Section16Insiders { get; set; }
        public bool Directors { get; set; }
        public bool TenPercentShareholders { get; set; }

        [Trace]
        public ValidationResult Validate()
        {
            var validator = new BlackoutAssignmentValidator();
            return validator.Validate(this);
        }
    }
}
