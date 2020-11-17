using System;
using EM.BusinessLogic.Awards.Validation;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation.Results;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Awards
{
    public class BasicVestingSegment : BaseEntity
    {
        public int SegmentNumber { get; set; }
        public DateTime VestDate { get; set; }
        public DateTime? DatePerformanceFactorApplied { get; set; }
        public DateTime AsOfDate { get; set; }

        [Transaction]
        public ISaveResult UpdateDatePerformanceFactorApplied(IAwardRepository awardRepository, IAwardValidationRepository validationRepository, int userId)
        {
            var validationResult = Validate();
            if (IsValid)
            {
                return awardRepository.UpdateDatePerformanceFactorApplied(this, userId);
            }

            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(validationResult);
        }

        [Transaction]
        public ValidationResult Validate()
        {
            var validator = new BasicVestingSegmentValidator();
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }
    }
}
