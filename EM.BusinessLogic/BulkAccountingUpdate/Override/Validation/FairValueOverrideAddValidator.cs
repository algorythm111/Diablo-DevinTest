using EM.BusinessLogic.BulkAccountingUpdate.Override.FairValueOverride;
using FluentValidation;
using System.Collections.Generic;

namespace EM.BusinessLogic.BulkAccountingUpdate.Override.Validation
{
    /// <summary>
    /// Validation for service period override Add flow's business object
    /// </summary>
    public class FairValueOverrideAddValidator : AbstractValidator<IList<FairValueOverrideAdd>>
    {
        private const string InvalidAmortizationMessage = "Invalid Accounting Standard.";

        public FairValueOverrideAddValidator()
        {
            RuleForEach(s => s).ChildRules(sp =>
            {
                sp.RuleFor(p => p.AsOfDate).NotEmpty();
                sp.RuleFor(p => p.FairValue).NotEmpty();
                sp.RuleFor(x => x.AccountingStandard)
                    .IsInEnum()
                    .WithMessage(InvalidAmortizationMessage);
            });
        }
    }
}
