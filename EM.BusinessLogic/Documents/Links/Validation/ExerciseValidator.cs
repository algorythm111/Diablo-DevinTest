using FluentValidation;

namespace EM.BusinessLogic.Documents.Links.Validation
{
    public class ExerciseValidator : LinkBaseValidator<Exercise>
    {
        public ExerciseValidator()
        {
            RuleFor(x => x.ExerciseId).GreaterThan(0);
        }
    }
}
