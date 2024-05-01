using FluentValidation;
using System.Linq;

namespace EM.BusinessLogic.ReportRestriction.Validation
{
    public class ReportRestrictionCreateValidator : AbstractValidator<ReportRestrictionToCreate>
    {
        private const int NameMaxLength = 50;
        private readonly string[] _booleanData = new[] { "Y", "N" };
        private const string InvalidDeleted = "IsDeleted value must be either Y or N.";

        public ReportRestrictionCreateValidator()
        {
            RuleFor(x => x.RestrictionName)
            .NotNull()
            .NotEmpty()
            .MaximumLength(NameMaxLength);

            RuleFor(x => x.IsDeleted)
               .NotNull()
               .NotEmpty()
               .Length(1)
               .Custom((isTracked, context) =>
               {
                   if (!_booleanData.Contains(isTracked))
                   {
                       context.AddFailure(InvalidDeleted);
                   }
               });
        }
    }
}
