using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;

namespace EM.BusinessLogic.ESPP.Validation
{
    public class ESPPPurchasePeriodValidator : AbstractValidator<ESPPPurchasePeriod>
    {
        public ESPPPurchasePeriodValidator()
        {
            RuleFor(x => x.BeginDate).NotEmpty();
            RuleFor(x => x.EndDate).NotEmpty();
            RuleFor(x => x.PurchaseDate).NotEmpty();
            RuleFor(x => x.BeginDate).LessThanOrEqualTo(x => x.EndDate);
        }
    }
}
