using FluentValidation;

namespace EM.BusinessLogic.Termination.Validation
{
    public class QualificationConditionValidator : AbstractValidator<QualificationCondition>
    {
        public QualificationConditionValidator()
        {
            RuleFor(x => x.Operator).NotEmpty();
            RuleFor(x => x.TextValue).MaximumLength(4000);
            RuleFor(x => x.NumberValueUnit).IsInEnum();
            RuleForEach(x => x.FuncArguments).SetValidator(new CriteriaMetadataValidator());
        }
    }
}