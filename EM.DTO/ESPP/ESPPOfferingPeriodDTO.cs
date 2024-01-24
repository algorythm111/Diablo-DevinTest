using System;
using System.Collections.Generic;
using EM.BusinessLogic.ESPP;

namespace EM.DTO.ESPP
{
    public class ESPPOfferingPeriodDTO
    {
        public int Id { get; set; }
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
        public ESPPSimplePlanDTO Plan { get; set; }
        public string Status { get; set; } //enum
        public string RollForwardEnrollments { get; set; }
        public int? GrantPackeCodeId { get; set; }
        public ESPPOfferingPeriodPurchaseContributionsDTO PurchasesAndContributions { get; set; }
        public string OfferingPeriodCurrency { get; set; }
        public ElectionSettingsDTO ElectionSettings { get; set; }
        public string IsActivated { get; set; }
        public string CarryForwardFromOP { get; set; }
        public string activateOPProcessType { get; set; }
        public DateTime? ResetDate { get; set; }
        public string ResetToOPNumber { get; set; }
        public string RollForwardOn { get; set; }
        public bool AllowFractionalPenny { get; set; }
        //public List<ESPPPurchasePeriodDTO> PurchasePeriods { get; set; }
        //public List<ESPPEnrollmentPeriodsDTO> EnrollmentPeriods { get; set; }
        public ESPPSaleRestrictionDTO EsppSaleRestriction { get; set; }
        public string PlanSecurityCurrency { get; set; }
    }
}
