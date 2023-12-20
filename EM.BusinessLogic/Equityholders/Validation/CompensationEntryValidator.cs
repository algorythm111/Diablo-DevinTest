using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Equityholders.Validation
{
    public class CompensationEntryValidator: AbstractValidator<CompensationEntry>
    {
        public CompensationEntryValidator(IEquityHolderValidationRepository repo, int companyId) 
        {
            RuleFor(x => x).Must(x => IsMultiCurrencyEnabled(repo, companyId) && !string.IsNullOrWhiteSpace(x.CompensationCurrency)).WithMessage("CompensationCurrency should be populated, iff MultiCurrency is enabled");
        }

        [Trace]
        private bool IsMultiCurrencyEnabled(IEquityHolderValidationRepository repo, int companyId) 
        {
            return repo.IsMultiCurrencyEnabled(companyId);
        }
    }
}
