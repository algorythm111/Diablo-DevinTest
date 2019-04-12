using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;

namespace EM.BusinessLogic.ESPP.Validation
{
    public class ESPPPurchaseValidator : AbstractValidator<ESPPPurchase>
    {
        public ESPPPurchaseValidator(IESPPValidationRepository validationRepository)
        {
            RuleFor(x => x.PurchasePeriodId).NotNull();
            RuleFor(x => x.PurchaseDate).NotNull();
            // to be implemented
        }
    }
}
