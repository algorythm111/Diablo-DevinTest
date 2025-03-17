using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Features.Enums;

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
                RuleFor(x => x.VestingTemplateId).NotEmpty().When(x => x.TransferData == null).WithMessage("Vesting template is required");
            }).Otherwise(() =>
            {
                RuleFor(x => x.AwardNumber).NotEmpty();
                //RuleFor(x => x.VestingStopDate).NotEmpty();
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
            RuleFor(x => x.PlanProvisionOverride).SetValidator(new PlanProvisionOverrideValidator());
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
            if (IsTransferEnabledAndChildGrant(option))
            {
                _repo.LoadEquityHolder(option.EquityHolder.Id, option.CompanyId, option.TransferData.TransferDate);
                return _repo.ValidateHireDate(option.TransferData.TransferDate);
            }
            _repo.LoadEquityHolder(option.EquityHolder.Id, option.CompanyId, option.GrantDate);
            return _repo.ValidateHireDate(option.GrantDate);
        }

        [Trace]
        private bool ValidateTermDate(BaseAward option)
        {
            if (IsTransferEnabledAndChildGrant(option))
            {
                _repo.LoadEquityHolder(option.EquityHolder.Id, option.CompanyId, option.TransferData.TransferDate);
                return _repo.ValidateTermDate(option.TransferData.TransferDate);
            }
            _repo.LoadEquityHolder(option.EquityHolder.Id, option.CompanyId, option.GrantDate);
            return _repo.ValidateTermDate(option.GrantDate);
        }

        [Trace]
        private bool IsUniqueGrantNumber(BaseAward baseAward)
        {
            return !_repo.IsDuplicateGrantNumber(baseAward);
        }

        [Trace]
        private bool IsTransferEnabledAndChildGrant(BaseAward baseAward)
        {
            var isTransferFeatureEnabled = _repo.IsFeatureEnabled(FeatureCode.EnableGrantTransfer, baseAward.CompanyId).Enabled;
            var isChildGrantCreation = baseAward.TransferData != null;
            var isChildGrantUpdation = _repo.IsChildGrant(baseAward.Id, baseAward.CompanyId);

            if (isChildGrantUpdation)
            {
                var transferRecord = _repo.GetTransferDataOfChild(baseAward.Id, baseAward.CompanyId);
                if (transferRecord != null)
                    baseAward.TransferData = new TransferData() { TransferDate = transferRecord.TransferDate };
            }

            return isTransferFeatureEnabled && (isChildGrantCreation || isChildGrantUpdation);
        }
    }
}
