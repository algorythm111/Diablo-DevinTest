using FluentValidation;
using System.Collections.Generic;

namespace EM.BusinessLogic.BulkAccountingUpdate.Override.Validation
{
    /// <summary>
    /// Validation for Service period Override Update flow's business object
    /// </summary>
    public class ServicePeriodUpdateValidator : AbstractValidator<IList<ServicePeriodUpdate>>
    {
        private const string STARTDATE_GREATER_THAN_ENDDATE_MESSEGE = "StartDate must be before EndDate.";
        private const string ONE_OF_THE_VALUE_SHOULD_NOT_BE_NULL = "At least one of values must be not null.";
        public ServicePeriodUpdateValidator()
        {
            RuleForEach(s => s).ChildRules(sp =>
            {
                sp.RuleFor(p => new { p.BeginDate, p.EndDate, p.VestingDate, p.IsPerformanceHybridModel, p.AsOfDate })
                    .Must(x => x.BeginDate.HasValue || x.EndDate.HasValue || (x.IsPerformanceHybridModel && x.VestingDate.HasValue) || x.AsOfDate.HasValue)
                    .WithMessage(ONE_OF_THE_VALUE_SHOULD_NOT_BE_NULL);

                sp.When(p => p.UnamortizedExpense?.ToUpper().Equals("Y") == true, () =>
                {
                    sp.RuleFor(p => p.BeginDate).NotNull();
                    sp.RuleFor(p => p.AsOfDate).NotNull().Equal(p => p.BeginDate);
                });

                sp.When(p => p.BeginDate.HasValue && p.EndDate.HasValue, () =>
                {
                    sp.RuleFor(p => p.EndDate)
                      .GreaterThan(p => p.BeginDate)
                      .WithMessage(STARTDATE_GREATER_THAN_ENDDATE_MESSEGE);
                });

            });
        }
    }
}
