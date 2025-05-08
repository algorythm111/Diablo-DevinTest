using System;

namespace EM.BusinessLogic.Equityholders
{
    public class TempEquityholder
    {
        public decimal Id { get; set; }
        public decimal? CompanyId { get; set; }
        public string Firstname { get; set; }
        public string MiddleName { get; set; }
        public string Lastname { get; set; }
        public string EquityHolderCode { get; set; }
        public string OwnerName { get; set; }
        public string NickName { get; set; }
        public string Email { get; set; }
        public string RefField { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public DateTime? RetirementEligibilityDate { get; set; }
        public string TransferAgentAcctNbr { get; set; }
        public string Comments { get; set; }
        public decimal? UserId { get; set; }
        public string SuspendVestOnTerm { get; set; }
        public string SecurityHolderGroup { get; set; }
        public string HomeCountry { get; set; }
        public string HostCountry { get; set; }
        public string CitizenshipCountry { get; set; }
        public string CompensationSource { get; set; }
        public string ExpatriateTaxStatus { get; set; }
        public string ExerciseTaxStatus { get; set; }
        public string ExerciseTaxTreatment { get; set; }
        public string SecurityHolderCategory { get; set; }
        public string IsBlackoutInsider { get; set; }
        public string IsSection16Insider { get; set; }
        public string IsOfficer { get; set; }
        public string IsExec { get; set; }
        public string OwnershipPercent { get; set; }
        public string IsDirector { get; set; }
        public string RelationshipToCompanyCode { get; set; }
        public string Salary { get; set; }
        public string StatusCode { get; set; }
        public DateTime? HireDate { get; set; }
        public DateTime? TerminationDate { get; set; }
        public string TerminationType { get; set; }
        public int? TerminationTypeId { get; set; }
        public string Title { get; set; }
        public string Branch { get; set; }
        public string Section { get; set; }
        public string Subsidiary { get; set; }
        public decimal? TaxEntityId { get; set; }
        public string ExperienceGroup { get; set; }
        public string Department { get; set; }
        public string PayrollSiteId { get; set; }
        public string PayrollLocation { get; set; }
        public decimal ValidBrokerageAccounts { get; set; }

        public string ProhibitEsppLongShares { get; set; }
        public string ProhibitOptionLongShares { get; set; }
        public string ProhibitRsLongShares { get; set; }
        public string Is10b51 { get; set; }
        public string IsMobileTaxGroup { get; set; }

        
        public string PreClearanceReqd { get; set; }
    }
}
