using System;
using FluentValidation;

namespace EM.BusinessLogic.Transactions.Validation
{
    public class PiuRepurchaseEventValidator : AbstractValidator<PiuRepurchaseEvent>
    {
        public PiuRepurchaseEventValidator()
        {
            RuleFor(x => x.RepurchaseDate).NotNull();
            RuleFor(x => x.RepurchaseDate).LessThanOrEqualTo(DateTime.Today).WithMessage("Repurchase date should be same or before today's date.");
            RuleFor(x => x.RepurchaseDate).LessThanOrEqualTo(x=>x.ScheduledDate).WithMessage("Repurchase date should be same or before scheduled date.");
            RuleFor(x => x.RepurchasePrice).GreaterThanOrEqualTo(0).WithMessage("Repurchase price should be same or greater than 0");
        }
    }
}