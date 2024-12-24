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
        [MaskAttribute(PropertyName = MaskableProperty.Title)]
        public string Title { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.TitleAsOfDate)]
        public DateTime? TitleAsOf { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.Department)]
        public string Department { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.DepartmentAsOfDate)]
        public DateTime? DepartmentAsOf { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.Branch)]
        public string Branch { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.BranchAsOfDate)]
        public DateTime? BranchAsOf { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.Section)]
        public string Section { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.SectionAsOfDate)]
        public DateTime? SectionAsOf { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.Subsidiary)]
        public string Subsidiary { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.SubsidiaryAsOfDate)]
        public DateTime? SubsidiaryAsOf { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.TaxEntityCode)]
        public int TaxEntityID { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.TaxEntityCodeAsOfDate)]
        public DateTime? TaxEntityIDAsOf { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.ExperienceGroup)]
        public string ExperienceGroup { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.ExperienceGroupAsOfDate)]
        public DateTime? ExperienceGroupAsOf { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.HireDate)]
        public DateTime? HireDate { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.HireDateAsOfDate)]
        public DateTime HireDateAsOf { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.TerminationDate)]
        public DateTime? TerminationDate { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.TerminationDateAsOfDate)]
        public DateTime TerminationDateAsOf { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.TerminationReason)]
        public string TerminationType { get; set; }
        public int? TerminationTypeId { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.TerminationReasonAsOfDate)]
        public DateTime TerminationTypeAsOf { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.BlackoutInsider)]
        public bool IsBlackoutInsider { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.BlackoutInsiderAsOfDate)]
        public DateTime IsBlackoutInsiderAsOf { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.Section16Insider)]
        public bool IsSection16Insider { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.Section16InsiderAsOfDate)]
        public DateTime IsSection16InsiderAsOf { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.Officer)]
        public bool IsOfficer { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.OfficerAsOfDate)]
        public DateTime IsOfficerAsOf { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.NamedExecutive)]
        public bool IsNamedExecutive { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.NamedExecutiveAsOfDate)]
        public DateTime IsNamedExecutiveAsOf { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.IsOver10PercentOwner)]
        public bool IsOver10PercentOwner { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.IsOver10PercentOwnerAsOfDate)]
        public DateTime IsOver10PercentOwnerAsOf { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.Director)]
        public bool IsDirector { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.DirectorAsOfDate)]
        public DateTime IsDirectorAsOf { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.SuspendOfRestrictedAwardsUponTermination)]
        public bool SuspendAwardVestUponTerm { get; set; }
        public decimal OwnershipPercent { get; set; }
        public DateTime EarliestHireStatusAsOf { get; set; }
    }
}
