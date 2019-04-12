using System;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Validation;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation.Results;

namespace EM.BusinessLogic.Awards
{
    /// <summary>
    /// Cash Settled Appreciation Rights
    /// </summary>
    public class CSAR : StockOption
    {
        public override AwardType AwardType => AwardType.CSAR;

        public override ValidationResult Validate(IAwardValidationRepository repo)
        {
            var validator = new CSARValidator(repo);
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }

        public override void Exercise()
        {
            // TODO exercise the CSAR
            // handles the same as NQSO for exercise purposes
            // TODO settle this guy with cash
        }

        public override void Forfeit()
        {
            throw new NotImplementedException();
        }

        public override void Reprice()
        {
            // TODO reprice the CSAR 
        }

        public override void Transfer()
        {
            throw new NotImplementedException();
        }
    }
}
