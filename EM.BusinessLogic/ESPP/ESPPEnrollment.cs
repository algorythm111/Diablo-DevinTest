using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.ESPP.Enums;
using EM.BusinessLogic.ESPP.Validation;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation.Results;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;

namespace EM.BusinessLogic.ESPP
{
    public class ESPPEnrollment : BaseEntity
    {
        public EquityHolder Equityholder { get; set; }
        public ESPPEnrollmentStatus? Status { get; set; }
        public int PlanId { get; set; }
        public DateTime AsOfDate { get; set; }
        public DateTime? GrantDate { get; set; }
        public decimal? FairMarketValueAtGrant { get; set; }
        public int EnrollmentPeriodId { get; set; }
        public DateTime EnrollmentPeriodBeginDate { get; set; }
        public DateTime EnrollmentPeriodEndDate { get; set; }
        public int OfferingPeriodId { get; set; }
        //public EnrollmentType EnrollmentType { get; set; }
        public DateTime EnrollmentElectionDate { get; set; }
        public ElectionContributionMethod ElectionType { get; set; }
        public decimal ElectionAmount { get; set; }
        public DateTime? WithdrawDate { get; set; }
        public List<ESPPElection> PayrollElections { get; set; }
        public int? EligibilityId { get; set; }

        public string EsppPlanName { get; set; }
        public string EnrollmentPeriodRange { get; set; }
        public string OfferingPeriodRange { get; set; }
        public string RolledFrom { get; set; }
        public string RolledTo { get; set; }
        public ulong? CorrelationId { get; set; }
        public ESPPPlanPostPurchaseResidualHandling FractionRefund { get; set; }
        public ESPPPlanPostPurchaseResidualHandling OverlimitRefund { get; set; }
        public TerminationContributionTreatment? TerminationContributionTreatment { get; set; }
        public int OfferingPeriodWithdrawSuspendOption { get; set; }
        public int? withdrawdays { get; set; }
        public decimal? InitialElection { get; set; }
        public string EnrollmentCurrency { get; set; }
        public string CompensationCurrencyIsoCode { get; set; }

        public ESPPEnrollment()
        {
            PayrollElections = new List<ESPPElection>();
        }

        [Transaction]
        public ISaveResult CreateEnrollment(IESPPValidationRepository validationRepository,
            IESPPOfferingPeriodsRepository offeringPeriodsRepository, int companyId, int userId, int sessionId)
        {
            var validationResult = Validate(validationRepository);
            if (validationResult.IsValid)
            {
                return offeringPeriodsRepository.CreateEnrollment(companyId, OfferingPeriodId, this, userId, sessionId);
            }
            var errResult = new ResultErrorFactory();
            return errResult.GetErrorResult(validationResult);
        }

        // Might be used inthe future
        //public ISaveResult UpdateEnrollment(IESPPValidationRepository validationRepository,
        //    IESPPOfferingPeriodsRepository offeringPeriodsRepository, int companyId, int userId, int sessionId)
        //{
        //    var validationResult = Validate(validationRepository);
        //    if (validationResult.IsValid)
        //    {
        //        return offeringPeriodsRepository.UpdateEnrollment(companyId, OfferingPeriodId, this, userId, sessionId);
        //    }
        //    var errResult = new ResultErrorFactory();
        //    return errResult.GetErrorResult(validationResult);
        //}
        [Trace]
        private ValidationResult Validate(IESPPValidationRepository validationRepository)
        {
            var validator = new ESPPEnrollmentValidator(validationRepository);
            var validationResult = validator.Validate(this);
            IsValid = validationResult.IsValid;
            return validationResult;
        }

        //private DateTime GetElectionDate(IESPPOfferingPeriodsRepository repo, int companyId)
        //{
        //    var enrollmentPeriod =
        //        repo.GetEnrollmentPeriods(companyId, OfferingPeriodId).First(x => x.Id == EnrollmentPeriodId);
        //    if (enrollmentPeriod.PurchasePeriodId.HasValue)
        //    {
        //        var purchasePeriod =
        //            repo.GetPurchasePeriods(companyId, OfferingPeriodId)
        //                .First(x => x.Id == enrollmentPeriod.PurchasePeriodId.Value);
        //        return purchasePeriod.BeginDate.Value;
        //    }
        //    else
        //    {
        //        var offeringPeriod = repo.GetEsppOfferingPeriod(companyId, OfferingPeriodId);
        //        return offeringPeriod.BeginDate.Value;
        //    }
        //}
    }
}
