using EM.BusinessLogic.BulkAccountingUpdate.Override.ForfeitureRateOverride;
using FluentValidation;
using System.Collections.Generic;
using System.Linq;

namespace EM.BusinessLogic.BulkAccountingUpdate.Override.Validation
{
    /// <summary>
    /// Validation for forfeiture rate override update flow's business object
    /// </summary>
    public class ForfeitureRateOverrideUpdateValidator : AbstractValidator<IList<ForfeitureRateOverrideUpdate>>
    {
        private const string NON_NEGATIVE_FORFEITURE_PERCENTAGE_MESSAGE = "Forfeiture Percentage cannot be negative.";
        private const string AT_LEAST_ONE_FIELD_REQUIRED_MESSAGE = "At least one of values must be not null.";
        private const string REQUIRED_FIELDS = "Please fill the required fields";

        public ForfeitureRateOverrideUpdateValidator()
        {
            RuleForEach(f => f)
                .ChildRules(fr =>
                {
                    fr.RuleFor(f => f.ForfeiturePercentage)
                        .GreaterThanOrEqualTo(0)
                        .WithMessage(NON_NEGATIVE_FORFEITURE_PERCENTAGE_MESSAGE);

                    fr.RuleFor(f => new {f.AsOfDate, f.ForfeiturePercentage, f.VestingDate, f.IsPerformanceHybridModel })
                    .Must(x => x.AsOfDate.HasValue || x.ForfeiturePercentage.HasValue || (x.IsPerformanceHybridModel && x.VestingDate.HasValue))
                    .WithMessage(AT_LEAST_ONE_FIELD_REQUIRED_MESSAGE);

                    fr.RuleFor(f => f.ForfeitureRateId)
                    .NotNull()
                    .When(x => fr.Count() == 1 && (x.ForfeitureRateId == null || x.ForfeitureRateId == 0))
                    .WithMessage(REQUIRED_FIELDS);

                });
        }
    }
}
