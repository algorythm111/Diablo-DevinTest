using System;
using System.Collections.Generic;
using EM.BusinessLogic.Companies;
using EM.BusinessLogic.ESPP.Enums;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Securities;
using FluentValidation.Results;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.ESPP.Validation;

namespace EM.BusinessLogic.ESPP
{
    public class ESPPForfeitureExpPercent : BaseEntity
    {
        public int ForfeitureExpPctId { get; set; }
        public DateTime Asofdate { get; set; }
        public int CompanyId { get; set; }
        public Company Company { get; set; }
        public int? ExperienceGroupId { get; set; }
        public decimal? Ppmonths { get; set; }
        public decimal? StatisticalForfeiturePct { get; set; }
        public decimal? ForfeiturePct { get; set; }
        public DateTime? LastModDateTime { get; set; }
        public int? LastModUserId { get; set; }
        public string AllExperienceGroups { get; set; }
        public string AllPpMonths { get; set; }
        public DateTime? Begindate { get; set; }
        public decimal? SampleYears { get; set; }
        public decimal? AwardId { get; set; }
        public string AwardType { get; set; }
        public string ExperienceGroup { get; set; }
        public string StrCombine { get; set; }
        public ISaveResult Save(int companyId, int userId, IESPPValidationRepository validatonRepo, IESPPForfeitureExpPercentRepository repo)
        {
            var validationResult = Validate(validatonRepo, companyId);
            if (this.StrCombine == "0")
            { 
                IsValid = validationResult.IsValid;
            }
            else
            {
                var strNewcombine = this.CompanyId.ToString() + this.Asofdate.ToString("ddMMyyyy") +this.ExperienceGroupId.ToString() + this.Ppmonths.ToString();
                if (strNewcombine == this.StrCombine)
                {
                    IsValid = true;
                }
                else
                {
                    IsValid = validationResult.IsValid;
                }
            }
            if (IsValid)
            {
                return repo.SaveEsppForfeitureExpPercent(companyId, userId, this);
            }
            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(validationResult);
        }

        public ValidationResult Validate(IESPPValidationRepository repo, int companyId)
        {
        var validator = new ESPPForfeitureExpPercentValidator(repo);
        var validationResult = validator.Validate(this);
            return validationResult;
        }
}

}
