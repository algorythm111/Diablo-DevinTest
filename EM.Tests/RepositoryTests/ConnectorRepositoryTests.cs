using EM.BusinessLogic.Connectors;
using EM.BusinessLogic.Connectors.Enums;
using System;
using System.Linq;
using Xunit;
using AutoFixture;
using EM.Tests.Fixtures;
using EM.BusinessLogic.Equityholders;
using EM.Entities;
using NSubstitute;
using EM.Services.Controllers;
using EM.Tests.Helpers;
using EM.Entities.Repositories;
using System.ComponentModel.DataAnnotations;
using System.Data.Entity;
using System.Data.SqlClient;

namespace EM.Tests.RepositoryTests
{

    public class ConnectorRepositoryTests : BaseTest
    {

        private readonly Fixture _fixture;
        public ConnectorRepositoryTests()
        {
            _fixture = AutoFixtureHelper.GetFixture();
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetTransferJobsTest()
        {
            //ARRANGE
            var companyId = 101025; // Invacare Corporation
            var connectorType = ConnectorType.Broker;
            var connectorInterfaceType = ConnectorInterfaceType.BDBI;
            ConnectorRepository.GetConnectorCompanyProfile(companyId, connectorType);

            //ACT
            var jobs = ConnectorRepository.GetTransferJobs(companyId, connectorType, connectorInterfaceType, 100, 1);

            //ASSERT
            Assert.NotEmpty(jobs);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetBrokerConnectorProfileTest()
        {
            //ARRANGE
            var companyId = 101025; // Invacare Corporation
            var connectorType = ConnectorType.Broker;

            //ACT
            var profile = ConnectorRepository.GetConnectorCompanyProfile(companyId, connectorType);

            //ASSERT
            Assert.NotNull(profile);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void ExportDataTest()
        {
            //ARRANGE
            var companyId = 101025; // Invacare Corporation
            var brokerId = 153064; // Fidelity
            var connectorType = ConnectorType.Broker;
            var connectorInterfaceType = ConnectorInterfaceType.BDBI;
            var userId = SessionScaffolder.GetUserId("ENGR");
            var connectorCompany = ConnectorRepository.GetConnectorCompanyProfile(companyId, connectorType);

            //ACT
            var result = ConnectorRepository.ExportData(companyId, ExportType.ToBroker,connectorCompany.ConnectorId, brokerId, userId, DateTime.Now, true);

            //ASSERT
            Assert.True(result.Successful);
            var runId = result.CreatedIds.First();

            var transfers = ConnectorRepository.GetTransferJobs(companyId, connectorType, connectorInterfaceType, 100, 1);
            Assert.NotEmpty(transfers);
            Assert.Contains(transfers, x =>x.RunId == runId);

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void SetTransferApprovalTest()
        {
            //ARRANGE
            var companyId = 101025; // Invacare Corporation
            var connectorType = ConnectorType.Broker;
            var userId = SessionScaffolder.GetUserId("ENGR");
            var connector = ConnectorRepository.GetConnectorCompanyProfile(companyId, connectorType);

            //ACT
            var result = ConnectorRepository.SetTransferApproval(companyId, userId, connector.ConnectorId, true);

            //ASSERT
            Assert.True(result.Successful);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetImportFileTypesTest()
        {
            //ARRANGE
            var companyId = 101025; // Invacare Corporation
            var connectorType = ConnectorType.Broker;
            var connector = ConnectorRepository.GetConnectorCompanyProfile(companyId, connectorType);

            //ACT
            var result = ConnectorRepository.GetImportFileTypes(companyId, connector.ConnectorId);

            //ASSERT
            Assert.NotEmpty(result);
            Assert.Equal(6, result.Count());

            Assert.True(result.TryGetValue(57475, out string actualValue1));
            Assert.Equal("ESPP Disqualifying Disposition Feedback", actualValue1);

            Assert.True(result.TryGetValue(57477, out string actualValue2));
            Assert.Equal("Online Grant Acceptance Feedback", actualValue2);

            Assert.True(result.TryGetValue(57476, out string actualValue3));
            Assert.Equal("ISO Disqualifying Disposition Feedback", actualValue3);

            Assert.True(result.TryGetValue(57479, out string actualValue4));
            Assert.Equal("Release STC Verification Feedback", actualValue4);

            Assert.True(result.TryGetValue(57474, out string actualValue5));
            Assert.Equal("SOP SAR Feedback", actualValue5);

            Assert.True(result.TryGetValue(57478, out string actualValue6));
            Assert.Equal("Tax Payment Method Election Feedback", actualValue6);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetImportFileTypes_InvalidTestCaseWithRandomConnector()
        {
            //ARRANGE
            var companyId = 101025; // Invacare Corporation
            ConnectorCompanyProfile connector = _fixture.Build<ConnectorCompanyProfile>().Create();

            //ACT
            var result = ConnectorRepository.GetImportFileTypes(companyId, connector.ConnectorId);

            //ASSERT
            Assert.Empty(result);

        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void ImportFileTest()
        {
            //ARRANGE
            var companyId = 101025; // Invacare Corporation
            var connectorType = ConnectorType.Broker;
            var userId = SessionScaffolder.GetUserId("ENGR");
            var connector = ConnectorRepository.GetConnectorCompanyProfile(companyId, connectorType);
            var fileId = 57480; // Tax Payment Method Election Feedback
            var file = new byte[100]; // dummy file

            //ACT
            var result = ConnectorRepository.ImportFile(companyId, userId, connector, fileId, file);

            //ASSERT
            Assert.True(result.Successful);
            Assert.True(result.CreatedIds.First() > 0);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateBrokerConnectorProfileTest()
        {
            //ARRANGE
            var companyId = 101025; // Invacare Corporation
            var connectorType = ConnectorType.Broker;
            var userId = SessionScaffolder.GetUserId("ENGR");


            var profile = ConnectorRepository.GetConnectorCompanyProfile(companyId, connectorType);

            //ASSERT
            var originalName = profile.ConnectorClientId;
            Assert.NotNull(profile);

            try
            {
                profile.ConnectorClientId = "footest";
                var filter = new ConnectorDataFilter();
                filter.FilterCategory = ConnectorFilterCategory.ParticipantSection;
                filter.FilterType = ConnectorFilterType.Include;
                filter.Name = "blah";
                filter.IsEnabled = false;
                filter.SelectedValues.Add("moo");
                filter.SelectedValues.Add("cow");

                profile.ConnectorDataFilters.Add(filter);

                //ACT
                var result = ConnectorRepository.UpdateConnectorCompanyProfile(companyId, userId, connectorType, profile);

                //ASSERT
                Assert.True(result.Successful);

                var reload = ConnectorRepository.GetConnectorCompanyProfile(companyId, connectorType);
                Assert.Equal("footest",reload.ConnectorClientId);
                Assert.NotEmpty(reload.ConnectorDataFilters);
                var reloadFilter = reload.ConnectorDataFilters.FirstOrDefault(x => x.Name == "blah");
                Assert.NotNull(reloadFilter);
                Assert.Equal(filter.FilterCategory,reloadFilter.FilterCategory);
                Assert.Equal(filter.FilterType, reloadFilter.FilterType);
                Assert.Equal(filter.IsEnabled, reloadFilter.IsEnabled);
                Assert.Null(reloadFilter.StartDate);
                Assert.Null(reloadFilter.EndDate);
                Assert.Equal(profile.ConnectorDataFilters.Count, reloadFilter.SelectedValues.Count);
                Assert.Contains(reloadFilter.SelectedValues, x => x == "moo");
                Assert.Contains(reloadFilter.SelectedValues, x => x == "cow");

            }
            finally
            {
                profile.ConnectorClientId = originalName;
                profile.ConnectorDataFilters.RemoveAll(x => x.Name == "blah");
                ConnectorRepository.UpdateConnectorCompanyProfile(companyId, userId, connectorType, profile);
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetTransferErrorsTest()
        {
            //ARRANGE
            var companyId = 101025; // Invacare Corporation
            var transferId = 20246;
            var connectorFileId = 26;

            //ACT
            var errs = ConnectorRepository.GetTransferErrors(companyId, transferId, connectorFileId, ConnectorType.Broker);

            //ASSERT
            Assert.NotEmpty(errs);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetConnectorCompanyFiles_ValidTestCase()
        {
            //ARRANGE
            var companyId = 101025; // Invacare Corporation
            var connectorType = ConnectorType.Broker;
            var connector = ConnectorRepository.GetConnectorCompanyProfile(companyId, connectorType);
            var includeConfigurablesOnly = true;
            var esppFile = false;

            //ACT
            var result = ConnectorRepository.GetConnectorCompanyFiles(companyId, connector.ConnectorId, includeConfigurablesOnly, esppFile);

            //ASSERT
            Assert.NotEmpty(result);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetConnectorCompanyFiles_InvalidTestCase()
        {
            //ARRANGE
            var companyId = 101025; // Invacare Corporation
            ConnectorCompanyProfile connector = _fixture.Build<ConnectorCompanyProfile>().Create();
            var includeConfigurablesOnly = false;
            var esppFile = false;

            //ACT
            var result = ConnectorRepository.GetConnectorCompanyFiles(companyId, connector.ConnectorId, includeConfigurablesOnly, esppFile);

            //ASSERT
            Assert.Empty(result);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void EnableDisableCompanyFiles_ValidTestCase()
        {
            //ARRANGE
            var userId = SessionScaffolder.GetUserId("ENGR");
            var companyId = 101025; // Invacare Corporation
            var connectorType = ConnectorType.Broker;
            var connector = ConnectorRepository.GetConnectorCompanyProfile(companyId, connectorType);
            int[] enabledFileIds = { 57476, 57479, 57474,  };

            //ACT
            var result = ConnectorRepository.EnableDisableCompanyFiles(connector.ConnectorId, companyId, "ALL", userId, enabledFileIds);

            //ASSERT
            Assert.NotNull(result);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetManualHold_ShouldReturnDefaultManualHoldOptions()
        {
            // ARRANGE
            var companyId = 101025; // Example company ID
            var connectorRepository = ConnectorRepository;

            // ACT
            var result = connectorRepository.GetOrUpdateManualHold(companyId);

            // ASSERT
            Assert.False(result.HoldIndefinitely);
            Assert.False(result.HoldUntilTime);
        }


        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetActiveExportFileCount_ShouldReturnCount()
        {
            // ARRANGE
            var userId = SessionScaffolder.GetUserId("ENGR");
            var companyId = 101025; // Example company ID
            var connectorId = 12345; // Example connector ID
            var expectedCount = 0; // Expected count of active export files        

            // ACT
            var result = ConnectorRepository.GetActiveExportFileCount(companyId, connectorId);

            // ASSERT
            Assert.Equal(expectedCount, result);
        }



    }
}
