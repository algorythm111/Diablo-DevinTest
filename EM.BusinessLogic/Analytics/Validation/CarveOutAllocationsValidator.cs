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
            RuleFor(x => x.Count).GreaterThan(0)
                .WithMessage("Nothing to allocate");

            RuleFor(x => x.Sum(c => c.PercentAllocated)).GreaterThan(100)
                .WithMessage("Nothing to allocate");

            RuleFor(x => x.Sum(c => c.PercentAllocated)).LessThanOrEqualTo(100)
                .WithMessage("Total Carve-Out Allocation Greater than 100%");
        }
    }
}
