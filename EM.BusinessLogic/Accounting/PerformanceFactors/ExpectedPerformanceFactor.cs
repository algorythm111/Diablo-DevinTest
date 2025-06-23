using System;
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
using EM.BusinessLogic.Interfaces.Validation;

namespace EM.BusinessLogic.Accounting.PerformanceFactors
{
    public class ExpectedPerformanceFactor : BaseEntity
    {
        public int CompanyId { get; set; }
        public AwardType AwardType { get; set; }
        public DateTime GrantDate { get; set; }
        public DateTime AsOfDate { get; set; }
        public string AwardNumber { get; set; }
        public decimal PerformanceFactor { get; set; }
        public int Plan { get; set; }
        public string PlanName { get; set; }
        public int GrantPackageCodeId { get; set; }
        public string GrantPackageCode { get; set; }
        public DateTime? VestingDate { get; set; }
        public decimal? MetricNumber { get; set; }
        public decimal? MetricId { get; set; }
        public decimal? PerfCycle { get; set; }
        public decimal? MinimumPerformanceFactor { get; set; }
        public decimal? MaximumPerformanceFactor { get; set; }
        public string MetricName { get; set; }
        public string PerfCycleName { get; set; }
        public List<EquityHolderAttributeDTO> ParticipantAttributes { get; set; }

        [Trace]
        private ValidationResult Validate(IAccountingValidationRepository validationRepo)
        {
            var validator = new ExpectedPerformanceFactorValidator(validationRepo);
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }

        [Trace]
        public ISaveResult Save(IAccountingRepository accountingRepository, IAccountingValidationRepository validationRepo, int userId=0)
        {
            if (IsValid)
            {
                return accountingRepository.SaveExpectedPerformanceFactor(this, userId);
            }

            var result = Validate(validationRepo);
            if (result.IsValid)
            {
                return Save(accountingRepository, validationRepo, userId);
            }

            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(result);
        }
    }
}
