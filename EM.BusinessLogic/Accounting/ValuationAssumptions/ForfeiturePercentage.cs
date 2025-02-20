using Datadog.Trace.Annotations;
using EM.BusinessLogic.Accounting.Validations;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using FluentValidation.Results;
using System;
using System.Linq;

namespace EM.BusinessLogic.Accounting.ValuationAssumptions
{
    public class ForfeiturePercentage : BaseEntity
    {
        public int CompanyId { get; set; }
        public string ExperienceGroup { get; set; }
        public decimal? VestingPeriod { get; set; }
        public AwardType? AwardType { get; set; }
        public DateTime AsOfDate { get; set; }
        public decimal ForfeitureExperiencePercentage { get; set; }
        public decimal StatisticalForfeitureExperiencePercentage { get; set; }
        public ForfeitureMethod ForfeitureMethod { get; set; }
        public bool? IsPerformanceHybridEnabled { get; set; }
        public int? MetricNumber { get; set; }
        public string MetricName { get; set; }
        public DateTime? TrancheDate { get; set; }

        [Trace]
        public ISaveResult Save(IAccountingRepository accountingRepository)
        {
            var result = Validate();
            if (IsValid)
                return accountingRepository.SaveForfeiturePercentage(this, Id == 0);

            throw new Exception("Unable to save due to validation errors: " + string.Join(",", result.Errors.Select(x => x.ErrorMessage).ToList()));
        }

        [Trace]
        public ValidationResult Validate()
        {
            var validator = new ForfeiturePercentageValidator();
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }
    }
}
