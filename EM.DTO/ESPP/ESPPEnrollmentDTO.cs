using EM.DTO.Equityholders;
using System;
using System.Collections.Generic;

namespace EM.DTO.ESPP
{
    public class ESPPEnrollmentDTO
    {
        public int Id { get; set; }
        public EquityHolderDTO Equityholder { get; set; }
        public string Status { get; set; } //enum
        public int PlanId { get; set; }
        public DateTime AsOfDate { get; set; }
        public DateTime? GrantDate { get; set; }
        public decimal? FairMarketValueAtGrant { get; set; }
        public int EnrollmentPeriodId { get; set; }
        public DateTime EnrollmentPeriodBeginDate { get; set; }
        public DateTime EnrollmentPeriodEndDate { get; set; }
        public int OfferingPeriodId { get; set; }
        public DateTime EnrollmentElectionDate { get; set; }
        //public string ElectionType { get; set; }
        public decimal ElectionAmount { get; set; }
        public DateTime WithdrawDate { get; set; }
        public List<ESPPElectionDTO> PayrollElections { get; set; }
        public string EsppPlanName { get; set; }
        public string EnrollmentPeriodRange { get; set; }
        public string OfferingPeriodRange { get; set; }
        public string RolledFrom { get; set; }
        public string RolledTo { get; set; }
        public ulong? CorrelationId { get; set; }
        public string FractionRefund { get; set; }
        public string OverlimitRefund { get; set; }
        public string TerminationContributionTreatment { get; set; } //enum
        public int OfferingPeriodWithdrawSuspendOption { get; set; }
        public int? withdrawdays { get; set; }
        public string InitialElection { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.Currency)]
        public string CompensationCurrencyIsoCode { get; set; }
        public string EnrollmentCurrency { get; set; }

    }
}
