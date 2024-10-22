using System;

namespace EM.DTO.BatchStatus
{
    public class RetirementEligibilityBatchReportData
    {
        public decimal BatchNO { get; set; }
        public string ParticipantID { get; set; }
        public string ParticipantName { get; set; }
        public string GrantNo { get; set; }
        public string GrantType { get; set; }
        public string PlanName { get; set; }
        public string REDate { get; set; }
        public string RuleID { get; set; }
        public DateTime? RuleLastModDateTime { get; set; }
        public string TaxationREDate { get; set; }
        public string TaxationRuleID { get; set; }
        public DateTime? TaxationLastModDateTime { get; set; }
        public string GrantDate { get; set; }
        public string GrantHolding { get; set; }
        public string BirthDate { get; set; }
        public string Age { get; set; }
        public string HireDate { get; set; }
        public string Experience { get; set; }
        public string ParticipantREDate { get; set; }
        public string ParticipantTaxationREDate { get; set; }
        public string ParticipantAttribute1 { get; set; }
        public string ParticipantAttribute2 { get; set; }
        public string ParticipantAttribute3 { get; set; }
        public string ParticipantAttribute4 { get; set; }
        public string ParticipantAttribute5 { get; set; }
        public string ParticipantAttribute6 { get; set; }
        public string ParticipantAttribute7 { get; set; }
        public string ParticipantAttribute8 { get; set; }
        public string ParticipantAttribute9 { get; set; }
        public string ParticipantAttribute10 { get; set; }
        public string MoreParticipantAttributes { get; set; }
    }
}


