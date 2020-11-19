using System;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Validation;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation.Results;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Awards
{
    /// <summary>
    /// Restricted Stock Purchase (works like RSA)
    /// </summary>
    public class RSP : RestrictedAward, IPurchaseable
    {
        public override AwardType AwardType => AwardType.RSP;
        public decimal PurchasePrice { get; set; }
        /// <summary>
        /// Unsupported in our current system
        /// </summary>
        public decimal Dividend { get; set; }

        [Transaction]
        public override ValidationResult Validate(IAwardValidationRepository repo)
        {
            var validator = new RSPValidator(repo);
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }

        [Transaction]
        public override void Release()
        {
            throw new NotImplementedException();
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
        public override void Replace()
        {
            throw new NotImplementedException();
        }
    }
}
