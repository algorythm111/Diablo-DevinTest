using System;
using EM.BusinessLogic.Interfaces.Persistence;
using FluentValidation;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Transactions.Validation
{
    public class RepurchaseValidator : AbstractValidator<Repurchase>
    {
        public RepurchaseValidator(ITransactionRepository repo)
        {
            RuleFor(x => x.RepurchaseDate).NotNull();
            RuleFor(x => x.RepurchasePrice).NotNull();
            RuleFor(x => x.SharesToRepurchase).NotEmpty();
            RuleFor(x => x.OriginalSecurityTransactionId).NotNull();
            RuleFor(x => x)
                .Must(x => HasEnoughSharesToRepurchase(repo, x.OriginalSecurityTransactionId, x.SharesToRepurchase))
                .WithMessage("Repurchase shares cannnot be greater than shares issued.");
            RuleFor(x => x)
                .Must(x => RepurchaseDateIsValid(repo, x.OriginalSecurityTransactionId, x.RepurchaseDate))
                .WithMessage("Repurchase Date cannot be before the issue date");
        }

        [Trace]
        private bool HasEnoughSharesToRepurchase(ITransactionRepository repo, int originalSecurityId,
            decimal sharesToRepurchase)
        {
            return repo.HasEnoughSharesIssued(originalSecurityId, sharesToRepurchase);
        }

        [Trace]
        private bool RepurchaseDateIsValid(ITransactionRepository repo, int originalSecurityId, DateTime repurchaseDate)
        {
            var originalTransactionDate = repo.GetTransactionDate(originalSecurityId);
            return originalTransactionDate.Date <= repurchaseDate.Date;
        }
    }
}
