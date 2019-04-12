using EM.BusinessLogic.Equityholders.Enums;
using FluentValidation;
using System;
using System.Linq;

namespace EM.BusinessLogic.Equityholders.Validation
{
    public class EquityHolderCompanyInfoValidator : AbstractValidator<EquityHolderCompanyInfo>
    {
        public EquityHolderCompanyInfoValidator()
        {
            RuleFor(x => x.HireDate).NotEmpty();
            RuleFor(x => x.IsSection16Insider).NotNull();
            RuleFor(x => x.HireDate).LessThan(x => x.TerminationDate).When(x => x.TerminationDate.HasValue);
            RuleFor(x => x.TerminationType).NotEmpty().When(x => x.TerminationDate.HasValue || x.Status == EquityHolderStatus.Terminated);
            RuleFor(x => x.TerminationDate).NotNull().When(x => !string.IsNullOrEmpty(x.TerminationType) || x.Status == EquityHolderStatus.Terminated);
            RuleFor(x => x.Status).Equal(EquityHolderStatus.Terminated).When(x => !string.IsNullOrEmpty(x.TerminationType) || x.TerminationDate.HasValue);

            RuleFor(x => x.EarliestHireStatusAsOf).Must((eq, earliestHireStatusAsOf) => IsValidDate(eq, earliestHireStatusAsOf)).WithMessage("{0}", x => $"Cannot a save date before the eariliest hire date: {x.EarliestHireStatusAsOf.ToShortDateString()}");
        }

        public bool IsValidDate(EquityHolderCompanyInfo eqh, DateTime? earliestHireStatusAsOf)
        {
            var dates = eqh.GetUniqueAsOfDates();
            return !dates.Any(x => x < earliestHireStatusAsOf);
        }
    }
}
