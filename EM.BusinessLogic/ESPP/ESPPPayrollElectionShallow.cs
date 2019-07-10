using EM.BusinessLogic.ESPP.Enums;
using EM.BusinessLogic.Interfaces;
using System;

namespace EM.BusinessLogic.ESPP
{
    public class ESPPPayrollElectionShallow : BaseEntity
    {
        public DateTime AsOfDate { get; set; }
        public int? CorrelationId { get; set; }
        public decimal? ElectionAmount { get; set; }
        public ESPPPayrollElectionType ElectionType { get; set; }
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
