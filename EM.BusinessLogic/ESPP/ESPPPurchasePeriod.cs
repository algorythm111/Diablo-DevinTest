using System;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.ESPP.Validation;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using FluentValidation.Results;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.ESPP
{
    public class ESPPPurchasePeriod : BaseEntity
    {
        public int PurchasePeriodId { get; set; } // we should be using the ID property from BaseEntity
        public int? PurchasePeriodNum { get; set; }
        public int OfferingPeriodId { get; set; }
        public int PlanId { get; set; }
        public DateTime? BeginDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public decimal? FMVAtBeginning { get; set; }
        public decimal? PurchaseDateFMV { get; set; }
        public decimal? CompanyShareLimit { get; set; }
        public decimal? PurchaseShareLimit { get; set; }
        public decimal? FairMarketValueAtGrant { get; set; }
        public decimal? SharesPurchased { get; set; }
        public decimal? PurchaseTotal { get; set; }
        public decimal? PurchasePrice { get; set; }
        public string PlanName { get; set; }
        public string OfferingPeriodRange { get; set; }
        public DateTime? ResetDate { get; set; }
        public string ResetToOPNumber { get; set; }
        public string PlanSecurityCurrency { get; set; }

        [Transaction]
        public ISaveResult Save(IESPPOfferingPeriodsRepository repo, int companyId, int offeringPeriodId)
        {
            var validationResult = Validate();
            if (IsValid)
            {
                return repo.SavePurchasePeriod(companyId, offeringPeriodId, this);
            }
            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(validationResult);
        }

        [Trace]
        private ValidationResult Validate()
        {
            var validator = new ESPPPurchasePeriodValidator();
            var validationResult = validator.Validate(this);
            IsValid = validationResult.IsValid;
            return validationResult;
        }

    }
}
