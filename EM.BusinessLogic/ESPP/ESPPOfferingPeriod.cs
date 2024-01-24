using System;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.ESPP.Enums;
using EM.BusinessLogic.ESPP.Validation;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation.Results;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.ESPP
{
    public class ESPPOfferingPeriod : BaseEntity
    {
        public int OfferingPeriodID { get; set; }
        public string OfferingPeriodNumber { get; set; }
        public int EsppPlanId { get; set; }
        public DateTime? BeginDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool UseCertentForEligibility { get; set; }
        public string OfferingPeriodUserCode1 { get; set; }
        public string OfferingPeriodUserCode2 { get; set; }
        public string ESPPSubscriptionAgreementCode { get; set; }
        public int EnrolledCount { get; set; }
        public string ActiveEnrollmentPeriod { get; set; }
        public string ActivePurchasePeriod { get; set; }
        public decimal? FairMarketValueAtGrant { get; set; }
        public decimal? OfferingPeriodDuration { get; set; }
        public string OfferingPeriodUnits { get; set; }
        public decimal? PurchasePeriodDuration { get; set; }
        public ESPPSimplePlan Plan { get; set; }
        public ESPPOfferingPeriodStatus Status { get; set; }
        public string RollForwardEnrollments { get; set; }
        public int? GrantPackeCodeId { get; set; }
        public ESPPOfferingPeriodPurchaseContributions PurchasesAndContributions { get; set; }
        public string OfferingPeriodCurrency { get; set; }
        public ElectionSettings ElectionSettings { get; set; }
        public string IsActivated { get; set; }
        public string CarryForwardFromOP { get; set; }
        public string activateOPProcessType { get; set; }

        public DateTime? ResetDate { get; set; }
        public string ResetToOPNumber { get; set; }
        public string RollForwardOn { get; set; }
        public bool AllowFractionalPenny { get; set; }
        public ESPPSaleRestriction ESPPSaleRestriction { get; set; }
        public string PlanSecurityCurrency { get; set; }

        //no need to validate these as offering period does not need to contain purchase period and enorllment period
        //public List<ESPPPurchasePeriod> PurchasePeriods { get; set; }
        //public List<ESPPEnrollmentPeriod> EnrollmentPeriods { get; set; }
        //public ESPPOfferingPeriod()
        //{
        //    PurchasePeriods = new List<ESPPPurchasePeriod>();
        //    EnrollmentPeriods = new List<ESPPEnrollmentPeriod>();
        //}

        [Transaction]
        public ISaveResult Save(int companyId, IESPPValidationRepository validatonRepo, IESPPOfferingPeriodsRepository repo)
        {
            var validationResult = Validate(validatonRepo);
            IsValid = validationResult.IsValid;
            if (IsValid)
            {
                return repo.SaveOfferingPeriod(companyId, this);
            }
            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(validationResult);
        }

        [Transaction]
        public ValidationResult Validate(IESPPValidationRepository repo)
        {
            var validator = new ESPPOfferingPeriodValidator(repo);
            var validationResult = validator.Validate(this);
            return validationResult;
        }
        //public string DisplayOpName
        //{
        //    get
        //    {
        //        return OfferingPeriodNumber + " (" + BeginDate + "-" + EndDate + ")";
        //    }
        //}
    }
}
