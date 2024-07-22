using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.ReportRestriction.Validation
{
    public class ReportRestrictionUpdateValidator : AbstractValidator<ReportRestrictionToUpdate>
    {
        private const int NameMaxLength = 50;

        public ReportRestrictionUpdateValidator()
        {
            RuleFor(x => x.RestrictionName)
            .NotNull()
            .NotEmpty()
            .MaximumLength(NameMaxLength);

        }
    }
}
