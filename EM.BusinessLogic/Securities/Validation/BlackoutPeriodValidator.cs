using EM.BusinessLogic.Securities.Enums;
using FluentValidation;
using System;
using System.Collections.Generic;

namespace EM.BusinessLogic.Securities.Validation
{
    class BlackoutPeriodValidator : AbstractValidator<BlackoutPeriod>
    {
        public BlackoutPeriodValidator()
        {
            RuleFor(x => x.Name).NotEmpty();
            RuleFor(x => x.BlackoutStart).NotEmpty();
            RuleFor(x => x.BlackoutEnd).NotEmpty();
            RuleFor(x => x.BlackoutAssignment).SetValidator(new BlackoutAssignmentValidator());
            RuleFor(x => x.BlackoutMethods).NotEmpty();

            RuleFor(x => x.BlackoutMethods).Must((period, methods) => ValidateLongShares(methods));
        }

        private bool ValidateLongShares(List<BlackoutTransactionType> methods)
        {
            return true;
        }
    }
}
