using System;
using System.Collections.Generic;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.ESPP.Enums;
using EM.BusinessLogic.ESPP.Validation;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation.Results;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.ESPP
{
    public class ESPPElection : BaseEntity
    {
        public int? ElectionId { get; set; }
        public decimal? EnrollmentNumber { get; set; }
        public int EquityHolderId { get; set; }
        //public DateTime TerminationDate { get; set; }
        public DateTime ElectionDate { get; set; }
        public int EsppPlanId { get; set; }
        public ESPPElectionStatus? EsppContributionStatus { get; set; }
        public decimal? ElectionAmount { get; set; }
        public ElectionContributionMethod ElectionContributionMethod{ get; set; }
        public List<EnrollmentElectionType> ElectionTypes { get; set; }
        public ElectionSource ElectionSource { get; set; }
        public int OfferingPeriodId { get; set; }
        public int EnrollmentId { get; set; }
        public int? EnrollmentPeriodId { get; set; }
        public int RefundTransactionId { get; set; }
        public bool RefundContribution { get; set; }
        public ulong? CorrelationId { get; set; }
        public int PurchasePeriodId { get; set; }
        public string PurchasePeriodNumber { get; set; }

        public string EnrollmentType { get; set; }
        public DateTime? LastModDateTime { get; set; }
        public decimal? RolloverAmount { get; set; }
        public decimal? RefundAmount { get; set; }
        public string historyDeleted { get; set; }
        public bool canDelete { get; set; }
        public ElectionContributionMethod RolloverContributionMethod { get; set; }
        public string EnrollmentCurrency { get; set; }


        [Trace]
        public ISaveResult AddMidCycleElection(int companyId, int offeringPeriodId, int enrollmentId, int userId, int sessionId,
            IESPPOfferingPeriodsRepository repo, IESPPValidationRepository validationRepo, bool isDateChanged, string type)
        {
            var validationResult = Validate(validationRepo);
            if (IsValid)
            {
                return repo.AddMidCyleElection(companyId, offeringPeriodId, enrollmentId, this, userId, sessionId, isDateChanged, type);
            }
            var errFactor = new ResultErrorFactory();
            return errFactor.GetErrorResult(validationResult);
        }

        [Trace]
        private ValidationResult Validate(IESPPValidationRepository validationRepository)
        {
            var validator = new ESPPElectionValidator(validationRepository);
            var validationResult = validator.Validate(this);
            IsValid = validationResult.IsValid;
            return validationResult;
        }

        public ESPPElection()
        {
            ElectionTypes = new List<EnrollmentElectionType>();
        }
    }
}
