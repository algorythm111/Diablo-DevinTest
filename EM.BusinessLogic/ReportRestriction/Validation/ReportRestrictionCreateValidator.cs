using FluentValidation;
using System.Linq;

namespace EM.BusinessLogic.ReportRestriction.Validation
{
    public class ReportRestrictionCreateValidator : AbstractValidator<ReportRestrictionToCreate>
    {
        private const int NameMaxLength = 50;

        public ReportRestrictionCreateValidator()
        {
            RuleFor(x => x.RestrictionName)
            .NotNull()
            .NotEmpty()
            .MaximumLength(NameMaxLength);

        }
    }
}
