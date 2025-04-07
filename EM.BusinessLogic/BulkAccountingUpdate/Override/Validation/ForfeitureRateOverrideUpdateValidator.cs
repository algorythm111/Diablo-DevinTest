using EM.BusinessLogic.BulkAccountingUpdate.Override.ForfeitureRateOverride;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using FluentValidation;
using System.Collections.Generic;

namespace EM.BusinessLogic.BulkAccountingUpdate.Override.Validation
{
    /// <summary>
    /// Validation for forfeiture rate override update flow's business object
    /// </summary>
    public class ForfeitureRateOverrideUpdateValidator : AbstractValidator<IList<ForfeitureRateOverrideUpdate>>
    {

        private const string NON_NEGATIVE_FORFEITURE_PERCENTAGE_MESSAGE = "Forfeiture Percentage cannot be negative.";
        private const string FIELD_REQUIRED_MESSAGE = "Forfeiture Percentage is required. ";
        public ForfeitureRateOverrideUpdateValidator()
        {
            RuleForEach(f => f)
                .ChildRules(fr =>
                {
                    fr.RuleFor(f => f.ForfeiturePercentage)
                        .GreaterThanOrEqualTo(0)
                        .WithMessage(NON_NEGATIVE_FORFEITURE_PERCENTAGE_MESSAGE);

                    fr.RuleFor(f => new { f.ForfeiturePercentage })
                    .Must(x =>  x.ForfeiturePercentage.HasValue)
                    .WithMessage(FIELD_REQUIRED_MESSAGE);
                });
        }
    }
}
