using System;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Plans.Enums;
using FluentValidation;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Awards.Validation
{
    public class BaseAwardValidator<T> : AbstractValidator<T> where T : BaseAward
    {
        private readonly IAwardValidationRepository _repo;

        public BaseAwardValidator(IAwardValidationRepository repo)
        {
            _repo = repo;

            When(x => x.Id == 0, () =>
            {
                RuleFor(x => x.GrantStatus).Must(x => x == GrantStatus.Pending).WithMessage("New grants must initialize to a pending status");
            }).Otherwise(() =>
            {
                RuleFor(x => x.AwardNumber).NotEmpty();
                //RuleFor(x => x.VestingStopDate).NotEmpty();            
                RuleFor(x => x.PlanProvisionOverride.TerminationOverrides).Must(ContainStandardTerminationTypeIds);
                RuleFor(x => x.PlanProvisionOverride.TerminationOverrides).Must(ValidateTermTypeIds);
                RuleFor(x => x.VestingTemplateId).NotEmpty().WithMessage("Vesting template is required");
                RuleFor(x => x).Must(IsUniqueGrantNumber).WithMessage("Grant Number already in use. Please enter a different grant number");
            });

            RuleFor(x => x.AccountingCreateDate.Date).GreaterThanOrEqualTo(x => x.GrantDate.Date).WithMessage("Accounting create date must not be before grant date");
            RuleFor(x => x.VestingStartDate).NotEmpty();
            RuleFor(x => x.PlanId).NotEmpty().WithMessage("Grants must be associated with a plan");
            RuleFor(x => x.EquityHolder.Id).NotEmpty().WithMessage("Missing equityholder");
            //RuleFor(x => x).Must(x => HasMarketPrice(x)).When(x => IsPublicCompany(x)).WithMessage("Public companies must have a market price available on the grant date");

            RuleFor(x => x.GrantDate).NotEmpty().WithMessage("Grant date is required");
            RuleFor(x => x).Must(ValidateHireDate).WithMessage("Grant date cannot be before hire date");
            RuleFor(x => x).Must(ValidateTermDate).WithMessage("Grant date cannot be after termination date");
            RuleForEach(x => x.ForfeitureRateOverrides).SetValidator(new ForfeitureRateOverrideValidator());
            RuleForEach(x => x.ExpenseOverrides).SetValidator(new ExpenseOverrideValidator());
        }

        [Trace]
        private bool HasMarketPrice(BaseAward option)
        {
            _repo.LoadEquityHolder(option.EquityHolder.Id, option.CompanyId, option.GrantDate);
            return _repo.HasMarketPrice(option.PlanId, option.GrantDate);
        }

        [Trace]
        private bool IsPublicCompany(BaseAward option)
        {
            _repo.LoadEquityHolder(option.EquityHolder.Id, option.CompanyId, option.GrantDate);
            return _repo.IsPublicCompany(option.CompanyId);
        }

        [Trace]
        private bool ValidateHireDate(BaseAward option)
        {
            _repo.LoadEquityHolder(option.EquityHolder.Id, option.CompanyId, option.GrantDate);
            return _repo.ValidateHireDate(option.GrantDate);
        }

        [Trace]
        private bool ContainStandardTerminationTypeIds(IEnumerable<TerminationConfiguration> termConfigs)
        {
            return !Enum.GetValues(typeof(TerminationType)).Cast<int>()
                .Except(termConfigs.Select(x => x.TerminationTypeId)).Any();
        }

        [Trace]
        private bool ValidateTermTypeIds(BaseAward option, List<TerminationConfiguration> termConfigs)
        {
            var ids = termConfigs.Select(x => x.TerminationTypeId).ToArray();
            return _repo.ValidateTermTypeIds(option.CompanyId, ids);
        }

        [Trace]
        private bool ValidateTermDate(BaseAward option)
        {
            _repo.LoadEquityHolder(option.EquityHolder.Id, option.CompanyId, option.GrantDate);
            return _repo.ValidateTermDate(option.GrantDate);
        }

        [Trace]
        private bool IsUniqueGrantNumber(BaseAward baseAward)
        {
            return !_repo.IsDuplicateGrantNumber(baseAward);
        }
    }
}
