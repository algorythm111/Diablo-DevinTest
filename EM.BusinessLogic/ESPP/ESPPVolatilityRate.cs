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
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.ESPP
{
    public class ESPPVolatilityRate : BaseEntity
    {
        public decimal VolatilityRateId { get; set; }
        public DateTime VolatilityDate { get; set; }
        public Security Security { get; set; }
        public decimal? VolatilityRate { get; set; }
        public decimal? ExpectedLife { get; set; }
        public string AllExpectedLife { get; set; }
        public decimal? SampleExpectedLife { get; set; }
        public DateTime? BeginDate { get; set; }
        public DateTime? LastModDateTime { get; set; }
        public decimal? LastModUserId { get; set; }
        public ESPPOfferingPeriod EsppOfferingPeriod { get; set; }
        public ESPPPurchasePeriod EsppPurchasePeriod { get; set; }
        public ESPPPlan EsppPlan { get; set; }
        public string EsppPlanName { get; set; }
        public string EsppOfferingPeriodName { get; set; }
        public string EsppPurchasePeriodName { get; set; }
        public decimal? OfferingPeriodId { get; set; }
        public decimal? PurchasePeriodId { get; set; }
        public decimal? EsppPlanId { get; set; }
        public decimal? SecurityId { get; set; }
        public string StrCombine { get; set; }

        [Transaction]
        public ISaveResult Save(int companyId, int userId, IESPPValidationRepository validationRepo,
            IESPPVolatilityRateRepository repo)
        {
            var validationResult = Validate(validationRepo, companyId);
            if (this.StrCombine == "0")
            {
                IsValid = validationResult.IsValid;
            }
            else
            {
                var strNewcombine = this.VolatilityDate.ToString("ddMMyyyy") + this.SecurityId.ToString() + this.EsppPlanId.ToString() + this.OfferingPeriodId.ToString()+ this.PurchasePeriodId.ToString();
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
                return repo.SaveEsppVolatilityRate(companyId, userId, this);
            }
            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(validationResult);
        }

        [Transaction]
        public ValidationResult Validate(IESPPValidationRepository repo, int companyId)
        {
            var validator = new ESPPVolatilityRateValidator(repo);
            var validationResult = validator.Validate(this);
            return validationResult;
        }
    }
}
