using System;
using System.Collections.Generic;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.ESPP.Enums;
using EM.BusinessLogic.ESPP.Validation;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation.Results;

namespace EM.BusinessLogic.ESPP
{
    public class ESPPPayrollElectionShallow : BaseEntity
    {
        public DateTime AsOfDate { get; set; }
        public int? CorrelationId { get; set; }
        public decimal? ElectionAmount { get; set; }
        public string ElectionType { get; set; }
        public int EnrollmentId { get; set; }
        public int? EnrollmentPeriodId { get; set; }
        public string EnrollmentType { get; set; }
        public int EquityHolderId { get; set; }
        public int EsppPlanId { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime LastModDateTime { get; set; }
        public bool Modification { get; set; }
        public ElectionContributionMethod PercentOrDollar { get; set; }
        public bool Refund { get; set; }
        public int? RefundTransactionId { get; set; }
        public bool Suspend { get; set; }
        public ElectionSource SystmeEntrySource { get; set; }
        public bool Withdraw { get; set; }
    }
}
