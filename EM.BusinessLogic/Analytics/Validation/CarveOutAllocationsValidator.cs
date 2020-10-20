using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Analytics.Validation
{
    public class CarveOutAllocationsValidator: AbstractValidator<IList<CarveOutAllocation>>
    {
        public CarveOutAllocationsValidator()
        {
            RuleFor(x => x.Sum(x => x.PercentAllocated)).LessThanOrEqualTo(100)
                .WithMessage("Total Carve-Out Allocation Greater than 100%");
        }
    }
}
