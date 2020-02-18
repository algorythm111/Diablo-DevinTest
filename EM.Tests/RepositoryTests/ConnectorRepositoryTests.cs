using EM.BusinessLogic.Connectors;
using EM.BusinessLogic.Connectors.Enums;
using System;
using System.Linq;
using Xunit;

namespace EM.Tests.RepositoryTests
{

    public class ConnectorRepositoryTests : BaseTest
    {

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetTransferJobsTest()
        {
            var companyId = 101025; // Invacare Corporation
            var connectorType = ConnectorType.Broker;
            var connectorInterfaceType = ConnectorInterfaceType.BDBI;
            ConnectorRepository.GetConnectorCompanyProfile(companyId, connectorType);
            var jobs = ConnectorRepository.GetTransferJobs(companyId, connectorType, connectorInterfaceType, 100, 1);
            Assert.NotEmpty(jobs);

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetBrokerConnectorProfileTest()
        {
            var companyId = 101025; // Invacare Corporation
            var connectorType = ConnectorType.Broker;
            //var connectorInterfaceType = ConnectorInterfaceType.BDBI;

            var profile = ConnectorRepository.GetConnectorCompanyProfile(companyId, connectorType);
            Assert.NotNull(profile);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void ExportDataTest()
        {
            var companyId = 101025; // Invacare Corporation
            var brokerId = 153064; // Fidelity
            var connectorType = ConnectorType.Broker;
            var connectorInterfaceType = ConnectorInterfaceType.BDBI;
            var userId = SessionScaffolder.GetUserId("ENGR");
            var connectorCompany = ConnectorRepository.GetConnectorCompanyProfile(companyId, connectorType);

            var result = ConnectorRepository.ExportData(companyId, ExportType.ToBroker,connectorCompany.ConnectorId, brokerId, userId, DateTime.Now, true);
            Assert.True(result.Successful);
            var runId = result.CreatedIds.First();

            var transfers = ConnectorRepository.GetTransferJobs(companyId, connectorType, connectorInterfaceType, 100, 1);
            Assert.NotEmpty(transfers);
            Assert.True(transfers.Any(x=>x.RunId == runId));

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void SetTransferApprovalTest()
        {
            var companyId = 101025; // Invacare Corporation
            var connectorType = ConnectorType.Broker;
            //var connectorInterfaceType = ConnectorInterfaceType.BDBI;
            var userId = SessionScaffolder.GetUserId("ENGR");
            var connector = ConnectorRepository.GetConnectorCompanyProfile(companyId, connectorType);

            var result = ConnectorRepository.SetTransferApproval(companyId, userId, connector.ConnectorId, true);
            Assert.True(result.Successful);

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetImportFileTypesTest()
        {
            var companyId = 101025; // Invacare Corporation
            var connectorType = ConnectorType.Broker;
            //var connectorInterfaceType = ConnectorInterfaceType.BDBI;
            var connector = ConnectorRepository.GetConnectorCompanyProfile(companyId, connectorType);

            var result = ConnectorRepository.GetImportFileTypes(companyId, connector.ConnectorId);
            Assert.NotEmpty(result);

        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void ImportFileTest()
        {
            var companyId = 101025; // Invacare Corporation
            var connectorType = ConnectorType.Broker;
            //var connectorInterfaceType = ConnectorInterfaceType.BDBI;
            var userId = SessionScaffolder.GetUserId("ENGR");
            var connector = ConnectorRepository.GetConnectorCompanyProfile(companyId, connectorType);
            var fileId = 57480; // Tax Payment Method Election Feedback
            var file = new byte[100]; // dummy file

            var result = ConnectorRepository.ImportFile(companyId, userId, connector, fileId, file);
            Assert.True(result.Successful);
            Assert.True(result.CreatedIds.First() > 0);

        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateBrokerConnectorProfileTest()
        {
            var companyId = 101025; // Invacare Corporation
            var connectorType = ConnectorType.Broker;
            //var connectorInterfaceType = ConnectorInterfaceType.BDBI;
            var userId = SessionScaffolder.GetUserId("ENGR");

            var profile = ConnectorRepository.GetConnectorCompanyProfile(companyId, connectorType);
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

                var result = ConnectorRepository.UpdateConnectorCompanyProfile(companyId, userId, connectorType, profile);
                Assert.True(result.Successful);

                var reload = ConnectorRepository.GetConnectorCompanyProfile(companyId, connectorType);
                Assert.Equal("footest",reload.ConnectorClientId);
                Assert.NotEmpty(reload.ConnectorDataFilters);
                var reloadFilter = reload.ConnectorDataFilters.FirstOrDefault(x => x.Name == "blah");
                Assert.NotNull(reloadFilter);
                Assert.Equal(filter.FilterCategory,reloadFilter.FilterCategory);
                Assert.Equal(filter.FilterType, reloadFilter.FilterType);
                Assert.Equal(filter.IsEnabled, reloadFilter.IsEnabled);
                Assert.Equal(null, reloadFilter.StartDate);
                Assert.Equal(null, reloadFilter.EndDate);
                Assert.Equal(profile.ConnectorDataFilters.Count, reloadFilter.SelectedValues.Count);
                Assert.True(reloadFilter.SelectedValues.Any(x => x == "moo"));
                Assert.True(reloadFilter.SelectedValues.Any(x => x == "cow"));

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
            var companyId = 101025; // Invacare Corporation
            var transferId = 20246;
            var connectorFileId = 26;

            var errs = ConnectorRepository.GetTransferErrors(companyId, transferId, connectorFileId, ConnectorType.Broker);
            Assert.NotEmpty(errs);

        }

    }
}
