using System.Collections.Generic;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Plans.Validation;
using EM.BusinessLogic.Taxes.Enums;
using FluentValidation.Results;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Plans
{
    public class ExercisePaymentShareElectionConfiguration : IValidatable
    {
        public AwardType AwardType { get; set; }
        public List<AwardPaymentMethod> AllowedGrantPaymentMethods { get; set; }
        public List<TaxPaymentMethod> AllowedTaxPaymentMethods { get; set; }
        public List<ShareElectionMethod> AllowedShareElectionMethods { get; set; }

        public ExercisePaymentShareElectionConfiguration()
        {
            AllowedGrantPaymentMethods = new List<AwardPaymentMethod>();
            AllowedTaxPaymentMethods = new List<TaxPaymentMethod>();
            AllowedShareElectionMethods = new List<ShareElectionMethod>();
        }

        [Trace]
        public ValidationResult Validate()
        {
            var validator = new ExercisePaymentShareElectionConfigurationValidator();
            return validator.Validate(this);
        }
    }
}
