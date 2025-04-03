using EM.BusinessLogic.BulkAccountingUpdate.Override.FairValueOverride;
using FluentValidation;
using System.Collections.Generic;

namespace EM.BusinessLogic.BulkAccountingUpdate.Override.Validation
{
    /// <summary>
    /// Validation for service period override Update flow's business object
    /// </summary>
    public class FairValueOverrideUpdateValidator : AbstractValidator<IList<FairValueOverrideUpdate>>
    {
        public FairValueOverrideUpdateValidator()
        {
            RuleForEach(s => s).ChildRules(sp =>
            {
                sp.RuleFor(p => p.AsOfDate).NotEmpty();
                sp.RuleFor(p => p.FairValue).NotEmpty();
            });
        }
    }
}
