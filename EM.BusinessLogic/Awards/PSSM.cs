using System;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Validation;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation.Results;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Awards
{
    /// <summary>
    /// Performance Stock Settled Award Multitranche (Performance RSA)
    /// </summary>
    public class PSSM : PerformanceRestrictedAward
    {
        public override AwardType AwardType => AwardType.PSSM;
        /// <summary>
        /// Unsupported in our current system
        /// </summary>
        public decimal Dividend { get; set; }

        [Transaction]
        public override ValidationResult Validate(IAwardValidationRepository repo)
        {
            var validator = new PSSMValidator(repo);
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
