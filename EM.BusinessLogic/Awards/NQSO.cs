using System;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Validation;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation.Results;

namespace EM.BusinessLogic.Awards
{
    /// <summary>
    /// Non-Qualified Stock Option
    /// </summary>
    public class NQSO : StockOption
    {
        public override AwardType AwardType => AwardType.NQSO;

        public override ValidationResult Validate(IAwardValidationRepository repo)
        {
            var validator = new NQSOValidator(repo);
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }

        public override void Exercise()
        {
            // TODO exercise the NQSO
        }

        public override void Forfeit()
        {
            throw new NotImplementedException();
        }

        public override void Transfer()
        {
            throw new NotImplementedException();
        }

        public override void Reprice()
        {
            // TODO reprice the NQSO 
        }
    }
}
