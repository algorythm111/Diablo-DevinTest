using System;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Equityholders.Enums;

namespace EM.Tests.BusinessObjectTests.Equityholders
{
    public class EquityholderDataGenerator
    {

        public EquityHolder GenerateEquityHolder(string uniqueLastName, DateTime asOf)
        {
            var model = new EquityHolder();
            model.Id = 0;
            model.AsOfDate = asOf;
            model.FirstName = "Testing!";
            model.LastName = uniqueLastName;
            model.TaxID = DateTime.Now.ToShortTimeString();
            model.Comments = "hello from testing land";
            model.EmailAddress = "some@address.com";
            model.DateOfBirth = new DateTime(2010, 5, 2);
            model.OwnerName = "owner";
            model.EquityHolderCode = DateTime.Now.ToShortTimeString();
            model.EquityHolderCompanyInfo.HireDate = asOf;
            model.EquityHolderCompanyInfo.HireDateAsOf = asOf;
            model.EquityHolderCompanyInfo.TerminationDateAsOf = asOf;
            model.EquityHolderCompanyInfo.OwnershipPercent = 15;
            model.EquityHolderCompanyInfo.IsOver10PercentOwnerAsOf = asOf;
            model.EquityHolderCompanyInfo.IsDirector = true;
            model.EquityHolderCompanyInfo.IsDirectorAsOf = asOf;
            model.EquityHolderCompanyInfo.IsBlackoutInsider = true;
            model.EquityHolderCompanyInfo.IsBlackoutInsiderAsOf = asOf;
            model.EquityHolderCompanyInfo.IsNamedExecutive = false;
            model.EquityHolderCompanyInfo.IsNamedExecutiveAsOf = asOf;
            model.EquityHolderCompanyInfo.IsOfficer = false;
            model.EquityHolderCompanyInfo.IsOfficerAsOf = asOf;
            model.EquityHolderCompanyInfo.IsSection16Insider = false;
            model.EquityHolderCompanyInfo.IsSection16InsiderAsOf = asOf;
            model.EquityHolderCompanyInfo.Department = "Customer Support";
            model.EquityHolderCompanyInfo.DepartmentAsOf = asOf;
            model.EquityHolderCompanyInfo.Branch = "03C";
            model.EquityHolderCompanyInfo.BranchAsOf = asOf;
            model.EquityHolderCompanyInfo.Section = "Autotrader";
            model.EquityHolderCompanyInfo.SectionAsOf = asOf;
            model.EquityHolderCompanyInfo.Subsidiary = "GPS";
            model.EquityHolderCompanyInfo.SubsidiaryAsOf = asOf;
            model.EquityHolderCompanyInfo.ExperienceGroup = "Demo";
            model.EquityHolderCompanyInfo.ExperienceGroupAsOf = asOf;
            model.EquityHolderCompanyInfo.TaxEntityID = 47685; // watch out, this miight change and make the inserts fails!
            model.EquityHolderCompanyInfo.TaxEntityIDAsOf = asOf;
            model.EquityHolderCompanyInfo.Title = "CFO";
            model.EquityHolderCompanyInfo.TitleAsOf = asOf;
            model.EquityHolderCompanyInfo.Status = EquityHolderStatus.Active;
            model.EquityHolderCompanyInfo.StatusAsOf = asOf;
            model.EquityHolderCompanyInfo.Relationship = EquityHolderRelationship.Employee;
            model.EquityHolderCompanyInfo.RelationshipAsOf = asOf;
            model.EquityHolderInfo.SecurityHolderCategory = "Individual Investor";
            model.EquityHolderInfo.SecurityHolderCategoryAsOf = asOf;
            model.EquityHolderInfo.AnnualSalary = 50;
            model.EquityHolderInfo.AnnualSalaryAsOf = asOf;
            model.EquityHolderInfo.CompensationSource = "Brazil";
            model.EquityHolderInfo.CompensationSourceAsOf = asOf;
            model.EquityHolderInfo.Citizenship = "Cuba";
            model.EquityHolderInfo.CitizenshipAsOf = asOf;
            model.EquityHolderInfo.ExerciseTaxTreatment = "Form 1099";
            model.EquityHolderInfo.ExerciseTaxTreatmentAsOf = asOf;
            model.EquityHolderInfo.ExpatriateTaxStatus = "Domestic";
            model.EquityHolderInfo.ExpatriateTaxStatusAsOf = asOf;
            model.EquityHolderInfo.HomeCountry = "Italy";
            model.EquityHolderInfo.HomeCountryAsOf = asOf;
            model.EquityHolderInfo.HostCountry = "Japan";
            model.EquityHolderInfo.HostCountryAsOf = asOf;
            model.EquityHolderInfo.SecurityHolderGroup = "foo";
            model.EquityHolderInfo.SecurityHolderGroupAsOf = asOf;
            model.BusinessAddress.AsOfDate = asOf;
            model.BusinessAddress.AddressLine1 = "foo";
            model.ResidentialAddress.AsOfDate = asOf;
            model.ResidentialAddress.AddressLine1 = "foo";
            return model;
        }

