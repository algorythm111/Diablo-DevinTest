using System;

namespace EM.DTO.ESPP
{
    public class ESPPPayrollElectionHistoryShallowDTO
    {
        public DateTime AsOfDate { get; set; }
        public int? CorrelationId { get; set; }
        public decimal? ElectionAmount { get; set; }
        public int EnrollmentId { get; set; }
        public string EnrollmentType { get; set; }
        public int EquityHolderId { get; set; }
        public int EsppPlanId { get; set; }
        public DateTime LastModDateTime { get; set; }
        public bool Modification { get; set; }
        public string PercentOrDollar { get; set; }//enum
        public bool Refund { get; set; }
        public int? RefundTransactionId { get; set; }
        public bool Suspend { get; set; }
        public string SystmeEntrySource { get; set; }//enum
        public bool Withdraw { get; set; }
    }
}
