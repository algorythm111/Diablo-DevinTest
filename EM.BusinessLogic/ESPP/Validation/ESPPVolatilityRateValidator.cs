using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Interfaces.Validation;
using EM.Utilities.Extensions;
using FluentValidation;

namespace EM.BusinessLogic.ESPP.Validation
{
    public class ESPPVolatilityRateValidator : AbstractValidator<ESPPVolatilityRate>
    {
        public ESPPVolatilityRateValidator(IESPPValidationRepository validationRepository)
        {
            RuleFor(x => x).Must(x => IsVolatilityRateUnique(x.SecurityId.ToInt(), x.VolatilityDate,x.EsppPlanId.ToInt(), x.OfferingPeriodId.ToInt(), x.PurchasePeriodId.ToInt()
                ,validationRepository)).WithMessage("Couldn't save record: The record you are trying to save already exists.");
            RuleFor(x => x.VolatilityRateId > 0);
            RuleFor(x => x.VolatilityDate != null);
            RuleFor(x => x.VolatilityRate != null);
        }
        public bool IsVolatilityRateUnique(int securityId, DateTime volatilityDate, int planId, int opId, int ppId,IESPPValidationRepository repo)
        {
            return repo.IsVolatilityRateUnique( securityId,  volatilityDate,  planId,  opId,  ppId);
        }
    }
}