        public EquityHolder GenerateFancyDatesEquityHolder(string uniqueLastName, DateTime asOf)
        {
            var model = new EquityHolder();
            model.Id = 0;
            model.AsOfDate = asOf;
            model.FirstName = "Testing!";
            model.LastName = uniqueLastName;
            model.TaxID = DateTime.Now.ToShortTimeString();
            model.Comments = "hello from testing land";
            model.EmailAddress = "some@address.com";
            model.DateOfBirth = new DateTime(2010, 5, 2);
            model.OwnerName = "owner";
            model.EquityHolderCode = DateTime.Now.ToShortTimeString();
            model.EquityHolderCompanyInfo.HireDate = asOf;
            model.EquityHolderCompanyInfo.HireDateAsOf = asOf.AddDays(-1);
            model.EquityHolderCompanyInfo.TerminationDateAsOf = asOf.AddDays(-2);
            model.EquityHolderCompanyInfo.OwnershipPercent = 15;
            model.EquityHolderCompanyInfo.IsOver10PercentOwnerAsOf = asOf.AddDays(-3);
            model.EquityHolderCompanyInfo.IsDirector = true;
            model.EquityHolderCompanyInfo.IsDirectorAsOf = asOf.AddDays(-4);
            model.EquityHolderCompanyInfo.IsBlackoutInsider = true;
            model.EquityHolderCompanyInfo.IsBlackoutInsiderAsOf = asOf.AddDays(-5);
            model.EquityHolderCompanyInfo.IsNamedExecutive = true;
            model.EquityHolderCompanyInfo.IsNamedExecutiveAsOf = asOf.AddDays(-6);
            model.EquityHolderCompanyInfo.IsOfficer = true;
            model.EquityHolderCompanyInfo.IsOfficerAsOf = asOf.AddDays(-7);
            model.EquityHolderCompanyInfo.IsSection16Insider = true;
            model.EquityHolderCompanyInfo.IsSection16InsiderAsOf = asOf.AddDays(-8);
            model.EquityHolderCompanyInfo.Department = "Customer Support";
            model.EquityHolderCompanyInfo.DepartmentAsOf = asOf.AddDays(-9);
            model.EquityHolderCompanyInfo.Branch = "03C";
            model.EquityHolderCompanyInfo.BranchAsOf = asOf.AddDays(-10);
            model.EquityHolderCompanyInfo.Section = "Autotrader";
            model.EquityHolderCompanyInfo.SectionAsOf = asOf.AddDays(-11);
            model.EquityHolderCompanyInfo.Subsidiary = "GPS";
            model.EquityHolderCompanyInfo.SubsidiaryAsOf = asOf.AddDays(-12);
            model.EquityHolderCompanyInfo.ExperienceGroup = "Demo";
            model.EquityHolderCompanyInfo.ExperienceGroupAsOf = asOf.AddDays(-13);            
            model.EquityHolderCompanyInfo.TaxEntityID = 47685;
            model.EquityHolderCompanyInfo.TaxEntityIDAsOf = asOf.AddDays(-14);
            model.EquityHolderCompanyInfo.Title = "CFO";
            model.EquityHolderCompanyInfo.TitleAsOf = asOf.AddDays(-15);
            model.EquityHolderCompanyInfo.Status = EquityHolderStatus.LeaveOfAbsence;
            model.EquityHolderCompanyInfo.StatusAsOf = asOf.AddDays(-16);
            model.EquityHolderCompanyInfo.Relationship = EquityHolderRelationship.NonEmployee;
            model.EquityHolderCompanyInfo.RelationshipAsOf = asOf.AddDays(-17);
            model.EquityHolderInfo.SecurityHolderCategory = "Individual Investor";
            model.EquityHolderInfo.SecurityHolderCategoryAsOf = asOf.AddDays(-18);
            model.EquityHolderInfo.AnnualSalary = 50;
            model.EquityHolderInfo.AnnualSalaryAsOf = asOf.AddDays(-19);
            model.EquityHolderInfo.CompensationSource = "Brazil";
            model.EquityHolderInfo.CompensationSourceAsOf = asOf.AddDays(-20);
            model.EquityHolderInfo.Citizenship = "Cuba";
            model.EquityHolderInfo.CitizenshipAsOf = asOf.AddDays(-21);
            model.EquityHolderInfo.ExerciseTaxTreatment = "Form 1099";
            model.EquityHolderInfo.ExerciseTaxTreatmentAsOf = asOf.AddDays(-22);
            model.EquityHolderInfo.ExpatriateTaxStatus = "Domestic";
            model.EquityHolderInfo.ExpatriateTaxStatusAsOf = asOf.AddDays(-22);
            model.EquityHolderInfo.HomeCountry = "Italy";
            model.EquityHolderInfo.HomeCountryAsOf = asOf.AddDays(-23);
            model.EquityHolderInfo.HostCountry = "Japan";
            model.EquityHolderInfo.HostCountryAsOf = asOf.AddDays(-24);
            model.EquityHolderInfo.SecurityHolderGroup = "foo";
            model.EquityHolderInfo.SecurityHolderGroupAsOf = asOf.AddDays(-25);
            model.BusinessAddress.AsOfDate = asOf.AddDays(-26);
            model.BusinessAddress.AddressLine1 = "foo";
            model.ResidentialAddress.AsOfDate = asOf.AddDays(-27);
            model.ResidentialAddress.AddressLine1 = "foo";
            return model;
        }

