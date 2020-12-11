using System;
using EM.BusinessLogic.Equityholders.Enums;
using System.Collections.Generic;
using System.Linq;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Equityholders
{
    public class EquityHolderCompanyInfo
    {
        private EquityHolderRelationship _relationship;
        public EquityHolderRelationship Relationship
        {
            get { return _relationship; }
            set
            {
                if (value == EquityHolderRelationship.NonEmployee)
                {
                    IsNamedExecutive = false;
                }
                _relationship = value;
            }
        }

        public DateTime RelationshipAsOf { get; set; }
        public EquityHolderStatus Status { get; set; }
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
        public string TerminationType { get; set; }
        public DateTime TerminationTypeAsOf { get; set; }
        public bool IsBlackoutInsider { get; set; }
        public DateTime IsBlackoutInsiderAsOf { get; set; }
        public bool IsSection16Insider { get; set; }
        public DateTime IsSection16InsiderAsOf { get; set; }
        public bool IsOfficer { get; set; }
        public DateTime IsOfficerAsOf { get; set; }
        public bool IsNamedExecutive { get; set; }
        public DateTime IsNamedExecutiveAsOf { get; set; }
        public bool IsOver10PercentOwner { get; private set; }
        public DateTime IsOver10PercentOwnerAsOf { get; set; }
        public bool IsDirector { get; set; }
        public DateTime IsDirectorAsOf { get; set; }
        public bool SuspendAwardVestUponTerm { get; set; }
        public DateTime EarliestHireStatusAsOf { get; set; }

        private decimal? _ownershipPercent;
        public decimal? OwnershipPercent
        {
            get
            {
                return _ownershipPercent;
            }
            set
            {
                _ownershipPercent = value;
                IsOver10PercentOwner = value > 10;
            }
        }

        public EquityHolderCompanyInfo()
        {
            TerminationType = "";
        }


        [Transaction]
        public List<DateTime> GetUniqueAsOfDates(bool neverBeenTerminated, EquityHolderStatus status)
        {
            List<DateTime> asOfDates = new List<DateTime>();
            if (!asOfDates.Contains(RelationshipAsOf.Date)) asOfDates.Add(RelationshipAsOf.Date);
            if (!asOfDates.Contains(StatusAsOf.Date) && !(neverBeenTerminated && status == EquityHolderStatus.Active)) asOfDates.Add(StatusAsOf.Date);
            if (!asOfDates.Contains(TerminationTypeAsOf.Date)) asOfDates.Add(TerminationTypeAsOf.Date);
            if (!asOfDates.Contains(TerminationDateAsOf.Date)) asOfDates.Add(TerminationDateAsOf.Date);
            if (!asOfDates.Contains(IsOver10PercentOwnerAsOf.Date)) asOfDates.Add(IsOver10PercentOwnerAsOf.Date);
            if (!asOfDates.Contains(IsDirectorAsOf.Date)) asOfDates.Add(IsDirectorAsOf.Date);
            if (!asOfDates.Contains(IsBlackoutInsiderAsOf.Date)) asOfDates.Add(IsBlackoutInsiderAsOf.Date);
            if (!asOfDates.Contains(IsNamedExecutiveAsOf.Date)) asOfDates.Add(IsNamedExecutiveAsOf.Date);
            if (!asOfDates.Contains(IsOfficerAsOf.Date)) asOfDates.Add(IsOfficerAsOf.Date);
            if (!asOfDates.Contains(IsSection16InsiderAsOf.Date)) asOfDates.Add(IsSection16InsiderAsOf.Date);
            if (BranchAsOf.HasValue && !asOfDates.Contains(BranchAsOf.Value)) asOfDates.Add(BranchAsOf.Value);
            if (DepartmentAsOf.HasValue && !asOfDates.Contains(DepartmentAsOf.Value)) asOfDates.Add(DepartmentAsOf.Value);
            if (ExperienceGroupAsOf.HasValue && !asOfDates.Contains(ExperienceGroupAsOf.Value)) asOfDates.Add(ExperienceGroupAsOf.Value);
            if (SectionAsOf.HasValue && !asOfDates.Contains(SectionAsOf.Value)) asOfDates.Add(SectionAsOf.Value);
            if (SubsidiaryAsOf.HasValue && !asOfDates.Contains(SubsidiaryAsOf.Value)) asOfDates.Add(SubsidiaryAsOf.Value);
            if (TaxEntityIDAsOf.HasValue && !asOfDates.Contains(TaxEntityIDAsOf.Value)) asOfDates.Add(TaxEntityIDAsOf.Value);
            if (TitleAsOf.HasValue && !asOfDates.Contains(TitleAsOf.Value)) asOfDates.Add(TitleAsOf.Value);

            asOfDates = asOfDates.Distinct().ToList();
            var badDates = asOfDates.Where(x => x.Year < 1900).ToList();
            asOfDates.RemoveAll(x => badDates.Contains(x));
            if (asOfDates.Count == 0)
            {
                asOfDates.Add(DateTime.Now.Date);
            }

            return asOfDates;
        }
    }
}
