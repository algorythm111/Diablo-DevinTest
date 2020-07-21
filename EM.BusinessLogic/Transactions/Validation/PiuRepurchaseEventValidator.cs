using System;
using FluentValidation;

namespace EM.BusinessLogic.Transactions.Validation
{
    public class PiuRepurchaseEventValidator : AbstractValidator<PiuRepurchaseEvent>
    {
        public PiuRepurchaseEventValidator()
        {
            RuleFor(x => x.RepurchaseDate).NotNull();
            RuleFor(x => x.RepurchaseDate).LessThanOrEqualTo(DateTime.Today).WithMessage("Repurchase date cannot be a future date.");
            RuleFor(x => x.RepurchaseDate).GreaterThanOrEqualTo(x=>x.ScheduledDate).WithMessage("Repurchase date cannot be before scheduled date.");
            RuleFor(x => x.RepurchasePrice).GreaterThanOrEqualTo(0).WithMessage("Repurchase price must be greater than or equal to 0.");
        }
    }
}