using EM.DTO.Equityholders;
using System;
using System.Collections.Generic;

namespace EM.DTO.ESPP
{
    public class ESPPEnrollmentListDTO
    {
        [MaskAttribute(PropertyName = MaskableProperty.FirstName)]
        public string Name { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.ParticipantId)]
        public string Equityholdercode { get; set; }
        public string PlanName { get; set; }
        public string OpName { get; set; }
        public DateTime? OpBeginDate { get; set; }
        public DateTime? OpEndDate { get; set; }
        public string PpName { get; set; }
        public DateTime? PpBeginDate { get; set; }
        public DateTime? PpEndDate { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.TerminationDate)]
        public DateTime? TerminationDate { get; set; }
        public string EnrollmentStatus { get; set; }
        public DateTime ElectionDate { get; set; }
        public string PayrollAmount { get; set; }
        public string EnrollmentType { get; set; }
        public DateTime? LastModDateTime { get; set; }
        public int OfferingPeriodID { get; set; }
        public int EnrollmentId { get; set; }
        public string PayrollSiteId { get; set; }
        public string PayrollLocation { get; set; }
        public string PayrollCurrency { get; set; }
    }
}
