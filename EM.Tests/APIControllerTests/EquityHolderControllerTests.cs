using EM.DTO;
using EM.DTO.Equityholders;
using EM.Services.Controllers;
using EM.Tests.Fixtures;
using EM.Tests.Helpers;
using EM.Utilities.Extensions;
using System;
using System.Collections.Generic;
using System.Net.Http;
using Xunit;

namespace EM.Tests.APIControllerTests
{
    public class EquityHolderControllerTests : BaseTest
    {
        public EquityHolderControllerTests()
        {
            AutomapperFixture.Initialize();
        }

        private int testCompany = 106371; // ABCC Sample Company
        private int testRole = 22; // SOA

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]

        public void ListAllEquityHoldersTest()
        {
            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);
            setup.Setup(suid, testRole.ToInt(), testCompany.ToInt());

            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new EquityHolderController(EquityHolderRepository, AwardRepository, TaxRepository, EquityHolderValidationRepository,
                PartnerIntegrationRepository, UserRepository, EquityHolderGroupRepository, FeatureRepository, this.GetLogger<EquityHolderController>(),
                LongSharesRepository, EquityHolderAttributeMappingRepository, MaskingHelper, AccountingRepository)
            { ControllerContext = context };

            var response = controller.GetEquityholders(10, 1, DateTime.Now, null);
            var result = response.Content.ReadAsAsync<MetaData<List<EquityHolderDTO>>>().Result;

            Assert.Equal(10, result.Data.Count);

            setup.CleanupSession(suid);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]

        public void GetEquityHolderGeneralTest()
        {
            // represents our perfect test participant
            int equityHolderId = 2485865; // hank aaron
            int companyId = 106371; // ABCC
            DateTime asOfDate = new DateTime(2016, 3, 21);

            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);
            setup.Setup(suid, testRole.ToInt(), companyId);

            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new EquityHolderController(EquityHolderRepository, AwardRepository, TaxRepository, EquityHolderValidationRepository,
                PartnerIntegrationRepository, UserRepository, EquityHolderGroupRepository, FeatureRepository, this.GetLogger<EquityHolderController>(),
                LongSharesRepository, EquityHolderAttributeMappingRepository, MaskingHelper, AccountingRepository)
            { ControllerContext = context };

            var result = controller.GetEquityholder(equityHolderId, asOfDate);
            var equityHolder = result.Content.ReadAsAsync<EquityHolderDTO>().Result;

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
            Assert.Null(equityHolder.RetirementEligibilityDate);
            Assert.Equal("", equityHolder.OwnerName);
            Assert.Equal("", equityHolder.EmailAddress);
            Assert.Equal(asOfDate, equityHolder.AsOfDate);
            Assert.Equal("CFO", equityHolder.EquityHolderCompanyInfo.Title);
            Assert.Equal("Employee", equityHolder.EquityHolderCompanyInfo.Relationship);
            Assert.Equal("Active", equityHolder.EquityHolderCompanyInfo.Status);
            Assert.Equal("Hank Aaron", equityHolder.EquityHolderCompanyInfo.ExperienceGroup);
            Assert.NotNull(equityHolder.EquityHolderCompanyInfo);
            Assert.False(equityHolder.EquityHolderCompanyInfo.IsOfficer);
            Assert.True(equityHolder.EquityHolderCompanyInfo.IsBlackoutInsider);
            Assert.False(equityHolder.EquityHolderCompanyInfo.IsDirector);
            Assert.False(equityHolder.EquityHolderCompanyInfo.IsOver10PercentOwner);
            Assert.True(equityHolder.EquityHolderCompanyInfo.IsSection16Insider);
            Assert.NotNull(equityHolder.EquityHolderCompanyInfo.HireDate);
            Assert.Equal(new DateTime(2007, 10, 15), equityHolder.EquityHolderCompanyInfo.HireDate.Value);

            setup.CleanupSession(suid);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]

        public void GetEquityHolderHasNullsTest()
        {
            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);
            setup.Setup(suid, testRole.ToInt(), testCompany.ToInt());

            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new EquityHolderController(EquityHolderRepository, AwardRepository, TaxRepository, EquityHolderValidationRepository,
                PartnerIntegrationRepository, UserRepository, EquityHolderGroupRepository, FeatureRepository, this.GetLogger<EquityHolderController>(),
                LongSharesRepository, EquityHolderAttributeMappingRepository, MaskingHelper, AccountingRepository)
            { ControllerContext = context };
            // this guy has null values in fields where you wouldn't normally expect it in Oracle
            var result = controller.GetEquityholder(541953, DateTime.Now);
            var data = result.Content.ReadAsAsync<EquityHolderDTO>().Result;

            Assert.Equal("Tom", data.FirstName);
            Assert.Equal("Praful", data.LastName);
            Assert.Equal("Employee", data.EquityHolderCompanyInfo.Relationship);

            setup.CleanupSession(suid);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetEquityHolderCrossCompanyFailureTest()
        {
            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);
            int greenDotCompany = 104411; // green dot
            int equityHolderId = 2485865; // hank aaron from abcc
            setup.Setup(suid, testRole.ToInt(), greenDotCompany);

            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new EquityHolderController(EquityHolderRepository, AwardRepository, TaxRepository, EquityHolderValidationRepository,
                PartnerIntegrationRepository, UserRepository, EquityHolderGroupRepository, FeatureRepository, this.GetLogger<EquityHolderController>(),
                LongSharesRepository, EquityHolderAttributeMappingRepository, MaskingHelper, AccountingRepository)
            { ControllerContext = context };
            // go fetch greg from ABCC
            var result = controller.GetEquityholder(equityHolderId, DateTime.Now);
            var data = result.Content.ReadAsAsync<EquityHolderDTO>().Result;

            Assert.Equal(0, data.Id);
        }


    }
}
