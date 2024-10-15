using System;
using EM.BusinessLogic.Interfaces.Validation;
using EM.Utilities.Extensions;
using FluentValidation;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.ESPP.Validation
{
    public class ESPPEquityholderPayrollDataValidator: AbstractValidator<ESPPEquityholderPayrollData>
    {
        public ESPPEquityholderPayrollDataValidator(IESPPValidationRepository validationRepository)
        {
            RuleFor(x => x).Must(x => IsPayrollDataUnique(x.EquityholderId.ToInt(), x.AsOfDate,validationRepository)).WithMessage("Couldn't save record: The record you are trying to save already exists.");
            RuleFor(x => x.PayPeriodFrequency != null);
            RuleFor(x => x.EquityholderId != null);
            RuleFor(x => x.AnnualSalary != null);
            RuleFor(x => x.AsOfDate != null);
        }


        [Trace]
        public bool IsPayrollDataUnique(int equityholderId, DateTime asOfDate, IESPPValidationRepository repo)
        {
            return repo.IsPayrollDataUnique(equityholderId, asOfDate);
        }
    }
}

