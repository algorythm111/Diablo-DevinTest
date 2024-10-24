using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Securities.Enums;
using FluentValidation;
using System.Collections.Generic;
using System.Linq;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Securities.Validation
{
    class BlackoutPeriodValidator : AbstractValidator<BlackoutPeriod>
    {
        public BlackoutPeriodValidator(IFeatureRepository featureRepository, int companyId)
        {
            RuleFor(x => x.Name).NotEmpty();
            RuleFor(x => x.BlackoutStart).NotEmpty();
            RuleFor(x => x.BlackoutEnd).NotEmpty();
            RuleFor(x => x.BlackoutAssignment).SetValidator(new BlackoutAssignmentValidator());
            RuleFor(x => x.BlackoutMethods).NotEmpty();

            RuleFor(x => x.BlackoutMethods).Must((period, methods) => ValidateLongShares(methods, featureRepository, companyId));
        }

        [Trace]
        private bool ValidateLongShares(List<BlackoutTransactionType> methods, IFeatureRepository featureRepository, int companyId)
        {
            if (methods.All(m => m != BlackoutTransactionType.LongShares))
            {
                return true;
            }
            return featureRepository.IsFeatureEnabled(FeatureCode.LongShares, companyId).Enabled;
        }
    }
}
