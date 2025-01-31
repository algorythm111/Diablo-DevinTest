using System;
using EM.BusinessLogic.Accounting.Enums;
using EM.BusinessLogic.Accounting.Validations;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using FluentValidation.Results;
using Datadog.Trace.Annotations;
using EM.DTO.Companies;
using System.Collections.Generic;

namespace EM.BusinessLogic.Accounting.PerformanceFactors
{
    public class PerformanceFlag : BaseEntity
    {
        public int CompanyId { get; set; }
        public AwardType? AwardType { get; set; }
        public string AwardNumber { get; set; }
        public decimal PlanId { get; set; }
        public string PlanName { get; set; }
        public DateTime? GrantDate { get; set; }
        public PerformanceFlagType Flag { get; set; }
        public DateTime AsOfDate { get; set; }
        public int? Metric { get; set; }
        public DateTime? CycleDate { get; set; }
        public List<EquityHolderAttributeDTO> ParticipantAttributes { get; set; }

        [Trace]
        public ISaveResult Save(IAccountingRepository accountingRepository)
        {
            var result = Validate();
            if (IsValid)
                return accountingRepository.SavePerformanceFlag(this);

            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(result);
        }

        [Trace]
        private ValidationResult Validate()
        {
            var validator = new PerformanceFlagValidator();
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }
    }
}
