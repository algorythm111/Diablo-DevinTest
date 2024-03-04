using System.Linq;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Plans.Enums;
using FluentValidation;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Awards.Validation
{
    public class BaseAwardValidator<T> : AbstractValidator<T> where T : BaseAward
    {
        public BaseAwardValidator(IAwardValidationRepository repo)
        {
            RuleFor(x => x.GrantStatus).Must(x => x == GrantStatus.Pending).When(x => x.Id == 0).WithMessage("New grants must initialize to a pending status");
            RuleFor(x => x.AwardNumber).NotEmpty().When(x => x.Id != 0);
            RuleFor(x => x.AccountingCreateDate.Date).GreaterThanOrEqualTo(x => x.GrantDate.Date).WithMessage("Accounting create date must not be before grant date");
            RuleFor(x => x.VestingStartDate).NotEmpty();
            //RuleFor(x => x.VestingStopDate).NotEmpty().When(x => x.Id != 0);            
            RuleFor(x => x.PlanId).NotEmpty().WithMessage("Grants must be associated with a plan");
            RuleFor(x => x.EquityHolder.Id).NotEmpty().WithMessage("Missing equityholder");
            RuleFor(x => x.VestingTemplateId).NotEmpty().When(x => x.Id == 0).WithMessage("Vesting template is required");
            //RuleFor(x => x).Must(x => HasMarketPrice(repo, x)).When(x => IsPublicCompany(repo, x)).WithMessage("Public companies must have a market price available on the grant date");
            RuleFor(x => x.PlanProvisionOverride.TerminationOverrides).Must(x => x.Any(y => y.TerminationType == TerminationType.ForCause)).When(x => x.Id != 0);
            RuleFor(x => x.PlanProvisionOverride.TerminationOverrides).Must(x => x.Any(y => y.TerminationType == TerminationType.Voluntary)).When(x => x.Id != 0);
            RuleFor(x => x.PlanProvisionOverride.TerminationOverrides).Must(x => x.Any(y => y.TerminationType == TerminationType.Involuntary)).When(x => x.Id != 0);
            RuleFor(x => x.PlanProvisionOverride.TerminationOverrides).Must(x => x.Any(y => y.TerminationType == TerminationType.Death)).When(x => x.Id != 0);
            RuleFor(x => x.PlanProvisionOverride.TerminationOverrides).Must(x => x.Any(y => y.TerminationType == TerminationType.Disability)).When(x => x.Id != 0);
            RuleFor(x => x.PlanProvisionOverride.TerminationOverrides).Must(x => x.Any(y => y.TerminationType == TerminationType.Retirement)).When(x => x.Id != 0);
            RuleFor(x => x.GrantDate).NotEmpty().WithMessage("Grant date is required");
            RuleFor(x => x).Must(x => ValidateHireDate(repo, x)).WithMessage("Grant date cannot be before hire date");
            RuleFor(x => x).Must(x => ValidateTermDate(repo, x)).WithMessage("Grant date cannot be after termination date");
            RuleFor(x => x).Must(x => IsDuplicateGrantNumber(repo, x)).WithMessage("Grant Number already in use. Please enter a different grant number").When(x => x.Id != 0);
            RuleFor(x => x.TaxationRetirementEligible).NotEmpty();
            RuleForEach(x => x.ForfeitureRateOverrides).SetValidator(new ForfeitureRateOverrideValidator());
            RuleForEach(x => x.ExpenseOverrides).SetValidator(new ExpenseOverrideValidator());
        }

        [Trace]
        private bool HasMarketPrice(IAwardValidationRepository repo, BaseAward option)
        {
            repo.LoadEquityHolder(option.EquityHolder.Id, option.CompanyId, option.GrantDate);
            return repo.HasMarketPrice(option.PlanId, option.GrantDate);
        }

        [Trace]
        private bool IsPublicCompany(IAwardValidationRepository repo, BaseAward option)
        {
            repo.LoadEquityHolder(option.EquityHolder.Id, option.CompanyId, option.GrantDate);
            return repo.IsPublicCompany(option.CompanyId);
        }

        [Trace]
        private bool ValidateHireDate(IAwardValidationRepository repo, BaseAward option)
        {
            repo.LoadEquityHolder(option.EquityHolder.Id, option.CompanyId, option.GrantDate);
            return repo.ValidateHireDate(option.GrantDate);
        }

        [Trace]
        private bool ValidateTermDate(IAwardValidationRepository repo, BaseAward option)
        {
            repo.LoadEquityHolder(option.EquityHolder.Id, option.CompanyId, option.GrantDate);
            return repo.ValidateTermDate(option.GrantDate);
        }

        [Trace]
        private bool IsDuplicateGrantNumber(IAwardValidationRepository repo, BaseAward baseAward)
        {
            return repo.IsDuplicateGrantNumber(baseAward);
        }


    }
}
