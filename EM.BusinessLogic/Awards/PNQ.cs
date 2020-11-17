using System;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Validation;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation.Results;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Awards
{
    /// <summary>
    /// Performance Non-Qualified Stock Option
    /// </summary>
    public class PNQ : PerformanceStockOption
    {
        public override AwardType AwardType => AwardType.PNQ;

        [Transaction]
        public override void Exercise()
        {
            // TODO exercise the PNQ
            // TODO account for performance factors
        }

        [Transaction]
        public override void Forfeit()
        {
            throw new NotImplementedException();
        }

        [Transaction]
        public override void Transfer()
        {
            throw new NotImplementedException();
        }

        [Transaction]
        public override ValidationResult Validate(IAwardValidationRepository repo)
        {
            var validator = new PNQValidator(repo);
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }

        [Transaction]
        public override void Reprice()
        {
            // TODO reprice the PNQ 
        }
    }
}
