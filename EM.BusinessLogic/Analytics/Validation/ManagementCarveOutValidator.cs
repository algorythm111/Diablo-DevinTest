using EM.BusinessLogic.Analytics;
using EM.BusinessLogic.Analytics.Enums;
using FluentValidation;
using System.Collections.Generic;
using System.Linq;

namespace EM.BusinessLogic.Awards.Validation
{
    public class ManagementCarveOutValidator : AbstractValidator<ManagementCarveOut>
    {
        public ManagementCarveOutValidator()
        {
            RuleFor(x => x.CarveOutName).Length(1, 60).Matches(@"^[0-9a-zA-Z ]+$");
            RuleFor(x => x.TotalAllocated).InclusiveBetween(0, 100);
        }
    }
}
