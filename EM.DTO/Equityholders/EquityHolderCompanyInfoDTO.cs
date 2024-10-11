using System;

namespace EM.DTO.Equityholders
{
    public class EquityHolderCompanyInfoDTO
    {
        [MaskAttribute(PropertyName = MaskableProperty.Relationship)]
        public string Relationship { get; set; } // enum
        [MaskAttribute(PropertyName = MaskableProperty.RelationshipAsOfDate)]
        public DateTime RelationshipAsOf { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.Status)]
        public string Status { get; set; } // enum
        [MaskAttribute(PropertyName = MaskableProperty.StatusAsOfDate)]
        public DateTime StatusAsOf { get; set; }
        public string Title { get; set; }
        public DateTime? TitleAsOf { get; set; }
        public string Department { get; set; }
        public DateTime? DepartmentAsOf { get; set; }
        public string Branch { get; set; }
        public DateTime? BranchAsOf { get; set; }
        public string Section { get; set; }
        public DateTime? SectionAsOf { get; set; }
        public string Subsidiary { get; set; }
        public DateTime? SubsidiaryAsOf { get; set; }
        public int TaxEntityID { get; set; }
        public DateTime? TaxEntityIDAsOf { get; set; }
        public string ExperienceGroup { get; set; }
        public DateTime? ExperienceGroupAsOf { get; set; }
        public DateTime? HireDate { get; set; }
        public DateTime HireDateAsOf { get; set; }
        public DateTime? TerminationDate { get; set; }
        public DateTime TerminationDateAsOf { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.TerminationReason)]
        public string TerminationType { get; set; }
        public int? TerminationTypeId { get; set; }
        public DateTime TerminationTypeAsOf { get; set; }
        public bool IsBlackoutInsider { get; set; }
        public DateTime IsBlackoutInsiderAsOf { get; set; }
        public bool IsSection16Insider { get; set; }
        public DateTime IsSection16InsiderAsOf { get; set; }
        public bool IsOfficer { get; set; }
        public DateTime IsOfficerAsOf { get; set; }
        public bool IsNamedExecutive { get; set; }
        public DateTime IsNamedExecutiveAsOf { get; set; }
        public bool IsOver10PercentOwner { get; set; }
        public DateTime IsOver10PercentOwnerAsOf { get; set; }
        public bool IsDirector { get; set; }
        public DateTime IsDirectorAsOf { get; set; }
        public bool SuspendAwardVestUponTerm { get; set; }
        public decimal OwnershipPercent { get; set; }
        public DateTime EarliestHireStatusAsOf { get; set; }
    }
}
