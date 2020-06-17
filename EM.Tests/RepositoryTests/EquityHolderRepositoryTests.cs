using System;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.Common;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Equityholders.Enums;
using EM.Entities.Enums;
using EM.Entities.Equityholders;
using EM.Tests.BusinessObjectTests.Equityholders;
using Xunit;
using EM.Entities.Results;
using System.Transactions;

namespace EM.Tests.RepositoryTests
{
    public class EquityHolderRepositoryTests : BaseTest
    {
        private int equityHolderId = 2485865; // hank aaron of abcc
        private int companyId = 106371;
        private int userId = 5231244;

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void ListEquityHoldersTest()
        {
 // ABCC

            var equityHolders = EquityHolderRepository.GetEquityholders(companyId, 100, 1, new DateTime(2016, 3, 21));

            // as of the date specific above, this is how many there should be. this will break if oracle changes
            // since test data here is super brittle, using a range check
            Assert.NotEmpty(equityHolders);

        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void ListTerminatedOnlyFilteredEquityholderTest()
        {
 // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("status", new List<string> { "T" });

            var equityHolders = EquityHolderRepository.GetEquityholders(companyId, 10000, 1, new DateTime(2016, 3, 21), filters);
            Assert.NotEmpty(equityHolders);
            Assert.True(equityHolders.All(x=>x.EquityHolderCompanyInfo.Status == EquityHolderStatus.Terminated));
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void ListActiveOnlyFilteredEquityholderTest()
        {
 // ABCC
            var filters = new Dictionary<string, List<string>>();
            filters.Add("status", new List<string> { "A" });

            var equityHolders = EquityHolderRepository.GetEquityholders(companyId, 10000, 1, new DateTime(2016, 3, 21), filters);
            Assert.NotEmpty(equityHolders);
            Assert.True(equityHolders.All(x => x.EquityHolderCompanyInfo.Status == EquityHolderStatus.Active));
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void ExistsTest()
        {
            int equityHolderId = 2485865; // hank aaron
                                          // ABCC
            var exists = EquityHolderRepository.Exists(equityHolderId, companyId);
            Assert.True(exists);
            equityHolderId = 3425905; //CompanyId: 152943 (QA-TDA BOOMI QA TEST)
            exists = EquityHolderRepository.Exists(equityHolderId, companyId);
            Assert.False(exists);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FindByIdTest()
        {
            int equityHolderId = 2485865; // hank aaron
            //int equityHolderId = 3798512; // hank aaron
 // ABCC
            DateTime asOfDate = new DateTime(2016,11,29);

            var equityHolder = EquityHolderRepository.FindById(equityHolderId, companyId, asOfDate);
            Assert.NotNull(equityHolder);
            Assert.Equal(106371, equityHolder.CompanyId);
            Assert.Equal(2485865, equityHolder.Id);
            Assert.Equal(2380968,equityHolder.UserId);
            Assert.Equal("Hank", equityHolder.FirstName);
            Assert.Equal("H", equityHolder.MiddleName);
            Assert.Equal("Aaron", equityHolder.LastName);
            Assert.Equal("AAhh", equityHolder.EquityHolderCode);
            Assert.Equal("", equityHolder.ReferenceField);
            Assert.Equal("", equityHolder.Comments);
            Assert.Equal(new DateTime(1954,1,27), equityHolder.DateOfBirth);
            Assert.Equal(null, equityHolder.RetirementEligibilityDate);
            Assert.Equal("", equityHolder.OwnerName);
            Assert.Equal("", equityHolder.EmailAddress);
            Assert.Equal(asOfDate, equityHolder.AsOfDate);
            Assert.Equal("CFO", equityHolder.EquityHolderCompanyInfo.Title);
            Assert.Equal(EquityHolderRelationship.Employee, equityHolder.EquityHolderCompanyInfo.Relationship);
            Assert.Equal(EquityHolderStatus.Active, equityHolder.EquityHolderCompanyInfo.Status);
            Assert.Equal("Hank Aaron", equityHolder.EquityHolderCompanyInfo.ExperienceGroup);
            Assert.NotNull(equityHolder.EquityHolderCompanyInfo);
            Assert.Equal(false, equityHolder.EquityHolderCompanyInfo.IsOfficer);
            Assert.Equal(true, equityHolder.EquityHolderCompanyInfo.IsBlackoutInsider);
            Assert.Equal(false, equityHolder.EquityHolderCompanyInfo.IsDirector);
            Assert.Equal(false, equityHolder.EquityHolderCompanyInfo.IsNamedExecutive);
            Assert.Equal(false, equityHolder.EquityHolderCompanyInfo.IsOver10PercentOwner);
            Assert.Equal(true, equityHolder.EquityHolderCompanyInfo.IsSection16Insider);
            Assert.NotNull(equityHolder.EquityHolderCompanyInfo.HireDate);
            Assert.Equal(new DateTime(2007, 10, 15), equityHolder.EquityHolderCompanyInfo.HireDate.Value);

        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FindByUserIdTest()
        {
            int userId = 2380968; // hank aaron
 // ABCC
            DateTime asOfDate = new DateTime(2016, 3, 21);

            var equityHolder = EquityHolderRepository.FindByUserId(userId, companyId, asOfDate);
            Assert.NotNull(equityHolder);
            Assert.Equal(106371, equityHolder.CompanyId);
            Assert.Equal(2485865, equityHolder.Id);
            Assert.Equal(2380968, equityHolder.UserId);
            Assert.Equal("Hank", equityHolder.FirstName);
            Assert.Equal("H", equityHolder.MiddleName);
            Assert.Equal("Aaron", equityHolder.LastName);
            Assert.Equal("AAhh", equityHolder.EquityHolderCode);
            Assert.Equal("", equityHolder.ReferenceField);
            Assert.Equal("", equityHolder.Comments);
            Assert.Equal(new DateTime(1954, 1, 27), equityHolder.DateOfBirth);
            Assert.Equal(null, equityHolder.RetirementEligibilityDate);
            Assert.Equal("", equityHolder.OwnerName);
            Assert.Equal("", equityHolder.EmailAddress);
            Assert.Equal(asOfDate, equityHolder.AsOfDate);
            Assert.Equal("CFO", equityHolder.EquityHolderCompanyInfo.Title);
            Assert.Equal(EquityHolderRelationship.Employee, equityHolder.EquityHolderCompanyInfo.Relationship);
            Assert.Equal(EquityHolderStatus.Active, equityHolder.EquityHolderCompanyInfo.Status);
            Assert.Equal("Hank Aaron", equityHolder.EquityHolderCompanyInfo.ExperienceGroup);
            Assert.NotNull(equityHolder.EquityHolderCompanyInfo);
            Assert.Equal(false, equityHolder.EquityHolderCompanyInfo.IsOfficer);
            Assert.Equal(true, equityHolder.EquityHolderCompanyInfo.IsBlackoutInsider);
            Assert.Equal(false, equityHolder.EquityHolderCompanyInfo.IsDirector);
            Assert.Equal(false, equityHolder.EquityHolderCompanyInfo.IsNamedExecutive);
            Assert.Equal(false, equityHolder.EquityHolderCompanyInfo.IsOver10PercentOwner);
            Assert.Equal(true, equityHolder.EquityHolderCompanyInfo.IsSection16Insider);
            Assert.NotNull(equityHolder.EquityHolderCompanyInfo.HireDate);
            Assert.Equal(new DateTime(2007, 10, 15), equityHolder.EquityHolderCompanyInfo.HireDate.Value);

        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void FindByUserOldAsOfDateTest()
        {
            // hank aaron's title wasn't CFO back in the day. confirm we can get at it. also check s16 insider status change
            int userId = 2380968; // hank aaron
 // ABCC
            DateTime asOfDate = new DateTime(2013, 8, 1);

            var equityHolder = EquityHolderRepository.FindByUserId(userId, companyId, asOfDate);
            Assert.NotNull(equityHolder);
            Assert.Equal(106371, equityHolder.CompanyId);
            Assert.Equal(2485865, equityHolder.Id);
            Assert.Equal(2380968, equityHolder.UserId);
            Assert.Equal(false, equityHolder.EquityHolderCompanyInfo.IsSection16Insider);
            Assert.Equal("Assistant Vice President", equityHolder.EquityHolderCompanyInfo.Title);

        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void EquityHolderListAllLookupsTest()
        {
 // ABCC
            DateTime asOfDate = new DateTime(2016, 3, 21);

            var equityholders = EquityHolderRepository.GetEquityholders(companyId, 500, 1, asOfDate);
            Assert.True(equityholders.Select(x => x.EquityHolderCompanyInfo.Branch).Distinct().ToList().Count > 1);
            Assert.True(equityholders.Select(x => x.EquityHolderCompanyInfo.Department).Distinct().ToList().Count > 1);
            Assert.True(equityholders.Select(x => x.EquityHolderCompanyInfo.ExperienceGroup).Distinct().ToList().Count > 1);
            Assert.True(equityholders.Select(x => x.EquityHolderCompanyInfo.Section).Distinct().ToList().Count > 1);
            Assert.True(equityholders.Select(x => x.EquityHolderCompanyInfo.Subsidiary).Distinct().ToList().Count > 1);
            Assert.True(equityholders.Select(x => x.EquityHolderCompanyInfo.Title).Distinct().ToList().Count > 1);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetEquityHolderOptionsTest()
        {
 // ABCC
            var options = EquityHolderRepository.GetEquityHolderOptions(companyId);
            Assert.NotEmpty(options.AddressDistricts);
            Assert.NotEmpty(options.AddressCountries);
            Assert.NotEmpty(options.AddressStates);
            Assert.NotEmpty(options.Branches);
            Assert.NotEmpty(options.Citizenship);
            Assert.NotEmpty(options.CompensationSources);
            Assert.NotEmpty(options.Departments);
            Assert.NotEmpty(options.ExerciseTaxTreatments);
            Assert.NotEmpty(options.ExpatriateTaxStatuses);
            Assert.NotEmpty(options.ExperienceGroups);
            Assert.NotEmpty(options.HomeCountries);
            Assert.NotEmpty(options.HostCountries);
            Assert.NotEmpty(options.Relationships);
            Assert.NotEmpty(options.Sections);
            Assert.NotEmpty(options.Statuses);
            Assert.NotEmpty(options.Subsidiaries);
            Assert.NotEmpty(options.TaxEntities);
            Assert.NotEmpty(options.TerminationTypes);
            Assert.NotEmpty(options.Titles);

            Assert.Equal(true, options.AddressDistricts.All(x => x.Value.Trim() != ""));
            Assert.Equal(true, options.AddressCountries.All(x => x.Value.Trim() != ""));
            Assert.Equal(true, options.AddressStates.All(x => x.Value.Trim() != ""));
            Assert.Equal(true, options.Branches.All(x => x.Value.Trim() != ""));
            Assert.Equal(true, options.Citizenship.All(x => x.Value.Trim() != ""));
            Assert.Equal(true, options.CompensationSources.All(x => x.Value.Trim() != ""));
            Assert.Equal(true, options.Departments.All(x => x.Value.Trim() != ""));
            Assert.Equal(true, options.ExerciseTaxTreatments.All(x => x.Value.Trim() != ""));
            Assert.Equal(true, options.ExperienceGroups.All(x => x.Value.Trim() != ""));
            Assert.Equal(true, options.HomeCountries.All(x => x.Value.Trim() != ""));
            Assert.Equal(true, options.HostCountries.All(x => x.Value.Trim() != ""));
            Assert.Equal(true, options.Relationships.All(x => x.Value.Trim() != ""));
            Assert.Equal(true, options.Sections.All(x => x.Value.Trim() != ""));
            Assert.Equal(true, options.Statuses.All(x => x.Value.Trim() != ""));
            Assert.Equal(true, options.Subsidiaries.All(x => x.Value.Trim() != ""));
            Assert.Equal(true, options.TerminationTypes.All(x => x.Value.Trim() != ""));
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetCompensationSourcesHistoryTest()
        {
            try
            {

                StageEntityDetails(equityHolderId, companyId);

                var items = EquityHolderRepository.GetCompensationSourcesHistory(equityHolderId, companyId);
                Assert.NotEmpty(items);
                Assert.Equal(true, items.Any(x => x.Identifier == "AUS"));
                Assert.Equal(true, items.Any(x => x.Identifier == "FIN"));
                Assert.Equal(true, items.Any(x => x.Identifier == "IND"));
                Assert.Equal(4,items.Count);
            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetCitizenshipHistoryTest()
        {

            try
            {
                StageEntityDetails(equityHolderId, companyId);

                var items = EquityHolderRepository.GetCitizenshipHistory(equityHolderId, companyId);
                Assert.NotEmpty(items);
                Assert.Equal(true, items.Any(x => x.Identifier == "AUS"));
                Assert.Equal(true, items.Any(x => x.Identifier == "FIN"));
                Assert.Equal(true, items.Any(x => x.Identifier == "IND"));
                Assert.Equal(4, items.Count);
            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetExerciseTaxTreatmentHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);

                var items = EquityHolderRepository.GetExerciseTaxTreatmentHistory(equityHolderId, companyId);
                Assert.NotEmpty(items);
                Assert.Equal(true, items.Any(x => x.Identifier == "Pay With Exercise"));
                Assert.Equal(true, items.Any(x => x.Identifier == ""));
            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetHomeCountryHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);

                var items = EquityHolderRepository.GetHomeCountryHistory(equityHolderId, companyId);
                Assert.NotEmpty(items);
                Assert.Equal(true, items.Any(x => x.Identifier == "AUS"));
                Assert.Equal(true, items.Any(x => x.Identifier == "FIN"));
                Assert.Equal(4, items.Count);
            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetHostCountryHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);

                var items = EquityHolderRepository.GetHostCountryHistory(equityHolderId, companyId);
                Assert.NotEmpty(items);
                Assert.Equal(true, items.Any(x => x.Identifier == "AUS"));
                Assert.Equal(true, items.Any(x => x.Identifier == "FIN"));
                Assert.Equal(4, items.Count);
            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetExpatriateTaxStatusHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);

                var items = EquityHolderRepository.GetExpatriateTaxStatusHistory(equityHolderId, companyId);
                Assert.NotEmpty(items);
                Assert.Equal(true, items.Any(x => x.Identifier == "Domestic"));
                Assert.Equal(true, items.Any(x => x.Identifier == "Exempt"));
                Assert.Equal(true, items.Any(x => x.Identifier == "Non-Exempt"));
                Assert.Equal(4, items.Count);
            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetRelationshipHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);

                var items = EquityHolderRepository.GetRelationshipHistory(equityHolderId, companyId);
                Assert.NotEmpty(items);
                Assert.Equal(3, items.Count(x => x.Identifier == "E"));
                Assert.Equal(2, items.Count(x => x.Identifier == "N"));
                Assert.Equal(5, items.Count);
            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetHireDateHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);

                var items = EquityHolderRepository.GetHireDateHistory(equityHolderId, companyId);
                Assert.NotEmpty(items);
                Assert.Equal(2, items.Count(x => x.Identifier == "A"));
                Assert.Equal(0, items.Count(x => x.Identifier == "T"));
                Assert.Equal(2, items.Count);
            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetTerminationDateHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);

                var items = EquityHolderRepository.GetTerminationDateHistory(equityHolderId, companyId);
                Assert.NotEmpty(items);
                Assert.Equal(1, items.Count(x => x.Identifier == "T"));
                Assert.Equal(0, items.Count(x => x.Identifier == "A"));
                Assert.Equal(1, items.Count);
            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetTerminationTypeHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);

                var items = EquityHolderRepository.GetTerminationTypeHistory(equityHolderId, companyId);
                Assert.NotEmpty(items);
                Assert.Equal(1, items.Count(x => x.Identifier == "5"));
                Assert.Equal(1, items.Count(x => x.Value == "Termination Due to Disability"));
                Assert.Equal(1, items.Count);
            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetStatusHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);

                var items = EquityHolderRepository.GetStatusHistory(equityHolderId, companyId);
                Assert.NotEmpty(items);
                Assert.Equal(1, items.Count(x => x.Identifier == "T"));
                Assert.Equal(2, items.Count(x => x.Identifier == "A"));
                Assert.Equal(1, items.Count(x => x.Identifier == "L"));
                Assert.Equal(4, items.Count);
            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetBlackoutInsiderHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);

                var items = EquityHolderRepository.GetBlackoutInsiderHistory(equityHolderId, companyId);
                Assert.NotEmpty(items);
                Assert.Equal(true, items.Count(x => x.Identifier == "Y") > 0);
                Assert.Equal(true, items.Count(x => x.Identifier == "N") > 0);
            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetOfficerHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);

                var items = EquityHolderRepository.GetOfficerHistory(equityHolderId, companyId);
                Assert.NotEmpty(items);
                Assert.Equal(1, items.Count(x => x.Identifier == "Y"));
                Assert.Equal(2, items.Count(x => x.Identifier == "N"));
                Assert.Equal(3, items.Count);
            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetSection16HistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);

                var items = EquityHolderRepository.GetSection16History(equityHolderId, companyId);
                Assert.NotEmpty(items);
                Assert.Equal(true, items.Count(x => x.Identifier == "Y") >= 1);
                Assert.Equal(true, items.Count(x => x.Identifier == "N") >= 1);
            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetNamedExecutiveHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);

