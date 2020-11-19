using System;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Awards.Validation
{
    public class VestingScheduleValidator : AbstractValidator<VestingSchedule>
    {
        public VestingScheduleValidator()
        {
            RuleFor(x => x.VestingSegments).SetCollectionValidator(new VestingSegmentValidator());
        }

        public VestingScheduleValidator(IAwardValidationRepository awardValidationRepository, VestingSchedule vestingSchedule)
        {
            RuleFor(x => x.VestingSegments).SetCollectionValidator(new VestingSegmentValidator());

            RuleFor(x => x).Must(x => ValidateNewVestingSchedule(awardValidationRepository, vestingSchedule.AwardId, vestingSchedule.VestingStart, 1)).When(x =>x.GrantType == VestGrantType.PerformanceRestrictedAwards ||x.GrantType == VestGrantType.RestrictedAwards).WithMessage("The system has detected a vest tranche is not processed prior to the new As Of Date {0}. Please process all vest tranches prior to the new As Of date before proceeding.", vestingSchedule.VestingStart.ToString("MM/dd/yyyy"));
            RuleFor(x => x).Must(x => ValidateNewVestingSchedule(awardValidationRepository, vestingSchedule.AwardId, vestingSchedule.VestingStart, 2)).When(x =>x.GrantType == VestGrantType.PerformanceRestrictedAwards ||x.GrantType == VestGrantType.RestrictedAwards).WithMessage("The system has detected a vest tranche is processed on or after the new As Of Date {0}. Please un-do processing for all vest tranches on or after the new As Of date before proceeding.", vestingSchedule.VestingStart.ToString("MM/dd/yyyy"));
            RuleFor(x => x).Must(x => ValidateNewVestingSchedule(awardValidationRepository, vestingSchedule.AwardId, vestingSchedule.VestingStart, 3)).When(x =>x.GrantType == VestGrantType.PerformanceRestrictedAwards ||x.GrantType == VestGrantType.RestrictedAwards).WithMessage("Custom Banking Performance Awards cannot be accelerated.");
            RuleFor(x => x).Must(x => ValidateNewVestingSchedule(awardValidationRepository, vestingSchedule.AwardId, vestingSchedule.VestingStart, 4)).When(x =>x.GrantType == VestGrantType.PerformanceRestrictedAwards ||x.GrantType == VestGrantType.RestrictedAwards).WithMessage("New As Of date {0} must be on or after Award Date.", vestingSchedule.VestingStart.ToString("MM/dd/yyyy"));

        }

        [Trace]
        private bool ValidateNewVestingSchedule(IAwardValidationRepository awardValidationRepository, int awardId, DateTime asOf, int errorCode)
        {
            var result = awardValidationRepository.ValidateNewVestingSchedule(awardId, asOf);
            return result != errorCode;
        }
    }
}
