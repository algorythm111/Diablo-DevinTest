using System;
using System.Collections.Generic;
using Xunit;

namespace EM.Tests.RepositoryTests.FilterTests
{
    public class EquityholderFilterTests : BaseTest
    {
        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestId()
        {
            int companyId = 106371; // ABCC
            int userId = SessionScaffolder.GetUserId("ENGR");
            var filters = new Dictionary<string, List<string>>();
            filters.Add("id", new List<string> { "3770235", "3168061", "542078" });
            var items = EquityHolderRepository.GetEquityholdersWithSprocNew(userId, companyId, 100, 1, DateTime.Now, filters).Item2;
            Assert.NotEmpty(items);
            Assert.True(items.Count == 3);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestDisplayName()
        {
            int companyId = 106371; // ABCC
            int userId = SessionScaffolder.GetUserId("ENGR");
            var filters = new Dictionary<string, List<string>>();
            filters.Add("displayName", new List<string> { "a" });
            var equityholders = EquityHolderRepository.GetEquityholdersWithSprocNew(userId, companyId, 100, 1, DateTime.Now, filters).Item2;
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestFirstName()
        {
            int companyId = 106371; // ABCC
            int userId = SessionScaffolder.GetUserId("ENGR");
            var filters = new Dictionary<string, List<string>>();
            filters.Add("firstName", new List<string> { "a" });
            var equityholders = EquityHolderRepository.GetEquityholdersWithSprocNew(userId, companyId, 100, 1, DateTime.Now, filters).Item2;
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestMiddleName()
        {
            int companyId = 106371; // ABCC
            int userId = SessionScaffolder.GetUserId("ENGR");
            var filters = new Dictionary<string, List<string>>();
            filters.Add("middleName", new List<string> { "a" });
            var equityholders = EquityHolderRepository.GetEquityholdersWithSprocNew(userId, companyId, 100, 1, DateTime.Now, filters).Item2;
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestLastName()
        {
            int companyId = 106371; // ABCC
            int userId = SessionScaffolder.GetUserId("ENGR");
            var filters = new Dictionary<string, List<string>>();
            filters.Add("lastName", new List<string> { "a" });
            var equityholders = EquityHolderRepository.GetEquityholdersWithSprocNew(userId, companyId, 100, 1, DateTime.Now, filters).Item2;
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestEqhCode()
        {
            int companyId = 106371; // ABCC
            int userId = SessionScaffolder.GetUserId("ENGR");
            var filters = new Dictionary<string, List<string>>();
            filters.Add("equityHolderCode", new List<string> { "a" });
            var equityholders = EquityHolderRepository.GetEquityholdersWithSprocNew(userId, companyId, 100, 1, DateTime.Now, filters).Item2;
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestOwnerName()
        {
            int companyId = 106371; // ABCC
            int userId = SessionScaffolder.GetUserId("ENGR");
            var filters = new Dictionary<string, List<string>>();
            filters.Add("ownerName", new List<string> { "a" });
            var equityholders = EquityHolderRepository.GetEquityholdersWithSprocNew(userId, companyId, 100, 1, DateTime.Now, filters).Item2;
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestNickName()
        {
            int companyId = 106371; // ABCC
            int userId = SessionScaffolder.GetUserId("ENGR");
            var filters = new Dictionary<string, List<string>>();
            filters.Add("nickName", new List<string> { "a" });
            var equityholders = EquityHolderRepository.GetEquityholdersWithSprocNew(userId, companyId, 100, 1, DateTime.Now, filters).Item2;
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestEmail()
        {
            int companyId = 106371; // ABCC
            int userId = SessionScaffolder.GetUserId("ENGR");
            var filters = new Dictionary<string, List<string>>();
            filters.Add("emailAddress", new List<string> { "a" });
            var equityholders = EquityHolderRepository.GetEquityholdersWithSprocNew(userId, companyId, 100, 1, DateTime.Now, filters).Item2;
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestRefField()
        {
            int companyId = 106371; // ABCC
            int userId = SessionScaffolder.GetUserId("ENGR");
            var filters = new Dictionary<string, List<string>>();
            filters.Add("referenceField", new List<string> { "0111" });
            var equityholders = EquityHolderRepository.GetEquityholdersWithSprocNew(userId, companyId, 100, 1, DateTime.Now, filters).Item2;
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestDOB()
        {
            int companyId = 106371; // ABCC
            int userId = SessionScaffolder.GetUserId("ENGR");
            var filters = new Dictionary<string, List<string>>();
            filters.Add("dateOfBirth", new List<string> { "1/22/1979" });
            var equityholders = EquityHolderRepository.GetEquityholdersWithSprocNew(userId, companyId, 100, 1, DateTime.Now, filters).Item2;
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestRetElig()
        {
            int companyId = 106371; // ABCC
            int userId = SessionScaffolder.GetUserId("ENGR");
            var filters = new Dictionary<string, List<string>>();
            filters.Add("retirementEligibilityDate", new List<string> { "10/31/2015" });
            var equityholders = EquityHolderRepository.GetEquityholdersWithSprocNew(userId, companyId, 100, 1, DateTime.Now, filters).Item2;
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestTransferAcct()
        {
            int companyId = 106371; // ABCC
            int userId = SessionScaffolder.GetUserId("ENGR");
            var filters = new Dictionary<string, List<string>>();
            filters.Add("transferAgentAccountNumber", new List<string> { "999999999" });
            var equityholders = EquityHolderRepository.GetEquityholdersWithSprocNew(userId, companyId, 100, 1, DateTime.Now, filters).Item2;
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestComments()
        {
            int companyId = 106371; // ABCC
            int userId = SessionScaffolder.GetUserId("ENGR");
            var filters = new Dictionary<string, List<string>>();
            filters.Add("comments", new List<string> { "a" });
            var equityholders = EquityHolderRepository.GetEquityholdersWithSprocNew(userId, companyId, 100, 1, DateTime.Now, filters).Item2;
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestSecurityGroup()
        {
            int companyId = 106371; // ABCC
            int userId = SessionScaffolder.GetUserId("ENGR");
            var filters = new Dictionary<string, List<string>>();
            filters.Add("equityHolderInfo.securityHolderGroup", new List<string> { "a" });
            var equityholders = EquityHolderRepository.GetEquityholdersWithSprocNew(userId, companyId, 100, 1, DateTime.Now, filters).Item2;
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestSecCategory()
        {
            int companyId = 106371; // ABCC
            int userId = SessionScaffolder.GetUserId("ENGR");
            var filters = new Dictionary<string, List<string>>();
            filters.Add("equityHolderInfo.securityHolderCategory", new List<string> { "Lender" });
            var equityholders = EquityHolderRepository.GetEquityholdersWithSprocNew(userId, companyId, 100, 1, DateTime.Now, filters).Item2;
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestSalary()
        {
            int companyId = 106371; // ABCC
            int userId = SessionScaffolder.GetUserId("ENGR");
            var filters = new Dictionary<string, List<string>>();
            filters.Add("equityHolderInfo.annualSalary", new List<string> { "0" });
            var equityholders = EquityHolderRepository.GetEquityholdersWithSprocNew(userId, companyId, 100, 1, DateTime.Now, filters).Item2;
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestCompSource()
        {
            int companyId = 106371; // ABCC
            int userId = SessionScaffolder.GetUserId("ENGR");
            var filters = new Dictionary<string, List<string>>();
            filters.Add("equityHolderInfo.compensationSource", new List<string> { "United States" });
            var equityholders = EquityHolderRepository.GetEquityholdersWithSprocNew(userId, companyId, 100, 1, DateTime.Now, filters).Item2;
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestCitizenship()
        {
            int companyId = 106371; // ABCC
            int userId = SessionScaffolder.GetUserId("ENGR");
            var filters = new Dictionary<string, List<string>>();
            filters.Add("equityHolderInfo.citizenship", new List<string> { "United States" });
            var equityholders = EquityHolderRepository.GetEquityholdersWithSprocNew(userId, companyId, 100, 1, DateTime.Now, filters).Item2;
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestExerTaxTreatment()
        {
            int companyId = 106371; // ABCC
            int userId = SessionScaffolder.GetUserId("ENGR");
            var filters = new Dictionary<string, List<string>>();
            filters.Add("equityHolderInfo.exerciseTaxTreatment", new List<string> { "Form 1099" });
            var equityholders = EquityHolderRepository.GetEquityholdersWithSprocNew(userId, companyId, 100, 1, DateTime.Now, filters).Item2;
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestExPatTaxStatus()
        {
            int companyId = 106371; // ABCC
            int userId = SessionScaffolder.GetUserId("ENGR");
            var filters = new Dictionary<string, List<string>>();
            filters.Add("equityHolderInfo.expatriateTaxStatus", new List<string> { "Exempt" });
            var equityholders = EquityHolderRepository.GetEquityholdersWithSprocNew(userId, companyId, 100, 1, DateTime.Now, filters).Item2;
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestHomeCountry()
        {
            int companyId = 106371; // ABCC
            int userId = SessionScaffolder.GetUserId("ENGR");
            var filters = new Dictionary<string, List<string>>();
            filters.Add("equityHolderInfo.homeCountry", new List<string> { "United States" });
            var equityholders = EquityHolderRepository.GetEquityholdersWithSprocNew(userId, companyId, 100, 1, DateTime.Now, filters).Item2;
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestHostCountry()
        {
            int companyId = 106371; // ABCC
            int userId = SessionScaffolder.GetUserId("ENGR");
            var filters = new Dictionary<string, List<string>>();
            filters.Add("equityHolderInfo.hostCountry", new List<string> { "United States" });
            var equityholders = EquityHolderRepository.GetEquityholdersWithSprocNew(userId, companyId, 100, 1, DateTime.Now, filters).Item2;
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestRelationship()
        {
            int companyId = 106371; // ABCC
            int userId = SessionScaffolder.GetUserId("ENGR");
            var filters = new Dictionary<string, List<string>>();
            filters.Add("equityHolderCompanyInfo.relationship", new List<string> { "Employee" });
            var equityholders = EquityHolderRepository.GetEquityholdersWithSprocNew(userId, companyId, 100, 1, DateTime.Now, filters).Item2;
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestStatus()
        {
            int companyId = 106371; // ABCC
            int userId = SessionScaffolder.GetUserId("ENGR");
            var filters = new Dictionary<string, List<string>>();
            filters.Add("equityHolderCompanyInfo.status", new List<string> { "Active" });
            var equityholders = EquityHolderRepository.GetEquityholdersWithSprocNew(userId, companyId, 100, 1, DateTime.Now, filters).Item2;
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestTitle()
        {
            int companyId = 106371; // ABCC
            int userId = SessionScaffolder.GetUserId("ENGR");
            var filters = new Dictionary<string, List<string>>();
            filters.Add("equityHolderCompanyInfo.title", new List<string> { "COO" });
            var equityholders = EquityHolderRepository.GetEquityholdersWithSprocNew(userId, companyId, 100, 1, DateTime.Now, filters).Item2;
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestDepartment()
        {
            int companyId = 106371; // ABCC
            int userId = SessionScaffolder.GetUserId("ENGR");
            var filters = new Dictionary<string, List<string>>();
            filters.Add("equityHolderCompanyInfo.department", new List<string> { "123" });
            var equityholders = EquityHolderRepository.GetEquityholdersWithSprocNew(userId, companyId, 100, 1, DateTime.Now, filters).Item2;
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestBranch()
        {
            int companyId = 106371; // ABCC
            int userId = SessionScaffolder.GetUserId("ENGR");
            var filters = new Dictionary<string, List<string>>();
            filters.Add("equityHolderCompanyInfo.branch", new List<string> { "091" });
            var equityholders = EquityHolderRepository.GetEquityholdersWithSprocNew(userId, companyId, 100, 1, DateTime.Now, filters).Item2;
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestSection()
        {
            int companyId = 106371; // ABCC
            int userId = SessionScaffolder.GetUserId("ENGR");
            var filters = new Dictionary<string, List<string>>();
            filters.Add("equityHolderCompanyInfo.section", new List<string> { "12345" });
            var equityholders = EquityHolderRepository.GetEquityholdersWithSprocNew(userId, companyId, 100, 1, DateTime.Now, filters).Item2;
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestSubsidiary()
        {
            int companyId = 106371; // ABCC
            int userId = SessionScaffolder.GetUserId("ENGR");
            var filters = new Dictionary<string, List<string>>();
            filters.Add("equityHolderCompanyInfo.subsidiary", new List<string> { "AGX" });
            var equityholders = EquityHolderRepository.GetEquityholdersWithSprocNew(userId, companyId, 100, 1, DateTime.Now, filters).Item2;
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestTaxEntity()
        {
            int companyId = 106371; // ABCC
            int userId = SessionScaffolder.GetUserId("ENGR");
            var filters = new Dictionary<string, List<string>>();
            filters.Add("equityHolderCompanyInfo.taxEntityCode", new List<string> { "111" });
            var equityholders = EquityHolderRepository.GetEquityholdersWithSprocNew(userId, companyId, 100, 1, DateTime.Now, filters).Item2;
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestExpGroup()
        {
            int companyId = 106371; // ABCC
            int userId = SessionScaffolder.GetUserId("ENGR");
            var filters = new Dictionary<string, List<string>>();
            filters.Add("equityHolderCompanyInfo.experienceGroup", new List<string> { "CCO" });
            var equityholders = EquityHolderRepository.GetEquityholdersWithSprocNew(userId, companyId, 100, 1, DateTime.Now, filters).Item2;
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestHireDate()
        {
            int companyId = 106371; // ABCC
            int userId = SessionScaffolder.GetUserId("ENGR");
            var filters = new Dictionary<string, List<string>>();
            filters.Add("equityHolderCompanyInfo.hireDate", new List<string> { "1/1/2013" });
            var equityholders = EquityHolderRepository.GetEquityholdersWithSprocNew(userId, companyId, 100, 1, DateTime.Now, filters).Item2;
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestTermDate()
        {
            int companyId = 106371; // ABCC
            int userId = SessionScaffolder.GetUserId("ENGR");
            var filters = new Dictionary<string, List<string>>();
            filters.Add("equityHolderCompanyInfo.terminationDate", new List<string> { "1/1/2013" });
            var equityholders = EquityHolderRepository.GetEquityholdersWithSprocNew(userId, companyId, 100, 1, DateTime.Now, filters).Item2;
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestTermType()
        {
            int companyId = 106371; // ABCC
            int userId = SessionScaffolder.GetUserId("ENGR");
            var filters = new Dictionary<string, List<string>>();
            filters.Add("equityHolderCompanyInfo.terminationType", new List<string> { "Voluntary" });
            var equityholders = EquityHolderRepository.GetEquityholdersWithSprocNew(userId, companyId, 100, 1, DateTime.Now, filters).Item2;
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestBlackout()
        {
            int companyId = 106371; // ABCC
            int userId = SessionScaffolder.GetUserId("ENGR");
            var filters = new Dictionary<string, List<string>>();
            filters.Add("equityHolderCompanyInfo.isBlackoutInsider", new List<string> { "Y" });
            var equityholders = EquityHolderRepository.GetEquityholdersWithSprocNew(userId, companyId, 100, 1, DateTime.Now, filters).Item2;
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestS16()
        {
            int companyId = 106371; // ABCC
            int userId = SessionScaffolder.GetUserId("ENGR");
            var filters = new Dictionary<string, List<string>>();
            filters.Add("equityHolderCompanyInfo.isSection16Insider", new List<string> { "Y" });
            var equityholders = EquityHolderRepository.GetEquityholdersWithSprocNew(userId, companyId, 100, 1, DateTime.Now, filters).Item2;
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestOfficer()
        {
            int companyId = 106371; // ABCC
            int userId = SessionScaffolder.GetUserId("ENGR");
            var filters = new Dictionary<string, List<string>>();
            filters.Add("equityHolderCompanyInfo.isOfficer", new List<string> { "Y" });
            var equityholders = EquityHolderRepository.GetEquityholdersWithSprocNew(userId, companyId, 100, 1, DateTime.Now, filters).Item2;
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestNamedExec()
        {
            int companyId = 106371; // ABCC
            int userId = SessionScaffolder.GetUserId("ENGR");
            var filters = new Dictionary<string, List<string>>();
            filters.Add("equityHolderCompanyInfo.isNamedExecutive", new List<string> { "Y" });
            var equityholders = EquityHolderRepository.GetEquityholdersWithSprocNew(userId, companyId, 100, 1, DateTime.Now, filters).Item2;
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTest10Owner()
        {
            int companyId = 106371; // ABCC
            int userId = SessionScaffolder.GetUserId("ENGR");
            var filters = new Dictionary<string, List<string>>();
            filters.Add("equityHolderCompanyInfo.isOver10PercentOwner", new List<string> { "Y" });
            var equityholders = EquityHolderRepository.GetEquityholdersWithSprocNew(userId, companyId, 100, 1, DateTime.Now, filters).Item2;
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestIsDirector()
        {
            int companyId = 106371; // ABCC
            int userId = SessionScaffolder.GetUserId("ENGR");
            var filters = new Dictionary<string, List<string>>();
            filters.Add("equityHolderCompanyInfo.isDirector", new List<string> { "Y" });
            var equityholders = EquityHolderRepository.GetEquityholdersWithSprocNew(userId, companyId, 100, 1, DateTime.Now, filters).Item2;
            Assert.NotEmpty(equityholders);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FilterTestSuspendVest()
        {
            int companyId = 106371; // ABCC
            int userId = SessionScaffolder.GetUserId("ENGR");
            var filters = new Dictionary<string, List<string>>();
            filters.Add("equityHolderCompanyInfo.suspendAwardVestUponTerm", new List<string> { "Y" });
            var equityholders = EquityHolderRepository.GetEquityholdersWithSprocNew(userId, companyId, 100, 1, DateTime.Now, filters).Item2;
            Assert.NotEmpty(equityholders);
        }
    }
}
