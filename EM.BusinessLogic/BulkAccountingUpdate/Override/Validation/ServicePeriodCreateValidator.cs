using FluentValidation;
using System.Collections.Generic;

namespace EM.BusinessLogic.BulkAccountingUpdate.Override.Validation
{
    /// <summary>
    /// Validation for service period override Add flow's business object
    /// </summary>
    public class ServicePeriodCreateValidator : AbstractValidator<IList<ServicePeriod>>
    {
        private const string STARTDATE_GREATER_THAN_ENDDATE_MESSEGE = "StartDate must be before EndDate.";
        private const string ASOFDATE_GREATER_THAN_VESTINGDATE = "As Of Date cannot be greater than Vesting Date";
        public ServicePeriodCreateValidator() 
        {
            RuleForEach(s => s).ChildRules(sp =>
            {
                sp.When(p => p.BeginDate != null && p.EndDate != null, () =>
                {
                    sp.RuleFor(p => p.EndDate).GreaterThanOrEqualTo(p => p.BeginDate).WithMessage(STARTDATE_GREATER_THAN_ENDDATE_MESSEGE);
                });
                sp.RuleFor(p => p.AsOfDate).NotNull();
                sp.RuleFor(p => p.EndDate).NotNull();
                sp.When(p => p.UnamortizedExpense?.ToUpper().Equals("N") == true, () =>
                {
                sp.RuleFor(p => p.BeginDate).NotNull();
                });
                sp.When(p => p.IsPerformanceHybridModel, () =>
                {
                    sp.RuleFor(p => p.BeginDate).NotNull();
                });
                sp.When(p => p.VestingDate != null, () =>
                {
                    sp.RuleFor(p => p.VestingDate).GreaterThanOrEqualTo(p => p.AsOfDate).WithMessage(ASOFDATE_GREATER_THAN_VESTINGDATE);
                });
                });
        }
    }
}
