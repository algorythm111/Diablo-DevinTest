using System;
using System.Linq;
using EM.BusinessLogic.Accounting.Validations;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using FluentValidation.Results;
using NewRelic.Api.Agent;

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

        [Transaction]
        public ISaveResult Save(IAccountingRepository accountingRepository)
        {
            if (IsValid)
            {
                return accountingRepository.SaveForfeiturePercentage(this, Id == 0);
            }
            var result = Validate();
            if (IsValid)
            {
                var saveResult = Save(accountingRepository);
                return saveResult;
            }

            throw new Exception("Unable to save due to validation errors: " + string.Join(",", result.Errors.Select(x => x.ErrorMessage).ToList()));
        }

        [Transaction]
        public ValidationResult Validate()
        {
            var validator = new ForfeiturePercentageValidator();
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }
    }
}