                var items = EquityHolderRepository.GetNamedExecutiveHistory(equityHolderId, companyId);
                Assert.NotEmpty(items);
                Assert.Equal(1, items.Count(x => x.Identifier == "Y"));
                Assert.Equal(2, items.Count(x => x.Identifier == "N"));
                Assert.Equal(3, items.Count);
            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetOver10OwnerHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);

                var items = EquityHolderRepository.GetOver10OwnerHistory(equityHolderId, companyId);
                Assert.NotEmpty(items);
                Assert.Equal(1, items.Count(x => x.Value == "true"));
                Assert.Equal(2, items.Count(x => x.Value == "false"));
                Assert.Equal(3, items.Count);
            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetDirectorHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);

                var items = EquityHolderRepository.GetDirectorHistory(equityHolderId, companyId);
                Assert.NotEmpty(items);
                Assert.Equal(1, items.Count(x => x.Identifier == "Y"));
                Assert.Equal(2, items.Count(x => x.Identifier == "N"));
                Assert.Equal(3, items.Count);
            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetTitleHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);

                var items = EquityHolderRepository.GetTitleHistory(equityHolderId, companyId);
                Assert.NotEmpty(items);
                Assert.Equal(true, items.Count(x => x.Identifier == "73612") > 0);
                Assert.Equal(true, items.Count(x => x.Identifier == "73611") > 0);
                Assert.Equal(true, items.Count(x => x.Identifier == "67643") > 0);                
            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetDepartmentHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);

                var items = EquityHolderRepository.GetDepartmentHistory(equityHolderId, companyId);
                Assert.NotEmpty(items);
                Assert.Equal(1, items.Count(x => x.Identifier == "221178"));
                Assert.Equal(1, items.Count);
            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetBranchHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);

                var items = EquityHolderRepository.GetBranchHistory(equityHolderId, companyId);
                Assert.NotEmpty(items);
                Assert.Equal(1, items.Count(x => x.Identifier == "301813"));
                Assert.Equal(1, items.Count);
            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetSectionHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);

                var items = EquityHolderRepository.GetSectionHistory(equityHolderId, companyId);
                Assert.NotEmpty(items);
                Assert.Equal(1, items.Count(x => x.Identifier == "73623"));
                Assert.Equal(1, items.Count);
            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetSubsidiaryHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);

                var items = EquityHolderRepository.GetSubsidiaryHistory(equityHolderId, companyId);
                Assert.NotEmpty(items);
                Assert.Equal(1, items.Count(x => x.Identifier == "449092"));
                Assert.Equal(1, items.Count);
            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetAnnualSalaryHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);

                var items = EquityHolderRepository.GetAnnualSalaryHistory(equityHolderId, companyId);
                Assert.NotEmpty(items);
                Assert.Equal(true, items.Any(x => x.Identifier == "0"));
                Assert.Equal(true, items.Any(x => x.Identifier == "5000"));
                Assert.Equal(true, items.Any(x => x.Identifier == "10000"));
                Assert.Equal(true, items.Any(x => x.Identifier == "999"));
                Assert.Equal(4, items.Count);
            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetTaxEntityCodeHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);

                var items = EquityHolderRepository.GetTaxEntityCodeHistory(equityHolderId, companyId);
                Assert.NotEmpty(items);
                Assert.Equal(true, items[0].Identifier == "ABC");
                Assert.Equal(true, items[0].Value == "Parent Corporation");
                Assert.Equal(1, items.Count);
            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetExperienceGroupHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);

                var items = EquityHolderRepository.GetExperienceGroupHistory(equityHolderId, companyId);
                Assert.NotEmpty(items);
                Assert.Equal(1, items.Count(x => x.Identifier == "818065"));
                Assert.Equal(2, items.Count);
            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetResidenceAddressHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);

                var items = EquityHolderRepository.GetResidenceAddressHistory(equityHolderId, companyId);
                Assert.NotEmpty(items);
                Assert.Equal(1, items.Count(x => x.AddressLine1 == "some line"));
                Assert.Equal(1, items.Count(x => x.AddressLine1 == "some line 2"));
                Assert.Equal(3, items.Count);
            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetBusinessAddressHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);

                var items = EquityHolderRepository.GetBusinessAddressHistory(equityHolderId, companyId);
                Assert.NotEmpty(items);
                Assert.Equal(1, items.Count(x => x.AddressLine1 == "some line B"));
                Assert.Equal(1, items.Count(x => x.AddressLine1 == "some line B2"));
                Assert.Equal(2, items.Count);
            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateCompensationSourceHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);
                var asOfDate = new DateTime(2020, 2, 1);
                //var newIdentifier = "India";
                int expectedLookup = 68082;
                int userId = SessionScaffolder.GetUserId("ENGR");

                var result = EquityHolderRepository.UpdateCompensationSourceHistory(equityHolderId, companyId, asOfDate, expectedLookup, userId);

                Assert.Equal(true,result.Successful);

                var entity = Database.EMS_EQUITYHOLDER_DATA.FirstOrDefault(x=>x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate);
                Assert.NotNull(entity);
                Assert.Equal(expectedLookup,entity.COMPENSATIONSOURCECOUNTRYCODE);
                
            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateCitizenshipHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);
                var asOfDate = new DateTime(2020, 2, 1);
                //var newIdentifier = "India";
                int expectedLookup = 68082;
                int userId = SessionScaffolder.GetUserId("ENGR");

                var result = EquityHolderRepository.UpdateCitizenshipHistory(equityHolderId, companyId, asOfDate, expectedLookup, userId);

                Assert.Equal(true, result.Successful);

                var entity = Database.EMS_EQUITYHOLDER_DATA.FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate);
                Assert.NotNull(entity);
                Assert.Equal(expectedLookup, entity.CITIZENSHIPCOUNTRYCODE);

            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateExerciseTaxTreatmentHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);
                var asOfDate = new DateTime(2020, 2, 1);
                //var newIdentifier = "";
                int userId = SessionScaffolder.GetUserId("ENGR");

                var result = EquityHolderRepository.UpdateExerciseTaxTreatmentHistory(equityHolderId, companyId, asOfDate, 0, userId);

                Assert.Equal(true, result.Successful);

                var entity = Database.EMS_EQUITYHOLDER_DATA.FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate);
                Assert.NotNull(entity);
                Assert.Null(entity.EXERCISETAXTREATMENTLOOKUPID);

            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateHomeCountryHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);
                var asOfDate = new DateTime(2020, 2, 1);
                //var newIdentifier = "India";
                int expectedLookup = 68082;
                int userId = SessionScaffolder.GetUserId("ENGR");

                var result = EquityHolderRepository.UpdateHomeCountryHistory(equityHolderId, companyId, asOfDate, expectedLookup, userId);

                Assert.Equal(true, result.Successful);

                var entity = Database.EMS_EQUITYHOLDER_DATA.FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate);
                Assert.NotNull(entity);
                Assert.Equal(expectedLookup, entity.HOMECOUNTRYLOOKUPID);

            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateHostCountryHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);
                var asOfDate = new DateTime(2020, 2, 1);
                //var newIdentifier = "India";
                int expectedLookup = 68082;
                int userId = SessionScaffolder.GetUserId("ENGR");

                var result = EquityHolderRepository.UpdateHostCountryHistory(equityHolderId, companyId, asOfDate, expectedLookup, userId);

                Assert.Equal(true, result.Successful);

                var entity = Database.EMS_EQUITYHOLDER_DATA.FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate);
                Assert.NotNull(entity);
                Assert.Equal(expectedLookup, entity.HOSTCOUNTRYLOOKUPID);

            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateExpatriateTaxStatusHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);
                var asOfDate = new DateTime(2020, 2, 1);
                //var newIdentifier = "Exempt";
                int expectedLookup = 501; // exempt
                int userId = SessionScaffolder.GetUserId("ENGR");

                var result = EquityHolderRepository.UpdateExpatriateTaxStatusHistory(equityHolderId, companyId, asOfDate, expectedLookup, userId);

                Assert.Equal(true, result.Successful);

                var entity = Database.EMS_EQUITYHOLDER_DATA.FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate);
                Assert.NotNull(entity);
                Assert.Equal(expectedLookup, entity.EXPATRIATETAXSTATUSLOOKUPID);

            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateRelationshipHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);
                var asOfDate = new DateTime(2020, 2, 1);
                var newIdentifier = EquityHolderRelationship.NonEmployee;
                var expectedLookup = "N";
                int userId = SessionScaffolder.GetUserId("ENGR");

                var result = EquityHolderRepository.UpdateRelationshipHistory(equityHolderId, companyId, asOfDate, newIdentifier, userId);

                Assert.Equal(true, result.Successful);

                var entity = Database.EMS_EQUITYHOLDER_DATA.FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate);
                Assert.NotNull(entity);
                Assert.Equal(expectedLookup, entity.RELATIONSHIPTOCOMPANYCODE);

            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateHireDateHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);
                var asOfDate = new DateTime(2020, 2, 1);
                var expectedLookup = "A";
                int userId = SessionScaffolder.GetUserId("ENGR");

                var result = EquityHolderRepository.UpdateHireDateHistory(equityHolderId, companyId, asOfDate, userId);

                Assert.Equal(true, result.Successful);

                var entity = Database.EMS_EQUITYHOLDER_DATA.FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate);
                Assert.NotNull(entity);
                Assert.Equal(expectedLookup, entity.STATUSCODE);

            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateTerminationDateHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);
                var asOfDate = new DateTime(2020, 1, 27);
                var expectedLookup = "T";
                int userId = SessionScaffolder.GetUserId("ENGR");

                var result = EquityHolderRepository.UpdateTerminationDateHistory(equityHolderId, companyId, asOfDate, userId);

                Assert.Equal(true, result.Successful);

                var entity =
                    Database.EMS_EQUITYHOLDER_DATA.FirstOrDefault(
                        x =>
                            x.EQUITYHOLDERID == equityHolderId &&
                            x.ASOFDATE ==
                            Database.EMS_EQUITYHOLDER_DATA.Where(y => y.ASOFDATE <= asOfDate && y.EQUITYHOLDERID == equityHolderId && y.EMS_EQUITYHOLDER.COMPANYID == companyId).Max(y => y.ASOFDATE));
                Assert.NotNull(entity);
                Assert.Equal(expectedLookup, entity.STATUSCODE);
                Assert.Equal(asOfDate,entity.ASOFDATE);

            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateTerminationTypeHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);
                var asOfDate = new DateTime(2020, 2, 1);
                var newIdentifier = "3"; // involuntary
                var expectedLookup = 3;
                int userId = SessionScaffolder.GetUserId("ENGR");

                var result = EquityHolderRepository.UpdateTerminationTypeHistory(equityHolderId, companyId, asOfDate, newIdentifier, userId);

                Assert.Equal(true, result.Successful);

                var entity = Database.EMS_EQUITYHOLDER_DATA.FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate);
                Assert.NotNull(entity);
                Assert.Equal(expectedLookup, entity.TERMINATIONTYPELOOKUPID);

            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateStatusHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);
                var asOfDate = new DateTime(2020, 2, 1);
                var newIdentifier = EquityHolderStatus.Transferred;
                var expectedLookup = "R";
                int userId = SessionScaffolder.GetUserId("ENGR");

                var result = EquityHolderRepository.UpdateStatusHistory(equityHolderId, companyId, asOfDate, newIdentifier, userId);

                Assert.Equal(true, result.Successful);

                var entity = Database.EMS_EQUITYHOLDER_DATA.FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate);
                Assert.NotNull(entity);
                Assert.Equal(expectedLookup, entity.STATUSCODE);

            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateStatusHistoryChangeDateForwardTest()
        {
            using (TransactionScope scope = new TransactionScope())
            {
                var equityHolder = EquityHolderRepository.FindById(equityHolderId, companyId, DateTime.Now);
                var origAsOfDate = equityHolder.EquityHolderCompanyInfo.HireDate;
                var status = equityHolder.EquityHolderCompanyInfo.Status;
                var newAsOfDate = origAsOfDate.HasValue ? origAsOfDate.Value.AddDays(1) : new DateTime(1900, 1, 1);

                if (newAsOfDate != new DateTime(1900, 1, 1))
                {
                    var result =
                        EquityHolderRepository.UpdateStatusHistory(equityHolderId, companyId, newAsOfDate, status, userId);

                    Assert.True(result.Successful);
                }
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateBlackoutInsiderHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);
                var asOfDate = new DateTime(2020, 4, 15);
                var newIdentifier = true;
                var expectedLookup = "Y";
                int userId = SessionScaffolder.GetUserId("ENGR");

                var result = EquityHolderRepository.UpdateBlackoutInsiderHistory(equityHolderId, companyId, asOfDate, newIdentifier, userId);

                Assert.Equal(true, result.Successful);

                var entity = Database.EMS_EQUITYHOLDER_DATA.FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate);
                Assert.NotNull(entity);
                Assert.Equal(expectedLookup, entity.INSIDER);

            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateOfficerHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);
                var asOfDate = new DateTime(2020, 4, 15);
                var newIdentifier = true;
                var expectedLookup = "Y";
                int userId = SessionScaffolder.GetUserId("ENGR");

                var result = EquityHolderRepository.UpdateOfficerHistory(equityHolderId, companyId, asOfDate, newIdentifier, userId);

                Assert.Equal(true, result.Successful);

                var entity = Database.EMS_EQUITYHOLDER_DATA.FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate);
                Assert.NotNull(entity);
                Assert.Equal(expectedLookup, entity.OFFICERFLAG);

            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateSection16HistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);
                var asOfDate = new DateTime(2020, 4, 15);
                var newIdentifier = true;
                var expectedLookup = "Y";
                int userId = SessionScaffolder.GetUserId("ENGR");

                var result = EquityHolderRepository.UpdateSection16History(equityHolderId, companyId, asOfDate, newIdentifier, userId);

                Assert.Equal(true, result.Successful);

                var entity = Database.EMS_EQUITYHOLDER_DATA.FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate);
                Assert.NotNull(entity);
                Assert.Equal(expectedLookup, entity.SECTION16INSIDER);

            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateNamedExecutiveHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);
                var asOfDate = new DateTime(2020, 4, 15);
                var newIdentifier = true;
                var expectedLookup = "Y";
                int userId = SessionScaffolder.GetUserId("ENGR");

                var result = EquityHolderRepository.UpdateNamedExecutiveHistory(equityHolderId, companyId, asOfDate, newIdentifier, userId);

                Assert.Equal(true, result.Successful);

                var entity = Database.EMS_EQUITYHOLDER_DATA.FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate);
                Assert.NotNull(entity);
                Assert.Equal(expectedLookup, entity.NAMEDEXECUTIVE);

            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateOver10OwnerHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);
                var asOfDate = new DateTime(2020, 4, 15);
                var newIdentifier = true;
                var expectedLookup = 10.5m;
                int userId = SessionScaffolder.GetUserId("ENGR");

                var result = EquityHolderRepository.UpdateOver10OwnerHistory(equityHolderId, companyId, asOfDate, newIdentifier, userId);

                Assert.Equal(true, result.Successful);

                var entity = Database.EMS_EQUITYHOLDER_DATA.FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate);
                Assert.NotNull(entity);
                Assert.Equal(expectedLookup, entity.OWNERSHIPPERCENT);

            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateDirectorHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);
                var asOfDate = new DateTime(2020, 4, 15);
                var newIdentifier = true;
                var expectedLookup = "Y";
                int userId = SessionScaffolder.GetUserId("ENGR");

                var result = EquityHolderRepository.UpdateDirectorHistory(equityHolderId, companyId, asOfDate, newIdentifier, userId);

                Assert.Equal(true, result.Successful);

                var entity = Database.EMS_EQUITYHOLDER_DATA.FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate);
                Assert.NotNull(entity);
                Assert.Equal(expectedLookup, entity.DIRECTOR);

            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateTitleHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);
                var asOfDate = new DateTime(2020, 2, 1);
                var newIdentifier = "67681"; // ceo
                var expectedLookup = 67681;
                int userId = SessionScaffolder.GetUserId("ENGR");

                var result = EquityHolderRepository.UpdateTitleHistory(equityHolderId, companyId, asOfDate, newIdentifier, userId);

                Assert.Equal(true, result.Successful);

                var entity =
                    Database.EMS_EQUITYHOLDER_LOOKUP_CATEG.FirstOrDefault(
                        x =>
                            x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate &&
                            x.LOOKUPCATEGORYID == (int) LookupCategory.JobTitle);
                Assert.NotNull(entity);
                Assert.Equal(expectedLookup, entity.LOOKUPID);

            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateDepartmentHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);
                var asOfDate = new DateTime(2020, 2, 1);
                var newIdentifier = "67665"; // data conversion
                var expectedLookup = 67665;
                int userId = SessionScaffolder.GetUserId("ENGR");

                var result = EquityHolderRepository.UpdateDepartmentHistory(equityHolderId, companyId, asOfDate, newIdentifier, userId);

                Assert.Equal(true, result.Successful);

                var entity =
                    Database.EMS_EQUITYHOLDER_LOOKUP_CATEG.FirstOrDefault(
                        x =>
                            x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate &&
                            x.LOOKUPCATEGORYID == (int)LookupCategory.Department);
                Assert.NotNull(entity);
                Assert.Equal(expectedLookup, entity.LOOKUPID);

            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateBranchHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);
                var asOfDate = new DateTime(2020, 2, 1);
                var newIdentifier = "730348"; // phx
                var expectedLookup = 730348;
                int userId = SessionScaffolder.GetUserId("ENGR");

                var result = EquityHolderRepository.UpdateBranchHistory(equityHolderId, companyId, asOfDate, newIdentifier, userId);

                Assert.Equal(true, result.Successful);

                var entity =
                    Database.EMS_EQUITYHOLDER_LOOKUP_CATEG.FirstOrDefault(
                        x =>
                            x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate &&
                            x.LOOKUPCATEGORYID == (int)LookupCategory.Branch);
                Assert.NotNull(entity);
                Assert.Equal(expectedLookup, entity.LOOKUPID);

            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateSectionHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);
                var asOfDate = new DateTime(2020, 2, 1);
                var newIdentifier = "73629"; // liability accting
                var expectedLookup = 73629;
                int userId = SessionScaffolder.GetUserId("ENGR");

                var result = EquityHolderRepository.UpdateSectionHistory(equityHolderId, companyId, asOfDate, newIdentifier, userId);

                Assert.Equal(true, result.Successful);

                var entity =
                    Database.EMS_EQUITYHOLDER_LOOKUP_CATEG.FirstOrDefault(
                        x =>
                            x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate &&
                            x.LOOKUPCATEGORYID == (int)LookupCategory.Section);
                Assert.NotNull(entity);
                Assert.Equal(expectedLookup, entity.LOOKUPID);

            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateSubsidiaryHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);
                var asOfDate = new DateTime(2020, 2, 1);
                var newIdentifier = "751940"; // accting training
                var expectedLookup = 751940;
                int userId = SessionScaffolder.GetUserId("ENGR");

                var result = EquityHolderRepository.UpdateSubsidiaryHistory(equityHolderId, companyId, asOfDate, newIdentifier, userId);

                Assert.Equal(true, result.Successful);

                var entity =
                    Database.EMS_EQUITYHOLDER_LOOKUP_CATEG.FirstOrDefault(
                        x =>
                            x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate &&
                            x.LOOKUPCATEGORYID == (int)LookupCategory.SubsidiaryCode);
                Assert.NotNull(entity);
                Assert.Equal(expectedLookup, entity.LOOKUPID);

            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateAnnualSalaryHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);
                var asOfDate = new DateTime(2020, 2, 1);
                var newIdentifier = 123456789;
                var expectedLookup = 123456789;
                int userId = SessionScaffolder.GetUserId("ENGR");

                var result = EquityHolderRepository.UpdateAnnualSalaryHistory(equityHolderId, companyId, asOfDate, newIdentifier, userId);

                Assert.Equal(true, result.Successful);

                var entity = Database.EMS_EQUITYHOLDER_DATA.FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate);
                Assert.NotNull(entity);
                Assert.Equal(expectedLookup, entity.ANNUALSALARY);

            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateTaxEntityCodeHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);
                var asOfDate = new DateTime(2020, 2, 1);
                //var newIdentifier = "Forty %"; // 40%
                var expectedLookup = 46584;
                int userId = SessionScaffolder.GetUserId("ENGR");

                var result = EquityHolderRepository.UpdateTaxEntityCodeHistory(equityHolderId, companyId, asOfDate, expectedLookup, userId);

                Assert.Equal(true, result.Successful);

                var entity = Database.EMS_EQUITYHOLDER_TAX_ENTITIES.FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate);
                Assert.NotNull(entity);
                Assert.Equal(expectedLookup, entity.TAXENTITYID);

            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateExperienceGroupHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);
                var asOfDate = new DateTime(2020, 2, 1);
                var newIdentifier = "646242"; // cce
                var expectedLookup = 646242;
                int userId = SessionScaffolder.GetUserId("ENGR");

                var result = EquityHolderRepository.UpdateExperienceGroupHistory(equityHolderId, companyId, asOfDate, newIdentifier, userId);

                Assert.Equal(true, result.Successful);

                var entity =
                    Database.EMS_EQUITYHOLDER_LOOKUP_CATEG.FirstOrDefault(
                        x =>
                            x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate &&
                            x.LOOKUPCATEGORYID == (int)LookupCategory.ExperienceGroup);
                Assert.NotNull(entity);
                Assert.Equal(expectedLookup, entity.LOOKUPID);

            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateResidenceAddressHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);
                var asOfDate = new DateTime(2020, 2, 1);
                var address = new Address();
                int userId = SessionScaffolder.GetUserId("ENGR");
                address.AsOfDate = asOfDate;
                address.AddressLine1 = "123 bazbar ave";
                address.City = "foo";
                address.State = "New Mexico";
                address.Phone = "foophone";
                address.AddressType = AddressType.Residential;

                var result = EquityHolderRepository.UpdateResidenceAddressHistory(equityHolderId, companyId, address, userId);

                Assert.Equal(true, result.Successful);

                var entity =
                    Database.EMS_EQUITYHOLDER_LOCATIONS.FirstOrDefault(
                        x =>
                            x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate &&
                            x.LOCATIONTYPECODE == "R");
                Assert.NotNull(entity);
                Assert.Equal("R", entity.LOCATIONTYPECODE);
                Assert.Equal("123 bazbar ave", entity.ADDRESSLINE1);
                Assert.Equal("foo", entity.CITY);
                Assert.Equal("NM", entity.STATEORPROVINCECODE);
                Assert.Equal("foophone", entity.HOMEPHONE);

            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateBusinessAddressHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);
                var asOfDate = new DateTime(2020, 2, 1);
                var address = new Address();
                int userId = SessionScaffolder.GetUserId("ENGR");
                address.AsOfDate = asOfDate;
                address.AddressLine1 = "123 bazbar ave";
                address.City = "foo";
                address.State = "New Mexico";
                address.Phone = "foophone";
                address.AddressType = AddressType.Work;

                var result = EquityHolderRepository.UpdateBusinessAddressHistory(equityHolderId, companyId, address, userId);

                Assert.Equal(true, result.Successful);

                var entity =
                    Database.EMS_EQUITYHOLDER_LOCATIONS.FirstOrDefault(
                        x =>
                            x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate &&
                            x.LOCATIONTYPECODE == "W");
                Assert.NotNull(entity);
                Assert.Equal("W", entity.LOCATIONTYPECODE);
                Assert.Equal("123 bazbar ave", entity.ADDRESSLINE1);
                Assert.Equal("foo", entity.CITY);
                Assert.Equal("NM", entity.STATEORPROVINCECODE);
                Assert.Equal("foophone", entity.OFFICEPHONE);

            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeleteCompensationSourceHistoryTest()
        {
            try
            {
                int userId = SessionScaffolder.GetUserId("ENGR");
                StageEntityDetails(equityHolderId, companyId);
                var asOfDate = new DateTime(2020, 3, 5);
                var originalEntity = Database.EMS_EQUITYHOLDER_DATA.AsNoTracking().FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate);
                Assert.NotNull(originalEntity);

                var result = EquityHolderRepository.DeleteCompensationSourceHistory(equityHolderId, companyId, asOfDate, userId);

                Assert.Equal(true, result.Successful);

                var entity = Database.EMS_EQUITYHOLDER_DATA.AsNoTracking().FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate);
                Assert.NotNull(entity);
                Assert.Null(entity.COMPENSATIONSOURCECOUNTRYCODE);
                Assert.NotEqual(originalEntity.COMPENSATIONSOURCECOUNTRYCODE,entity.COMPENSATIONSOURCECOUNTRYCODE);

            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeleteCitizenshipHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);
                var asOfDate = new DateTime(2020, 3, 5);
                var originalEntity = Database.EMS_EQUITYHOLDER_DATA.AsNoTracking().FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate);
                Assert.NotNull(originalEntity);

                var result = EquityHolderRepository.DeleteCitizenshipHistory(equityHolderId, companyId, asOfDate);

                Assert.Equal(true, result.Successful);

                var entity = Database.EMS_EQUITYHOLDER_DATA.AsNoTracking().FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate);
                Assert.NotNull(entity);
                Assert.Null(entity.CITIZENSHIPCOUNTRYCODE);
                Assert.NotEqual(originalEntity.CITIZENSHIPCOUNTRYCODE, entity.CITIZENSHIPCOUNTRYCODE);

            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeleteExerciseTaxTreatmentHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);
                var asOfDate = new DateTime(2020, 2, 1);
                var originalEntity = Database.EMS_EQUITYHOLDER_DATA.AsNoTracking().FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate);
                Assert.NotNull(originalEntity);

                var result = EquityHolderRepository.DeleteExerciseTaxTreatmentHistory(equityHolderId, companyId, asOfDate);

                Assert.Equal(true, result.Successful);

                var entity = Database.EMS_EQUITYHOLDER_DATA.AsNoTracking().FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate);
                Assert.NotNull(entity);
                Assert.Null(entity.EXERCISETAXTREATMENTLOOKUPID);
                Assert.NotEqual(originalEntity.EXERCISETAXTREATMENTLOOKUPID, entity.EXERCISETAXTREATMENTLOOKUPID);

            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeleteHomeCountryHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);
                var asOfDate = new DateTime(2020, 3, 5);
                var originalEntity = Database.EMS_EQUITYHOLDER_DATA.AsNoTracking().FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate);
                Assert.NotNull(originalEntity);

                var result = EquityHolderRepository.DeleteHomeCountryHistory(equityHolderId, companyId, asOfDate);

                Assert.Equal(true, result.Successful);

                var entity = Database.EMS_EQUITYHOLDER_DATA.AsNoTracking().FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate);
                Assert.NotNull(entity);
                Assert.Null(entity.HOMECOUNTRYLOOKUPID);
                Assert.NotEqual(originalEntity.HOMECOUNTRYLOOKUPID, entity.HOMECOUNTRYLOOKUPID);

            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeleteHostCountryHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);
                var asOfDate = new DateTime(2020, 3, 5);
                var originalEntity = Database.EMS_EQUITYHOLDER_DATA.AsNoTracking().FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate);
                Assert.NotNull(originalEntity);

                var result = EquityHolderRepository.DeleteHostCountryHistory(equityHolderId, companyId, asOfDate);

                Assert.Equal(true, result.Successful);

                var entity = Database.EMS_EQUITYHOLDER_DATA.AsNoTracking().FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate);
                Assert.NotNull(entity);
                Assert.Null(entity.HOSTCOUNTRYLOOKUPID);
                Assert.NotEqual(originalEntity.HOSTCOUNTRYLOOKUPID, entity.HOSTCOUNTRYLOOKUPID);

            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeleteExpatriateTaxStatusHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);
                var asOfDate = new DateTime(2020, 3, 5);
                var originalEntity = Database.EMS_EQUITYHOLDER_DATA.AsNoTracking().FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate);
                Assert.NotNull(originalEntity);

                var result = EquityHolderRepository.DeleteExpatriateTaxStatusHistory(equityHolderId, companyId, asOfDate);

                Assert.Equal(true, result.Successful);

                var entity = Database.EMS_EQUITYHOLDER_DATA.AsNoTracking().FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate);
                Assert.NotNull(entity);
                Assert.Null(entity.EXPATRIATETAXSTATUSLOOKUPID);
                Assert.NotEqual(originalEntity.EXPATRIATETAXSTATUSLOOKUPID, entity.EXPATRIATETAXSTATUSLOOKUPID);

            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeleteRelationshipHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);
                var asOfDate = new DateTime(2020, 3, 5);
                var originalEntity = Database.EMS_EQUITYHOLDER_DATA.AsNoTracking().FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate);
                Assert.NotNull(originalEntity);

                var result = EquityHolderRepository.DeleteRelationshipHistory(equityHolderId, companyId, asOfDate);

                Assert.Equal(true, result.Successful);

                var entity = Database.EMS_EQUITYHOLDER_DATA.AsNoTracking().FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate);
                Assert.NotNull(entity);
                Assert.Equal("E",entity.RELATIONSHIPTOCOMPANYCODE);
                Assert.NotEqual(originalEntity.RELATIONSHIPTOCOMPANYCODE, entity.RELATIONSHIPTOCOMPANYCODE);

            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeleteHireDateHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);
                var asOfDate = new DateTime(2020, 4, 15);
                var originalEntity = Database.EMS_EQUITYHOLDER_DATA.AsNoTracking().FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate);
                Assert.NotNull(originalEntity);

                var result = EquityHolderRepository.DeleteHireDateHistory(equityHolderId, companyId, asOfDate);

                Assert.Equal(true, result.Successful);

                var entity = Database.EMS_EQUITYHOLDER_DATA.AsNoTracking().FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate);
                Assert.NotNull(entity);
                Assert.Equal("T", entity.STATUSCODE);
                Assert.NotEqual(originalEntity.STATUSCODE, entity.STATUSCODE);

            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeleteTerminationDateHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);
                var asOfDate = new DateTime(2020, 3, 5);
                var originalEntity = Database.EMS_EQUITYHOLDER_DATA.AsNoTracking().FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate);
                Assert.NotNull(originalEntity);

                var result = EquityHolderRepository.DeleteTerminationDateHistory(equityHolderId, companyId, asOfDate);

                Assert.Equal(true, result.Successful);

                var entity = Database.EMS_EQUITYHOLDER_DATA.AsNoTracking().FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate);
                Assert.NotNull(entity);
                Assert.Equal("L", entity.STATUSCODE);
                Assert.NotEqual(originalEntity.STATUSCODE, entity.STATUSCODE);

            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeleteTerminationTypeHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);
                var asOfDate = new DateTime(2020, 3, 5);
                var originalEntity = Database.EMS_EQUITYHOLDER_DATA.AsNoTracking().FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate);
                Assert.NotNull(originalEntity);

                var result = EquityHolderRepository.DeleteTerminationTypeHistory(equityHolderId, companyId, asOfDate);

                Assert.Equal(true, result.Successful);

                var entity = Database.EMS_EQUITYHOLDER_DATA.AsNoTracking().FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate);
                Assert.NotNull(entity);
                Assert.Equal(null, entity.TERMINATIONTYPELOOKUPID);
                Assert.NotEqual(originalEntity.TERMINATIONTYPELOOKUPID, entity.TERMINATIONTYPELOOKUPID);

            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeleteStatusHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);
                var asOfDate = new DateTime(2020, 3, 5);
                int userId = SessionScaffolder.GetUserId("ENGR");
                var originalEntity = Database.EMS_EQUITYHOLDER_DATA.AsNoTracking().FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate);
                Assert.NotNull(originalEntity);

                var result = EquityHolderRepository.DeleteStatusHistory(equityHolderId, companyId, asOfDate, userId);

                Assert.Equal(true, result.Successful);

                var entity = Database.EMS_EQUITYHOLDER_DATA.AsNoTracking().FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate);
                Assert.NotNull(entity);
                Assert.Equal("L", entity.STATUSCODE);
                Assert.NotEqual(originalEntity.STATUSCODE, entity.STATUSCODE);

            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeleteBlackoutInsiderHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);
                var asOfDate = new DateTime(2020, 4, 15);
                var originalEntity = Database.EMS_EQUITYHOLDER_DATA.AsNoTracking().FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate);
                Assert.NotNull(originalEntity);

                var result = EquityHolderRepository.DeleteBlackoutInsiderHistory(equityHolderId, companyId, asOfDate);

                Assert.Equal(true, result.Successful);

                var entity = Database.EMS_EQUITYHOLDER_DATA.AsNoTracking().FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate);
                Assert.NotNull(entity);
                Assert.Equal("Y", entity.INSIDER);
                Assert.NotEqual(originalEntity.INSIDER, entity.INSIDER);

            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeleteOfficerHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);
                var asOfDate = new DateTime(2020, 4, 15);
                var originalEntity = Database.EMS_EQUITYHOLDER_DATA.AsNoTracking().FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate);
                Assert.NotNull(originalEntity);

                var result = EquityHolderRepository.DeleteOfficerHistory(equityHolderId, companyId, asOfDate);

                Assert.Equal(true, result.Successful);

                var entity = Database.EMS_EQUITYHOLDER_DATA.AsNoTracking().FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate);
                Assert.NotNull(entity);
                Assert.Equal("Y", entity.OFFICERFLAG);
                Assert.NotEqual(originalEntity.OFFICERFLAG, entity.OFFICERFLAG);

            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeleteSection16HistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);
                var asOfDate = new DateTime(2020, 4, 15);
                var originalEntity = Database.EMS_EQUITYHOLDER_DATA.AsNoTracking().FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate);
                Assert.NotNull(originalEntity);

                var result = EquityHolderRepository.DeleteSection16History(equityHolderId, companyId, asOfDate);

                Assert.Equal(true, result.Successful);

                var entity = Database.EMS_EQUITYHOLDER_DATA.AsNoTracking().FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate);
                Assert.NotNull(entity);
                Assert.Equal("Y", entity.SECTION16INSIDER);
                Assert.NotEqual(originalEntity.SECTION16INSIDER, entity.SECTION16INSIDER);

            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeleteNamedExecutiveHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);
                var asOfDate = new DateTime(2020, 4, 15);
                var originalEntity = Database.EMS_EQUITYHOLDER_DATA.AsNoTracking().FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate);
                Assert.NotNull(originalEntity);

                var result = EquityHolderRepository.DeleteNamedExecutiveHistory(equityHolderId, companyId, asOfDate);

                Assert.Equal(true, result.Successful);

                var entity = Database.EMS_EQUITYHOLDER_DATA.AsNoTracking().FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate);
                Assert.NotNull(entity);
                Assert.Equal("Y", entity.NAMEDEXECUTIVE);
                Assert.NotEqual(originalEntity.NAMEDEXECUTIVE, entity.NAMEDEXECUTIVE);

            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeleteOver10OwnerHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);
                var asOfDate = new DateTime(2020, 4, 15);
                var originalEntity = Database.EMS_EQUITYHOLDER_DATA.AsNoTracking().FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate);
                Assert.NotNull(originalEntity);

                var result = EquityHolderRepository.DeleteOver10OwnerHistory(equityHolderId, companyId, asOfDate);

                Assert.Equal(true, result.Successful);

                var entity = Database.EMS_EQUITYHOLDER_DATA.AsNoTracking().FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate);
                Assert.NotNull(entity);
                Assert.Equal(10.5m, entity.OWNERSHIPPERCENT);
                Assert.NotEqual(originalEntity.OWNERSHIPPERCENT, entity.OWNERSHIPPERCENT);

            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeleteDirectorHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);
                var asOfDate = new DateTime(2020, 4, 15);
                var originalEntity = Database.EMS_EQUITYHOLDER_DATA.AsNoTracking().FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate);
                Assert.NotNull(originalEntity);

                var result = EquityHolderRepository.DeleteDirectorHistory(equityHolderId, companyId, asOfDate);

                Assert.Equal(true, result.Successful);

                var entity = Database.EMS_EQUITYHOLDER_DATA.AsNoTracking().FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate);
                Assert.NotNull(entity);
                Assert.Equal("Y", entity.DIRECTOR);
                Assert.NotEqual(originalEntity.DIRECTOR, entity.DIRECTOR);

            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeleteTitleHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);
                var asOfDate = new DateTime(2020, 2, 1);

                var originalEntity = Database.EMS_EQUITYHOLDER_LOOKUP_CATEG.AsNoTracking().FirstOrDefault(
                        x =>
                            x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate &&
                            x.LOOKUPCATEGORYID == (int)LookupCategory.JobTitle);
                Assert.NotNull(originalEntity);

                var result = EquityHolderRepository.DeleteTitleHistory(equityHolderId, companyId, asOfDate);
                Assert.Equal(true, result.Successful);

                var entity =
                    Database.EMS_EQUITYHOLDER_LOOKUP_CATEG.FirstOrDefault(
                        x =>
                            x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate &&
                            x.LOOKUPCATEGORYID == (int)LookupCategory.JobTitle);
                Assert.Null(entity);

            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeleteDepartmentHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);
                var asOfDate = new DateTime(2020, 2, 1);

                var originalEntity = Database.EMS_EQUITYHOLDER_LOOKUP_CATEG.AsNoTracking().FirstOrDefault(
        x =>
            x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate &&
            x.LOOKUPCATEGORYID == (int)LookupCategory.Department);
                Assert.NotNull(originalEntity);

                var result = EquityHolderRepository.DeleteDepartmentHistory(equityHolderId, companyId, asOfDate);
                Assert.Equal(true, result.Successful);

                var entity =
                    Database.EMS_EQUITYHOLDER_LOOKUP_CATEG.FirstOrDefault(
                        x =>
                            x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate &&
                            x.LOOKUPCATEGORYID == (int)LookupCategory.Department);
                Assert.Null(entity);

            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeleteBranchHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);
                var asOfDate = new DateTime(2020, 2, 1);

                var originalEntity = Database.EMS_EQUITYHOLDER_LOOKUP_CATEG.AsNoTracking().FirstOrDefault(x =>
            x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate &&
            x.LOOKUPCATEGORYID == (int)LookupCategory.Branch);
                Assert.NotNull(originalEntity);

                var result = EquityHolderRepository.DeleteBranchHistory(equityHolderId, companyId, asOfDate);
                Assert.Equal(true, result.Successful);

                var entity =
                    Database.EMS_EQUITYHOLDER_LOOKUP_CATEG.FirstOrDefault(
                        x =>
                            x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate &&
                            x.LOOKUPCATEGORYID == (int)LookupCategory.Branch);
                Assert.Null(entity);

            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeleteSectionHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);
                var asOfDate = new DateTime(2020, 2, 1);

                var originalEntity = Database.EMS_EQUITYHOLDER_LOOKUP_CATEG.AsNoTracking().FirstOrDefault(x =>
            x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate &&
            x.LOOKUPCATEGORYID == (int)LookupCategory.Section);
                Assert.NotNull(originalEntity);

                var result = EquityHolderRepository.DeleteSectionHistory(equityHolderId, companyId, asOfDate);
                Assert.Equal(true, result.Successful);

                var entity =
                    Database.EMS_EQUITYHOLDER_LOOKUP_CATEG.FirstOrDefault(
                        x =>
                            x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate &&
                            x.LOOKUPCATEGORYID == (int)LookupCategory.Section);
                Assert.Null(entity);

            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeleteSubsidiaryHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);
                var asOfDate = new DateTime(2020, 2, 1);

                var originalEntity = Database.EMS_EQUITYHOLDER_LOOKUP_CATEG.AsNoTracking().FirstOrDefault(x =>
            x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate &&
            x.LOOKUPCATEGORYID == (int)LookupCategory.SubsidiaryCode);
                Assert.NotNull(originalEntity);

                var result = EquityHolderRepository.DeleteSubsidiaryHistory(equityHolderId, companyId, asOfDate);
                Assert.Equal(true, result.Successful);

                var entity =
                    Database.EMS_EQUITYHOLDER_LOOKUP_CATEG.FirstOrDefault(
                        x =>
                            x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate &&
                            x.LOOKUPCATEGORYID == (int)LookupCategory.SubsidiaryCode);
                Assert.Null(entity);

            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeleteAnnualSalaryHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);
                var asOfDate = new DateTime(2020, 3, 5);
                var originalEntity = Database.EMS_EQUITYHOLDER_DATA.AsNoTracking().FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate);
                Assert.NotNull(originalEntity);

                var result = EquityHolderRepository.DeleteAnnualSalaryHistory(equityHolderId, companyId, asOfDate);

                Assert.Equal(true, result.Successful);

                var entity = Database.EMS_EQUITYHOLDER_DATA.AsNoTracking().FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate);
                Assert.NotNull(entity);
                Assert.Equal(5000,entity.ANNUALSALARY);
                Assert.NotEqual(originalEntity.ANNUALSALARY, entity.ANNUALSALARY);

            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeleteExperienceGroupHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);
                var asOfDate = new DateTime(2020, 2, 1);

                var originalEntity = Database.EMS_EQUITYHOLDER_LOOKUP_CATEG.AsNoTracking().FirstOrDefault(x =>
            x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate &&
            x.LOOKUPCATEGORYID == (int)LookupCategory.ExperienceGroup);
                Assert.NotNull(originalEntity);

                var result = EquityHolderRepository.DeleteExperienceGroupHistory(equityHolderId, companyId, asOfDate);
                Assert.Equal(true, result.Successful);

                var entity =
                    Database.EMS_EQUITYHOLDER_LOOKUP_CATEG.FirstOrDefault(
                        x =>
                            x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate &&
                            x.LOOKUPCATEGORYID == (int)LookupCategory.ExperienceGroup);
                Assert.Null(entity);

            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeleteResidenceAddressHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);
                var asOfDate = new DateTime(2020, 2, 1);

                var result = EquityHolderRepository.DeleteResidenceAddressHistory(equityHolderId, companyId, asOfDate);

                Assert.Equal(true, result.Successful);

                var entity =
                    Database.EMS_EQUITYHOLDER_LOCATIONS.FirstOrDefault(
                        x =>
                            x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate &&
                            x.LOCATIONTYPECODE == "R");
                Assert.Null(entity);

            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeleteBusinessAddressHistoryTest()
        {
            try
            {
                StageEntityDetails(equityHolderId, companyId);
                var asOfDate = new DateTime(2020, 2, 1);

                var result = EquityHolderRepository.DeleteBusinessAddressHistory(equityHolderId, companyId, asOfDate);

                Assert.Equal(true, result.Successful);

                var entity =
                    Database.EMS_EQUITYHOLDER_LOCATIONS.FirstOrDefault(
                        x =>
                            x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate &&
                            x.LOCATIONTYPECODE == "W");
                Assert.Null(entity);

            }
            finally
            {
                CleanupStagedEntityDetails(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void CreateEquityHolderTest()
        {
 // abcc
            int equityHolderId = 0;
            var gen = new EquityholderDataGenerator();
            var asOf = new DateTime(2020,1,1);
            string testinglastName = "From xUnit! Seriously, this is unique.";
            var model = gen.GenerateEquityHolder(testinglastName, asOf);

            try
            {
                var result = EquityHolderRepository.CreateEquityHolder(model, companyId, 0);
                equityHolderId = result.CreatedEquityHolderId;
                Assert.Equal(true,result.Successful);

                // check the DB to make sure it really did it right (hooray trigger surprises)
                var entity = Database.EMS_EQUITYHOLDERS.FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId);
                var dataEntityCount = Database.EMS_EQUITYHOLDER_DATA.Count(x => x.EQUITYHOLDERID == equityHolderId);
                var dataEntity = Database.EMS_EQUITYHOLDER_DATA.FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId);
                var lookups = Database.EMS_EQUITYHOLDER_LOOKUP_CATEG.Where(x => x.EQUITYHOLDERID == equityHolderId).ToList();
                var taxEntity = Database.EMS_EQUITYHOLDER_TAX_ENTITIES.FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId);
                Assert.Equal(6, lookups.Count);
                Assert.Equal(1, dataEntityCount);
                Assert.NotNull(entity);
                Assert.NotNull(dataEntity);
                Assert.NotNull(taxEntity);
                Assert.Equal("Testing!", entity.FIRSTNAME);
                Assert.Equal(testinglastName, entity.LASTNAME);
                Assert.Equal(new DateTime(2020, 1, 1), dataEntity.ASOFDATE);
                Assert.Equal("some@address.com", entity.EMAILADDRESS);
                Assert.Equal(new DateTime(2010, 5, 2), entity.DATEOFBIRTH);
                Assert.Equal("owner", entity.OWNERNAME);
                Assert.Equal("Y", dataEntity.DIRECTOR);
                Assert.Equal("Y", dataEntity.INSIDER);
                Assert.Equal("N", dataEntity.NAMEDEXECUTIVE);
                Assert.Equal("N", dataEntity.OFFICERFLAG);
                Assert.Equal("N", dataEntity.SECTION16INSIDER);
                Assert.Equal(50, dataEntity.ANNUALSALARY);
                Assert.Equal("A", dataEntity.STATUSCODE);
                Assert.Equal(73571, dataEntity.CITIZENSHIPCOUNTRYCODE);
                Assert.Equal(73577, dataEntity.HOMECOUNTRYLOOKUPID);
                Assert.Equal(104847, dataEntity.HOSTCOUNTRYLOOKUPID);
                Assert.Equal(73565, dataEntity.COMPENSATIONSOURCECOUNTRYCODE);
                Assert.Equal(11, dataEntity.EXERCISETAXTREATMENTLOOKUPID);
                Assert.Equal(503, dataEntity.EXPATRIATETAXSTATUSLOOKUPID);
                Assert.Equal(null, dataEntity.TERMINATIONTYPELOOKUPID);
                Assert.Equal("E", dataEntity.RELATIONSHIPTOCOMPANYCODE);
                Assert.Equal(true,lookups.Any(x => x.LOOKUPID == 67649)); // department
                Assert.Equal(true, lookups.Any(x => x.LOOKUPID == 301814)); // branch
                Assert.Equal(true, lookups.Any(x => x.LOOKUPID == 73612)); // title
                Assert.Equal(true, lookups.Any(x => x.LOOKUPID == 449092)); // subsidiary
                Assert.Equal(true, lookups.Any(x => x.LOOKUPID == 116097)); // exp group
                Assert.Equal(true, lookups.Any(x => x.LOOKUPID == 350096)); // section
                Assert.Equal(47685, taxEntity.TAXENTITYID);
                Assert.Equal("RF Test", taxEntity.EMS_TAX_ENTITY.TAXENTITYCODE);

            }
            finally
            {
                EquityHolderRepository.DeleteEquityHolder(equityHolderId, companyId);
            }

        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void CreateEquityHolderWithInsaneDatesTest()
        {
 // abcc
            int equityHolderId = 0;
            var asOf = new DateTime(2020, 1, 1);
            var gen = new EquityholderDataGenerator();
            string testinglastName = "From xUnit! Seriously, this is unique.";
            var model = gen.GenerateFancyDatesEquityHolder(testinglastName,asOf);

            try
            {
                var result = EquityHolderRepository.CreateEquityHolder(model, companyId, 0);
                equityHolderId = result.CreatedEquityHolderId;
                Assert.Equal(true, result.Successful);
                
                // check the DB to make sure it really did it right (hooray trigger surprises)
                var entity = Database.EMS_EQUITYHOLDERS.FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId);
                var dataEntityCount = Database.EMS_EQUITYHOLDER_DATA.Count(x => x.EQUITYHOLDERID == equityHolderId);
                var lookups = Database.EMS_EQUITYHOLDER_LOOKUP_CATEG.Where(x => x.EQUITYHOLDERID == equityHolderId).ToList();
                var taxEntity = Database.EMS_EQUITYHOLDER_TAX_ENTITIES.FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId);
                Assert.True(lookups.Count >= 6);
                Assert.True(dataEntityCount >= 12);
                Assert.NotNull(entity);
                Assert.NotNull(taxEntity);
                Assert.Equal("Testing!", entity.FIRSTNAME);
                Assert.Equal(testinglastName, entity.LASTNAME);
                Assert.Equal("some@address.com", entity.EMAILADDRESS);
                Assert.Equal(new DateTime(2010, 5, 2), entity.DATEOFBIRTH);
                Assert.Equal("owner", entity.OWNERNAME);
                Assert.Equal(true, lookups.Any(x => x.LOOKUPID == 67649)); // department
                Assert.Equal(true, lookups.Any(x => x.LOOKUPID == 301814)); // branch
                Assert.Equal(true, lookups.Any(x => x.LOOKUPID == 73612)); // title
                Assert.Equal(true, lookups.Any(x => x.LOOKUPID == 449092)); // subsidiary
                Assert.Equal(true, lookups.Any(x => x.LOOKUPID == 116097)); // exp group
                Assert.Equal(true, lookups.Any(x => x.LOOKUPID == 350096)); // section
                Assert.Equal(47685, taxEntity.TAXENTITYID);
                Assert.Equal("RF Test", taxEntity.EMS_TAX_ENTITY.TAXENTITYCODE);

            }
            finally
            {
                EquityHolderRepository.DeleteEquityHolder(equityHolderId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateEquityHolderTest()
        {
 // abcc
            int equityHolderId = 0;
            var gen = new EquityholderDataGenerator();
            var asOf = new DateTime(2020, 1, 1);
            string testinglastName = "From xUnit! Seriously, this is unique.";
            var originalModel = gen.GenerateEquityHolder(testinglastName,asOf);
            var newModel = gen.GenerateUpdatedEquityHolder(testinglastName,asOf.AddYears(1));

            try
            {
                var creationResult = EquityHolderRepository.CreateEquityHolder(originalModel, companyId, 0);
                Assert.Equal(true,creationResult.Successful);
                newModel.Id = creationResult.CreatedEquityHolderId;
                var result = EquityHolderRepository.UpdateEquityHolder(newModel, companyId, 0);
                equityHolderId = result.CreatedEquityHolderId;
                Assert.Equal(true, result.Successful);

                // check the DB to make sure it really did it right (hooray trigger surprises)
                var entity = Database.EMS_EQUITYHOLDERS.FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId);
                var dataEntity = Database.EMS_EQUITYHOLDER_DATA.OrderByDescending(x=>x.ASOFDATE).FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId);
                var dataEntityCount = Database.EMS_EQUITYHOLDER_DATA.Count(x => x.EQUITYHOLDERID == equityHolderId);
                var lookups = Database.EMS_EQUITYHOLDER_LOOKUP_CATEG.Where(x => x.EQUITYHOLDERID == equityHolderId).ToList();
                var taxEntityCount = Database.EMS_EQUITYHOLDER_TAX_ENTITIES.Count(x => x.EQUITYHOLDERID == equityHolderId);
                var taxEntity = Database.EMS_EQUITYHOLDER_TAX_ENTITIES.OrderByDescending(x => x.ASOFDATE).FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId);
                Assert.Equal(12,lookups.Count);
                Assert.Equal(2, dataEntityCount);
                Assert.Equal(2, taxEntityCount);
                Assert.NotNull(entity);
                Assert.NotNull(dataEntity);
                Assert.NotNull(taxEntity);
                Assert.Equal("Testing Updated!!", entity.FIRSTNAME);
                Assert.Equal(testinglastName, entity.LASTNAME);
                Assert.Equal(new DateTime(2021, 1, 1), dataEntity.ASOFDATE);
                Assert.Equal("updated@address.com", entity.EMAILADDRESS);
                Assert.Equal(new DateTime(2010, 5, 2), entity.DATEOFBIRTH);
                Assert.Equal("updated owner", entity.OWNERNAME);
                Assert.Equal("N", dataEntity.DIRECTOR);
                Assert.Equal("Y", dataEntity.INSIDER);
                Assert.Equal("N", dataEntity.NAMEDEXECUTIVE);
                Assert.Equal("N", dataEntity.OFFICERFLAG);
                Assert.Equal("Y", dataEntity.SECTION16INSIDER);
                Assert.Equal(999, dataEntity.ANNUALSALARY);
                Assert.Equal("L", dataEntity.STATUSCODE);
                Assert.Equal(73573, dataEntity.CITIZENSHIPCOUNTRYCODE);
                Assert.Equal(104844, dataEntity.HOMECOUNTRYLOOKUPID);
                Assert.Equal(104839, dataEntity.HOSTCOUNTRYLOOKUPID);
                Assert.Equal(104837, dataEntity.COMPENSATIONSOURCECOUNTRYCODE);
                Assert.Equal(10, dataEntity.EXERCISETAXTREATMENTLOOKUPID);
                Assert.Equal(505, dataEntity.EXPATRIATETAXSTATUSLOOKUPID);
                Assert.Equal(null, dataEntity.TERMINATIONTYPELOOKUPID);
                Assert.Equal("N", dataEntity.RELATIONSHIPTOCOMPANYCODE);
                Assert.Equal(true, lookups.Any(x => x.LOOKUPID == 67633)); // department
                Assert.Equal(true, lookups.Any(x => x.LOOKUPID == 451553)); // branch
                Assert.Equal(true, lookups.Any(x => x.LOOKUPID == 67682)); // title
                Assert.Equal(true, lookups.Any(x => x.LOOKUPID == 782338)); // subsidiary
                Assert.Equal(true, lookups.Any(x => x.LOOKUPID == 73607)); // exp group
                Assert.Equal(true, lookups.Any(x => x.LOOKUPID == 73627)); // section
                Assert.Equal(46584, taxEntity.TAXENTITYID);
                Assert.Equal("Forty %", taxEntity.EMS_TAX_ENTITY.TAXENTITYCODE);

            }
            finally
            {
                EquityHolderRepository.DeleteEquityHolder(equityHolderId, companyId);
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateNonexistentEquityHolderTest()
        {
 // abcc
            var asOf = new DateTime(2020, 1, 1);
            var gen = new EquityholderDataGenerator();
            var model = gen.GenerateEquityHolder("I won't work",asOf);
            model.Id = Int32.MaxValue - 10;
            var creationResult = EquityHolderRepository.UpdateEquityHolder(model, companyId, 0);
            Assert.False(creationResult.Successful);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateBadCompanyEquityHolderTest()
        {
            //int companyId = 106371; // abcc - used in the gen'd data
            int badCompanyId = 0;
            var asOf = new DateTime(2020, 1, 1);
            var gen = new EquityholderDataGenerator();
            var model = gen.GenerateEquityHolder("I won't work",asOf);
            var creationResult = EquityHolderRepository.UpdateEquityHolder(model, badCompanyId, 0);
            Assert.False(creationResult.Successful);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateEquityHolderCrossCompanyFailTest()
        {
            var gen = new EquityholderDataGenerator();
            var asOf = new DateTime(2020, 1, 1);
 // abcc - used in the gen'd data
            int crossCompanyId = 100943; // abc sample
            var testingLastName = "I won't work";
            var model = gen.GenerateEquityHolder(testingLastName,asOf);
            var newModel = gen.GenerateUpdatedEquityHolder(testingLastName,asOf.AddYears(1));
            int equityHolderId = 0;

            try
            {
                var creationResult = EquityHolderRepository.CreateEquityHolder(model, companyId, 0);
                Assert.Equal(true, creationResult.Successful);
                newModel.Id = creationResult.CreatedEquityHolderId;
                equityHolderId = creationResult.CreatedEquityHolderId;
                var result = EquityHolderRepository.UpdateEquityHolder(newModel, crossCompanyId, 0);
                Assert.False(result.Successful);

            }
            finally
            {
                EquityHolderRepository.DeleteEquityHolder(equityHolderId, companyId);
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetCompensationHistoryTest()
        {
            int equityHolderId = 2485865; // hank aaron
 // ABCC

            var comps = EquityHolderRepository.GetCompensationHistory(equityHolderId, companyId);
            Assert.NotEmpty(comps);
            Assert.Equal(398980, comps.Where(x => x.TaxYear == 2013).Select(x => x.SupplementalAmount).First());
            Assert.Equal(295986, comps.Where(x => x.TaxYear == 2013).Select(x => x.Amount).First());
            Assert.Equal(true, comps.Any(x => x.TaxYear == 2010));
            Assert.Equal(true, comps.Any(x => x.TaxYear == 2012));
            Assert.Equal(true, comps.Any(x => x.TaxYear == 2013));
            Assert.Equal(true, comps.Any(x => x.TaxYear == 2014));
            Assert.Equal(true, comps.Any(x => x.TaxYear == 2015));
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void BulkUpdateTest()
        {
 // abcc
            int userId = SessionScaffolder.GetUserId("ENGR");
            int roleID = SessionScaffolder.GetUserId("ENGR");

            // fab up an equityholder
            var generator = new EquityholderDataGenerator();
            var eqh = generator.GenerateEquityHolder("foo", new DateTime(2000, 1, 1));
            var saveResult = eqh.Save(EquityHolderRepository, AwardRepository, EquityHolderValidationRepository, userId, companyId);
            int eqhId = saveResult.CreatedIds.First();

            var dto = new EquityHolderBulkUpdate();
            dto.Ids.Add(eqhId);
            dto.AsOfDate = new DateTime(2001,1,1);
            dto.Map.Add(BulkUpdateField.Department, "Admin");  // original is Customer Support
            dto.Map.Add(BulkUpdateField.CompensationSource, "China");  // original is Brazil
            dto.Map.Add(BulkUpdateField.IsDirector, "false");  // original is true
            dto.Map.Add(BulkUpdateField.IsNamedExecutive, "true");  // original is false
            dto.Map.Add(BulkUpdateField.AnnualSalary, "999");  // original is 50

            try
            {
                var result = EquityHolderRepository.BulkUpdate(companyId, userId, roleID, dto);
                Assert.Equal(true, result.Successful);

                var reloadedEqh = EquityHolderRepository.FindById(eqhId, companyId, new DateTime(2001, 1, 1));
                Assert.Equal(reloadedEqh.EquityHolderCompanyInfo.Department, "Admin");
                Assert.Equal(reloadedEqh.EquityHolderInfo.CompensationSource, "China");
                Assert.Equal(reloadedEqh.EquityHolderCompanyInfo.IsDirector, false);
                Assert.Equal(reloadedEqh.EquityHolderCompanyInfo.IsNamedExecutive, true);
                Assert.Equal(reloadedEqh.EquityHolderInfo.AnnualSalary, 999);

            }
            finally
            {
                //EquityHolderRepository.DeleteEquityHolder(eqhId, companyId);
                CleanupStagedEntityDetails(eqhId, companyId);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetEquityholderReport()
        {
            int companyId = 104131; // 10ADtestCompany
            var reportResult = EquityHolderRepository.GetEquityholderReport(companyId, 3720890, DateTime.Now) as ReportResult;

            Assert.Equal(reportResult.Successful, true);
            Assert.Empty(reportResult.Messages);
            Assert.NotNull(reportResult.ReportData);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetEquityholderReportWithPastDate()
        {
            int companyId = 104131; // 10ADtestCompany  

            var reportResult = EquityHolderRepository.GetEquityholderReport(companyId, 3720890, new DateTime(2001, 3, 21)) as ReportResult;

            Assert.Equal(reportResult.Successful, true);
            Assert.Empty(reportResult.Messages);
            Assert.NotNull(reportResult.ReportData);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetEquityholderReportForTerminated()
        {
            int companyId = 104131; // 10ADtestCompany  
            var reportResult = EquityHolderRepository.GetEquityholderReport(companyId, 3720890, DateTime.Now.Date) as ReportResult; ;

            Assert.Equal(reportResult.Successful, true);
            Assert.Empty(reportResult.Messages);
            Assert.NotNull(reportResult.ReportData);

        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetEquityholderReportForNonTerminated()
        {
            int companyId = 104131; // 10ADtestCompany  
            var reportResult = EquityHolderRepository.GetEquityholderReport(companyId, 3720890, DateTime.Now.Date) as ReportResult; ;

            Assert.Equal(reportResult.Successful, true);
            Assert.Empty(reportResult.Messages);
            Assert.NotNull(reportResult.ReportData);
        }

        private void StageEntityDetails(int equityHolderId, int companyId)
        {
            //needs to be above floorDate (1/1/2020)
            DateTime createDate = new DateTime(2021, 1, 1);

            var equityHolder = EquityHolderRepository.FindById(equityHolderId, companyId, DateTime.Now.Date);
            // add annual salary
            equityHolder.EquityHolderInfo.AnnualSalary = 5000;
            equityHolder.EquityHolderInfo.AnnualSalaryAsOf = createDate;

            // add blackoutInsider             
            equityHolder.EquityHolderCompanyInfo.IsBlackoutInsider = true;
            equityHolder.EquityHolderCompanyInfo.IsBlackoutInsiderAsOf = createDate;

            // add branch
            equityHolder.EquityHolderCompanyInfo.Branch = "301813";
            equityHolder.EquityHolderCompanyInfo.BranchAsOf = createDate;

            // add business address

            var result = EquityHolderRepository.UpdateEquityHolder(equityHolder, companyId, 0);

        }
        
        private void CleanupStagedEntityDetails(int eqhId, int companyId)
        {
            int equityHolderId = 2485865; // hank aaron
            DateTime testingFloor = new DateTime(2020,1,1);

            var entities =
                Database.EMS_EQUITYHOLDER_DATA.Where(
                    x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE > testingFloor);
            Database.EMS_EQUITYHOLDER_DATA.RemoveRange(entities);

            var lookups = Database.EMS_EQUITYHOLDER_LOOKUP_CATEG.Where(
                x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE > testingFloor);
            Database.EMS_EQUITYHOLDER_LOOKUP_CATEG.RemoveRange(lookups);

            var taxes = Database.EMS_EQUITYHOLDER_TAX_ENTITIES.Where(
                x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE > testingFloor);
            Database.EMS_EQUITYHOLDER_TAX_ENTITIES.RemoveRange(taxes);

            var addresses = Database.EMS_EQUITYHOLDER_LOCATIONS.Where(
                x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE > testingFloor);
            Database.EMS_EQUITYHOLDER_LOCATIONS.RemoveRange(addresses);

            Database.SaveChanges();

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        private void GetEquityHolderOptionsWithFutureTest()
        {
            var companyId = 139537;
            var options = EquityHolderRepository.GetEquityHolderOptionsWithFuture(companyId);
            Assert.NotNull(options);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void FindByEquityholderCodeTest()
        {
            int companyId = 151898;
            string equityHolderCode = "000319";
            var equityHolder = EquityHolderRepository.FindByEquityholderCode(companyId, equityHolderCode);
            Assert.NotNull(equityHolder);
            Assert.True(equityHolder.Id == 3766409);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void CheckSaveAdvisorTest()
        {
            var gen = new EquityholderDataGenerator();
            int equityHolderId = 2485865; // hank aaron
            var model = gen.GenerateParticipantAdvisor(equityHolderId);
            var saveresult = model.SaveAdvisor(EquityHolderRepository, EquityHolderValidationRepository, userId, companyId);
            Assert.False(saveresult.Successful);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void FindByQualifier()
        {
            var eqHolderId = EquityHolderRepository.FindIdByQualifier(106371, new EquityHolderQualifier
            {
                CaseInsensitive = false,
                AsOfDate = DateTime.Today,
                DateOfBirth = new DateTime(1954, 01, 27),
                ResidentialPostalCodeFirstFive = "06123",
                TaxIdLastFour = "2345"
            });

            Assert.Equal(2485865, eqHolderId);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void FindByQualifier_MultipleMatches()
        {
            var eqHolderId = EquityHolderRepository.FindIdByQualifier(153928, new EquityHolderQualifier
            {
                CaseInsensitive = true,
                AsOfDate = DateTime.Today,
                DateOfBirth = new DateTime(1970, 01, 01),
                ResidentialPostalCodeFirstFive = "KY1-1104",
                TaxIdLastFour = "0000"
            });

            Assert.Null(eqHolderId);
        }
    }
}
