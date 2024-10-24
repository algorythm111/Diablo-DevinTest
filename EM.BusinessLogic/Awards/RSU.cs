using System;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Validation;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation.Results;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Awards
{
    /// <summary>
    /// Restricted stock unit
    /// </summary>
    public class RSU : RestrictedAward, ISupportsDEU, IPurchaseable
    {
        public override AwardType AwardType => AwardType.RSU;
        public decimal PurchasePrice { get; set; }
        public DividendEquivalentType DividendEquivalentType { get; set; }
        public decimal TargetDEUSharesGranted { get; set; }
        public decimal DEUSharesScheduledToVest { get; set; }
        public decimal DEUSharesCancelledDueToPerformance { get; set; }
        public decimal DEUIncrementalShares { get; set; }
        public decimal ActualDEUSharesEarned { get; set; }

        [Trace]
        public override ValidationResult Validate(IAwardValidationRepository repo)
        {
            var validator = new RSUValidator(repo);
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
        public override void Transfer()
        {
            throw new NotImplementedException();
        }

        [Trace]
        public override void Replace()
        {
            throw new NotImplementedException();
        }
    }
}
