using FluentValidation;

namespace EM.BusinessLogic.Documents.Links.Validation
{
    public class ExerciseLinkValidator : LinkBaseValidator<ExerciseLink>
    {
        public ExerciseLinkValidator()
        {
            RuleFor(x => x.ExerciseId).GreaterThan(0);
        }
    }
}
