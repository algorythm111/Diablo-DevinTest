using EM.BusinessLogic.Equityholders.Enums;
using FluentValidation;
using System;
using System.Linq;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Equityholders.Validation
{
    public class EquityHolderCompanyInfoValidator : AbstractValidator<EquityHolderCompanyInfo>
    {
        public EquityHolderCompanyInfoValidator(bool neverBeenTerminated = false)
        {
            RuleFor(x => x.HireDate).NotEmpty();
            RuleFor(x => x.IsSection16Insider).NotNull();
            RuleFor(x => x.HireDate).LessThan(x => x.TerminationDate).When(x => x.TerminationDate.HasValue);
            RuleFor(x => x.TerminationType).NotEmpty().When(x => x.TerminationDate.HasValue || x.Status == EquityHolderStatus.Terminated);
            RuleFor(x => x.TerminationDate).NotNull().When(x => !string.IsNullOrEmpty(x.TerminationType) || x.Status == EquityHolderStatus.Terminated);
            RuleFor(x => x.Status).Equal(EquityHolderStatus.Terminated).When(x => !string.IsNullOrEmpty(x.TerminationType) || x.TerminationDate.HasValue);
            RuleFor(x => x.EarliestHireStatusAsOf).Must((eq, earliestHireStatusAsOf) => IsValidDate(eq, earliestHireStatusAsOf, neverBeenTerminated)).WithMessage("{0}", x => $"Can't save date before the earliest hire date: {x.EarliestHireStatusAsOf.ToShortDateString()}");
        }

        [Transaction]
        public bool IsValidDate(EquityHolderCompanyInfo eqh, DateTime? earliestHireStatusAsOf, bool neverBeenTerminated = false)
        {
            var dates = eqh.GetUniqueAsOfDates(neverBeenTerminated, eqh.Status);
            
            return !dates.Any(x => x < earliestHireStatusAsOf);
        }
    }
}
