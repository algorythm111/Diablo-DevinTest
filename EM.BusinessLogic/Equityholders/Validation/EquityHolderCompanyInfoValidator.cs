using EM.BusinessLogic.Equityholders.Enums;
using FluentValidation;
using System;
using System.Linq;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Equityholders.Validation
{
    public class EquityHolderCompanyInfoValidator : AbstractValidator<EquityHolderCompanyInfo>
    {
        public EquityHolderCompanyInfoValidator(bool neverBeenTerminated = false)
        {
            RuleFor(x => x.HireDate).NotEmpty();
            RuleFor(x => x.IsSection16Insider).NotNull();
            RuleFor(x => x.HireDate).LessThan(x => x.TerminationDate).When(x => x.TerminationDate.HasValue);
            RuleFor(x => x.TerminationTypeId).NotNull().GreaterThan(0).When(x => x.TerminationDate.HasValue || x.Status == EquityHolderStatus.Terminated);
            RuleFor(x => x.TerminationDate).NotNull().When(x => x.TerminationTypeId.HasValue || x.Status == EquityHolderStatus.Terminated);
            RuleFor(x => x.Status).Equal(EquityHolderStatus.Terminated).When(x => x.TerminationTypeId.HasValue || x.TerminationDate.HasValue);
            RuleFor(x => x.EarliestHireStatusAsOf).Must((eq, earliestHireStatusAsOf) => IsValidDate(eq, earliestHireStatusAsOf, neverBeenTerminated)).WithMessage(x => $"Can't save date before the earliest hire date: {x.EarliestHireStatusAsOf.ToShortDateString()}");
        }

        [Trace]
        public bool IsValidDate(EquityHolderCompanyInfo eqh, DateTime? earliestHireStatusAsOf, bool neverBeenTerminated = false)
        {
            var dates = eqh.GetUniqueAsOfDates(neverBeenTerminated, eqh.Status);

            return !dates.Any(x => x < earliestHireStatusAsOf);
        }
    }
}
