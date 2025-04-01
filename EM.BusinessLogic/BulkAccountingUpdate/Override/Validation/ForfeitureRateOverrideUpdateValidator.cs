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
        private const string AT_LEAST_ONE_FIELD_REQUIRED_MESSAGE = "At least one of values must be not null.";
        public ForfeitureRateOverrideUpdateValidator(IFeatureRepository featureRepository, int companyId)
        {
            var isPerformanceHybridModel = featureRepository.IsFeatureEnabled(FeatureCode.PerformanceHybridModel,companyId).Enabled;
            RuleForEach(f => f)
                .ChildRules(fr =>
                {
                    fr.RuleFor(f => f.ForfeiturePercentage)
                        .GreaterThanOrEqualTo(0)
                        .WithMessage(NON_NEGATIVE_FORFEITURE_PERCENTAGE_MESSAGE);

                    fr.RuleFor(f => new {f.AsOfDate, f.ForfeiturePercentage, f.VestingDate })
                    .Must(x => x.AsOfDate.HasValue || x.ForfeiturePercentage.HasValue || (isPerformanceHybridModel && x.VestingDate.HasValue))
                    .WithMessage(AT_LEAST_ONE_FIELD_REQUIRED_MESSAGE);

                });
        }
    }
}
