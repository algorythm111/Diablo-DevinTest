using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;

namespace EM.BusinessLogic.Awards.Validation
{
    class BasicVestingSegmentValidator : AbstractValidator<BasicVestingSegment>
    {
        public BasicVestingSegmentValidator()
        {
            RuleFor(x => x.DatePerformanceFactorApplied).NotEmpty();
            RuleFor(x => x.VestDate).LessThan(x => x.DatePerformanceFactorApplied)
                .WithMessage("Date Performance Factor Applied should be greater than or equal to Vest Date.");
        }
    }
}
