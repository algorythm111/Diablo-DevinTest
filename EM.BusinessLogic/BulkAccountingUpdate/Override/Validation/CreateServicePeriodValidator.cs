using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.BulkAccountingUpdate.Override.Validation
{
    public class CreateServicePeriodValidator: AbstractValidator<IList<CreateServicePeriod>>
    {
        public CreateServicePeriodValidator() 
        {
            RuleForEach(s => s).ChildRules(sp =>
            {
                sp.RuleFor(p => p.EndDate).GreaterThan(p => p.BeginDate).WithMessage("StartDate must be before EndDate.");
                sp.RuleFor(p => p.AsOfDate).NotNull();

            });
        }
    }
}
