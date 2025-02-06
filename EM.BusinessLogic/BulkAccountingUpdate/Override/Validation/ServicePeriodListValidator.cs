using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.BulkAccountingUpdate.Override.Validation
{
    public class ServicePeriodListValidator: AbstractValidator<IList<ServicePeriod>>
    {
        private const string STARTDATE_GREATER_THAN_ENDDATE_MESSEGE = "StartDate must be before EndDate.";
        public ServicePeriodListValidator() 
        {
            RuleForEach(s => s).ChildRules(sp =>
            {
                sp.RuleFor(p => p.EndDate).GreaterThan(p => p.BeginDate).WithMessage(STARTDATE_GREATER_THAN_ENDDATE_MESSEGE);
                sp.RuleFor(p => p.AsOfDate).NotNull();
            });
        }
    }
}
