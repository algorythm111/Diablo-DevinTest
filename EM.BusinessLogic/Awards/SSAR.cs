using System;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Validation;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation.Results;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Awards
{
    /// <summary>
    /// Stock Settled Appreciation Rights
    /// </summary>
    public class SSAR : StockOption
    {
        public override AwardType AwardType => AwardType.SSAR;

        [Transaction]
        public override ValidationResult Validate(IAwardValidationRepository repo)
        {
            var validator = new SSARValidator(repo);
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }

        [Transaction]
        public override void Exercise()
        {
            // TODO exercise the CSAR
            // look into rounding rules
            // TODO settle this guy with stock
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
        public override void Reprice()
        {
            // TODO reprice the SSAR 
        }
    }
}
