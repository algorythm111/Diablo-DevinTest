using FluentValidation;
using System.Collections.Generic;

namespace EM.BusinessLogic.BulkAccountingUpdate.Override.Validation
{
    /// <summary>
    /// Validation for forfeiture rate override create flow's business object
    /// </summary>
    public class ForfeitureRateOverrideCreateValidator : AbstractValidator<IList<ForfeitureRateOverride.ForfeitureRateOverrideCreate>>
    {
        private const string NON_NEGATIVE_FORFEITURE_PERCENTAGE_MESSAGE = "Forfeiture Percentage cannot be negative.";
        private const string ALL_FIELD_REQUIRED_MESSAGE = "Fill the required Fields";

        public ForfeitureRateOverrideCreateValidator()
        {
            RuleForEach(f => f)
                .ChildRules(fr =>
                {
                    fr.RuleFor(f => f.ForfeiturePercentage)
                        .GreaterThanOrEqualTo(0)
                        .WithMessage(NON_NEGATIVE_FORFEITURE_PERCENTAGE_MESSAGE);

                    fr.RuleFor(f => new {f.AsOfDate, f.ForfeiturePercentage })
                    .Must(x => x.AsOfDate.HasValue && x.ForfeiturePercentage.HasValue)
                    .WithMessage(ALL_FIELD_REQUIRED_MESSAGE);

                });
        }
    }
}
