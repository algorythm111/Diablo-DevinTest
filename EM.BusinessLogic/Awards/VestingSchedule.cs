using System;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Validation;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation.Results;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Awards
{
    public class VestingSchedule : BaseEntity
    {
        public int AwardId { get; set; }
        public string ScheduleName { get; set; }
        public string Description { get; set; }
        public DateTime VestingStart { get; set; }
        public decimal Shares => VestingSegments.Any() ? VestingSegments.Sum(x => x.Shares) : 0;
        public bool IsOriginal { get; set; }
        public bool IsGAAPModified { get; set; }
        public bool IsISONonComplicance { get; set; }
        public bool IsAwardLocked { get; set; }
        public bool IsPerformanceStockOptionsLocked { get; set; }
        public bool IsEnhancedIsoAdjustmentEnabled { get; set; }
        public bool LockAll => (!IsEnhancedIsoAdjustmentEnabled && IsISONonComplicance) || IsAwardLocked || IsPerformanceStockOptionsLocked || VestingSegments.Count == VestingSegments.Count(a => a.Processed);
        public VestGrantType GrantType { get; set; }
        public List<VestingScheduleSegment> VestingSegments { get; set; }

        public decimal VestedShares
            =>
                VestingSegments.Any(a => a.DatePerformanceFactorApplied.HasValue)
                    ? VestingSegments.Where(a => a.DatePerformanceFactorApplied.HasValue).Sum(a => a.ApplicableShares)
                    : 0;

        public decimal UnvestedShares
            =>
                VestingSegments.Any(a => !a.DatePerformanceFactorApplied.HasValue)
                    ? VestingSegments.Where(a => !a.DatePerformanceFactorApplied.HasValue).Sum(a => a.ApplicableShares)
                    : 0; 

        public VestingSchedule()
        {
            VestingSegments = new List<VestingScheduleSegment>();
        }

        [Trace]
        public ISaveResult ModifyVestingSchedule(IAwardRepository awardRepository, int companyId, int userId)
        {
            var result = Validate();
            if (IsValid)
            {
                return awardRepository.ModifyVestingSchedule(this, companyId, userId);
            }

            var errResult = new ResultErrorFactory();
            return errResult.GetErrorResult(result);
        }

        [Trace]
        public ISaveResult CreateNewVestingSchedule(IAwardRepository awardRepository, IAwardValidationRepository awardValidationRepository, int companyId, int userId, int roleId)
        {
            var result = Validate(awardValidationRepository, this);
            if (IsValid)
            {
                return awardRepository.CreateNewVestingSchedules(this, companyId, userId, roleId);
            }

            var errResult = new ResultErrorFactory();
            return errResult.GetErrorResult(result);
        }

        /// <summary>
        /// validate for modify schedule
        /// </summary>
        /// <returns></returns>
        [Trace]
        public ValidationResult Validate()
        {
            var validator = new VestingScheduleValidator();
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }

        /// <summary>
        /// validate for new schedule
        /// </summary>
        /// <param name="awardValidationRepository"></param>
        /// <param name="vestingSchedule"></param>
        /// <returns></returns>
        [Trace]
        public ValidationResult Validate(IAwardValidationRepository awardValidationRepository, VestingSchedule vestingSchedule)
        {
            //if (vestingSchedule.GrantType == VestGrantType.PerformanceRestrictedAwards ||
            //    vestingSchedule.GrantType == VestGrantType.RestrictedAwards)
            //{
                var validator = new VestingScheduleValidator(awardValidationRepository, vestingSchedule);
                var result = validator.Validate(this);
                IsValid = result.IsValid;
                return result;
            //}
            //return new ValidationResult();
        }
    }
}
