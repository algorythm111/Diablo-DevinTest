using System;
using System.Collections.Generic;

namespace EM.DTO.ESPP
{
    public class ESPPElectionDTO
    {
        public int? ElectionId { get; set; }
        public decimal? EnrollmentNumber { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.ParticipantId)]
        public int EquityHolderId { get; set; }
        public DateTime ElectionDate { get; set; }
        public int EsppPlanId { get; set; }
        public decimal? ElectionAmount { get; set; }
        public string ElectionContributionMethod { get; set; } // enum
        public List<string> ElectionTypes { get; set; } // enum
        public string ElectionSource { get; set; } // enum
        public int OfferingPeriodId { get; set; }
        public int EnrollmentId { get; set; }
        public int? EnrollmentPeriodId { get; set; }
        public int RefundTransactionId { get; set; }
        public bool RefundContribution { get; set; }
        public string EsppContributionStatus { get; set; } // enum
        public ulong? CorrelationId { get; set; }
        public string EnrollmentType { get; set; }
        public DateTime? LastModDateTime { get; set; }
        public decimal? RolloverAmount { get; set; }
        public decimal? RefundAmount { get; set; }
        public string RolloverContributionMethod { get; set; } // enum
        public string PurchasePeriodNumber { get; set; }
        public int PurchasePeriodId { get; set; }
        public string historyDeleted { get; set; }
        public bool canDelete { get; set; }
        public string EnrollmentCurrency { get; set; }
    }
}
