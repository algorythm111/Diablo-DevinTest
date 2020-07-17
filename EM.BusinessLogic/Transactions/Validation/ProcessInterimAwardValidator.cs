using System;
using FluentValidation;

namespace EM.BusinessLogic.Transactions.Validation
{
    public class ProcessInterimAwardValidator : AbstractValidator<ProcessInterimAward>
    {
        public ProcessInterimAwardValidator()
        {
            RuleFor(x => x.RepurchaseDate).NotNull()
                .WithMessage("Repurchase date is required.");
            RuleFor(x => x.RepurchaseDate).NotNull().GreaterThanOrEqualTo(DateTime.Today)
                .WithMessage("Repurchase date should be same or before today's date.");
        }
    }
}