using System;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Validation;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation.Results;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Awards
{
    public class PPIU : PerformanceProfitInterest
    {
        public override AwardType AwardType => AwardType.PIU;

        [Trace]
        public override ValidationResult Validate(IAwardValidationRepository repo)
        {
            var validator = new PPIUValidator(repo);
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }

        [Trace]
        public override void Release()
        {
            throw new NotImplementedException();
        }

        [Trace]
        public override void Forfeit()
        {
            throw new NotImplementedException();
        }

        [Trace]
        public override void Replace()
        {
            throw new NotImplementedException();
        }

        [Trace]
        public override void Transfer()
        {
            throw new NotImplementedException();
        }
    }
}
