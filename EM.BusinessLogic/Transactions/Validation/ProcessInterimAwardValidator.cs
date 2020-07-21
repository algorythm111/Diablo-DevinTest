using System;
using FluentValidation;

namespace EM.BusinessLogic.Transactions.Validation
{
    public class ProcessInterimAwardValidator : AbstractValidator<ProcessInterimAward>
    {
        public ProcessInterimAwardValidator()
        {
            RuleFor(x => x.RepurchaseDate).NotNull();
            RuleFor(x => x.RepurchaseDate).LessThanOrEqualTo(DateTime.Today)
                .WithMessage("Repurchase date should be same or before today's date.");
        }
    }
}