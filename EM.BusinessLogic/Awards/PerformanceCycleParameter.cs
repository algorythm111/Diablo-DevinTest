using System;
using System.Collections.Generic;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Interfaces;
using FluentValidation.Results;
using EM.BusinessLogic.Awards.Validation;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Awards
{
    public class PerformanceCycleParameter : BaseEntity
    {
        public string CycleScheduleName { get; set; }
        public int ScheduleNumber { get; set; }
        public PerformanceAwardType PerformanceAwardType { get; set; }
        public DateTime? CycleStartDate { get; set; }
        public string UseGrantDateForCycleStartFlag { get; set; }
        public List<string> AppliesToPlans { get; set; }
        public List<PerformanceCycleSegment> PerformanceCycleSegments { get; set; }
        public Dictionary<int, string> StockOptionPlans { get; set; }
        public bool IsAssignedToGrant { get; set; }
        public bool IsHybridModel { get; set; }
        public bool ApplyToHybridModel { get; set; } 

        public bool TerminationAndAccelaration { get;set; } 

        public decimal ParentPerformanceSchedule { get; set; }
        public PerformanceCycleParameter()
        {
            PerformanceCycleSegments = new List<PerformanceCycleSegment>();
            AppliesToPlans = new List<string>();
            StockOptionPlans = new Dictionary<int, string>();
        }

        [Trace]
        public ISaveResult Save(IAwardRepository awardRepository, IAwardValidationRepository validationRepository, int companyId, int userId)
        {
            var validationResult = Validate(validationRepository, companyId);
            if (IsValid)
            {
                return awardRepository.SavePerformanceCycleParameter(this, companyId, userId, Id == 0);
            }

            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(validationResult);
        }

        [Trace]
        public ValidationResult Validate(IAwardValidationRepository repo, int companyId)
        {
            var validator = new PerformanceCycleParameterValidator(repo, companyId);
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }
    }
}
