using EM.BusinessLogic.Accounting.LockDowns;
using EM.BusinessLogic.Interfaces.Persistence;
using FluentValidation;
using System;

namespace EM.BusinessLogic.Accounting.Validations
{
    public class LockdownValidator : AbstractValidator<LockDown>
    {
        public LockdownValidator(IAccountingRepository repo)
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(100)
                .Must((model, name) => ValidateUniqueName(model, name, repo))
                .WithMessage((model, name) => $"Lockdown Name '{model.Name}' already exists");

            RuleFor(x => x.CompanyId).GreaterThan(0);
            RuleFor(x => x.AsOfDate).LessThanOrEqualTo(DateTime.UtcNow);
        }

        private static bool ValidateUniqueName(LockDown lockDown, string name, IAccountingRepository accountingRepository)
        {
            return !accountingRepository.ExistsLockDownName(name);
        }
    }
}