        public EquityHolder GenerateUpdatedEquityHolder(string uniqueLastName, DateTime asOf)
        {
            var model = new EquityHolder();
            model.Id = 0;
            model.AsOfDate = asOf;
            model.FirstName = "Testing Updated!!";
            model.LastName = uniqueLastName;
            model.TaxID = DateTime.Now.ToShortTimeString();
            model.Comments = "updated comments!";
            model.EmailAddress = "updated@address.com";
            model.DateOfBirth = new DateTime(2010, 5, 2);
            model.OwnerName = "updated owner";
            model.EquityHolderCode = DateTime.Now.ToShortTimeString();
            model.EquityHolderCompanyInfo.OwnershipPercent = 8;
            model.EquityHolderCompanyInfo.HireDate = new DateTime(2020, 1, 1);
            model.EquityHolderCompanyInfo.HireDateAsOf = asOf;
            model.EquityHolderCompanyInfo.TerminationDateAsOf = asOf;
            model.EquityHolderCompanyInfo.IsOver10PercentOwnerAsOf = asOf;
            model.EquityHolderCompanyInfo.IsDirector = false;
            model.EquityHolderCompanyInfo.IsDirectorAsOf = asOf;
            model.EquityHolderCompanyInfo.IsBlackoutInsider = true;
            model.EquityHolderCompanyInfo.IsBlackoutInsiderAsOf = asOf;
            model.EquityHolderCompanyInfo.IsNamedExecutive = true;
            model.EquityHolderCompanyInfo.IsNamedExecutiveAsOf = asOf;
            model.EquityHolderCompanyInfo.IsOfficer = false;
            model.EquityHolderCompanyInfo.IsOfficerAsOf = asOf;
            model.EquityHolderCompanyInfo.IsSection16Insider = true;
            model.EquityHolderCompanyInfo.IsSection16InsiderAsOf = asOf;
            model.EquityHolderCompanyInfo.Department = "Administrative Services"; // 67633
            model.EquityHolderCompanyInfo.DepartmentAsOf = asOf;
            model.EquityHolderCompanyInfo.Branch = "CT West"; // 451553
            model.EquityHolderCompanyInfo.BranchAsOf = asOf;
            model.EquityHolderCompanyInfo.Section = "Financial Reporting"; // 73627
            model.EquityHolderCompanyInfo.SectionAsOf = asOf;
            model.EquityHolderCompanyInfo.Subsidiary = "Smith"; // 782338
            model.EquityHolderCompanyInfo.SubsidiaryAsOf = asOf;
            model.EquityHolderCompanyInfo.ExperienceGroup = "Middle Managers"; // 73607
            model.EquityHolderCompanyInfo.ExperienceGroupAsOf = asOf;            
            model.EquityHolderCompanyInfo.TaxEntityID = 46584;
            model.EquityHolderCompanyInfo.TaxEntityIDAsOf = asOf;
            model.EquityHolderCompanyInfo.Title = "Head of Pricing"; // 67682
            model.EquityHolderCompanyInfo.TitleAsOf = asOf;
            model.EquityHolderCompanyInfo.Status = EquityHolderStatus.LeaveOfAbsence;
            model.EquityHolderCompanyInfo.StatusAsOf = asOf;
            model.EquityHolderCompanyInfo.Relationship = EquityHolderRelationship.NonEmployee;
            model.EquityHolderCompanyInfo.RelationshipAsOf = asOf;
            model.EquityHolderInfo.SecurityHolderCategory = "Family Trust"; // 73635
            model.EquityHolderInfo.SecurityHolderCategoryAsOf = asOf;
            model.EquityHolderInfo.AnnualSalary = 999;
            model.EquityHolderInfo.AnnualSalaryAsOf = asOf;
            model.EquityHolderInfo.CompensationSource = "Switzerland"; // 104837
            model.EquityHolderInfo.CompensationSourceAsOf = asOf;
            model.EquityHolderInfo.Citizenship = "France"; // 73573
            model.EquityHolderInfo.CitizenshipAsOf = asOf;
            model.EquityHolderInfo.ExerciseTaxTreatment = "Payroll Withholding"; // 10
            model.EquityHolderInfo.ExerciseTaxTreatmentAsOf = asOf;
            model.EquityHolderInfo.ExpatriateTaxStatus = "Foreign National"; // 505
            model.EquityHolderInfo.ExpatriateTaxStatusAsOf = asOf;
            model.EquityHolderInfo.HomeCountry = "Mexico"; // 104844
            model.EquityHolderInfo.HomeCountryAsOf = asOf;
            model.EquityHolderInfo.HostCountry = "Sweden"; // 104839
            model.EquityHolderInfo.HostCountryAsOf = asOf;
            model.EquityHolderInfo.SecurityHolderGroup = "foo updated";
            model.EquityHolderInfo.SecurityHolderGroupAsOf = asOf;
            model.BusinessAddress.AsOfDate = asOf;
            model.BusinessAddress.AddressLine1 = "foo1";
            model.ResidentialAddress.AsOfDate = asOf;
            model.ResidentialAddress.AddressLine1 = "foo1";
            return model;
        }


        public ParticipantAdvisor GenerateParticipantAdvisor(int uniqueequityholder)
        {
            var model = new ParticipantAdvisor();
            model.AccountActive = true;
            model.AccountAssociationCode = "X";
            model.AccountNumber = "12345";
            model.AccountTypeCode = "X";
            model.AdvisorId = 0;
            model.BrokerId = 0;
            model.DateClosed = null;
            model.DateOpened = null;
            model.EquityHolderId = uniqueequityholder;
            model.WireRoutingNumber = "121312";
            return model;
        }
    }
}
