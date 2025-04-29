using AutoFixture;
using EM.BusinessLogic.Connectors;
using EM.BusinessLogic.Connectors.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using EM.DTO.Connectors;
using EM.Entities.Results;
using EM.Services.Controllers;
using EM.Tests.Fixtures;
using EM.Tests.Helpers;
using EM.Utilities.Extensions;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using Xunit;

namespace EM.Tests.APIControllerTests
{
    public class ConnectorControllerTests : BaseTest
    {
        private const int TestCompanyId = 153600;
        private const int TestRoleId = 22;
        private string _suid;
        private int _userId;
        private readonly Fixture _fixture;
        private readonly IConnectorRepository _connectorRepository;
        private readonly IConnectorValidationRepository _connectorValidationRepository;


        public ConnectorControllerTests()
        {
            AutomapperFixture.Initialize();
            _fixture = AutoFixtureHelper.GetFixture();

            _connectorRepository = Substitute.For<IConnectorRepository>();
            _connectorValidationRepository = Substitute.For<IConnectorValidationRepository>();
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateConnectorFilesTransferMode_OKStatus()
        {
            //ARRANGE
            var connectorId = 123;
            var dto = _fixture.Build<CompanyFileTransferModeDTO>()
                .Create();
            var expected = new SaveResult(3);
            _connectorRepository.UpdateConnectorFilesTransferMode(connectorId, TestCompanyId, _userId, dto)
                .Returns(expected);
            var sut = GenerateConnectorController(true);

            //ACT
            var result = sut.UpdateFilesTransferMode(connectorId, dto);

            //ASSERT
            Assert.NotNull(result);
            Assert.Equal(HttpStatusCode.OK, result.StatusCode);

            SessionScaffolder.CleanupSession(_suid);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateFilesTransferMode_UnsuccessfulResponse()
        {
            //ARRANGE
            var connectorId = 123;
            var dto = _fixture.Build<CompanyFileTransferModeDTO>().Create();
            var expected = new SaveResult(3);
            _connectorRepository.UpdateConnectorFilesTransferMode(-1, TestCompanyId, _userId, dto)
                .Returns(expected);
            var sut = GenerateConnectorController(true);

            //ACT
            var result = sut.UpdateFilesTransferMode(connectorId, dto);

            //ASSERT
            Assert.Equal(HttpStatusCode.BadRequest, result.StatusCode);
            Assert.False(result.IsSuccessStatusCode);

            SessionScaffolder.CleanupSession(_suid);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateFilesTransferMode_HandlingException()
        {
            //ARRANGE
            var connectorId = 123;
            var dto = _fixture.Build<CompanyFileTransferModeDTO>()
                .Create();
            _connectorRepository.UpdateConnectorFilesTransferMode(connectorId, TestCompanyId, _userId, dto)
                .Returns(x => throw new Exception());
            var sut = GenerateConnectorController(true);

            //ACT
            var result = sut.UpdateFilesTransferMode(connectorId, dto);

            //ASSERT
            Assert.Equal(HttpStatusCode.BadRequest, result.StatusCode);
            var errorContent = result.Content.ReadAsAsync<ISaveResult>().Result;
            Assert.Equal("There was an error enabling/disabling connector company files.", errorContent.Errors[0]);

            SessionScaffolder.CleanupSession(_suid);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void EnableDisableFiles_SuccessfulResponse()
        {
            //ARRANGE
            var connectorId = 123;
            var dto = _fixture.Build<ConnectorCompanyEnabledFilesDTO>().With(x => x.TransferTypeCode, "ALL").Create();
            var expected = new SaveResult(3);
            _connectorRepository.EnableDisableCompanyFiles(connectorId, TestCompanyId, dto.TransferTypeCode, _userId, dto.FileIds)
                .Returns(expected);
            var sut = GenerateConnectorController(true);

            //ACT
            var result = sut.EnableDisableFiles(connectorId, dto);

            //ASSERT
            Assert.NotNull(result);
            Assert.Equal(HttpStatusCode.OK, result.StatusCode);

            SessionScaffolder.CleanupSession(_suid);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void EnableDisableFiles_InvalidTransferTypeCode()
        {
            //ARRANGE
            var connectorId = 123;
            var dto = _fixture.Build<ConnectorCompanyEnabledFilesDTO>().With(x => x.TransferTypeCode, "Invalid").Create();
            var expected = new SaveResult(3);
            _connectorRepository.EnableDisableCompanyFiles(connectorId, TestCompanyId, dto.TransferTypeCode, _userId, dto.FileIds)
                .Returns(expected);
            var sut = GenerateConnectorController(true);

            //ACT
            var result = sut.EnableDisableFiles(connectorId, dto);

            //ASSERT
            Assert.Equal(HttpStatusCode.BadRequest, result.StatusCode);
            Assert.False(result.IsSuccessStatusCode);

            SessionScaffolder.CleanupSession(_suid);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void EnableDisableFiles_UnsuccessfulResponse()
        {
            //ARRANGE
            var connectorId = 123;
            var dto = _fixture.Build<ConnectorCompanyEnabledFilesDTO>().With(x => x.TransferTypeCode, "P").Create();
            var expected = new SaveResult(3);
            _connectorRepository.EnableDisableCompanyFiles(connectorId, TestCompanyId, dto.TransferTypeCode, -1, dto.FileIds)
                .Returns(expected);
            var sut = GenerateConnectorController(true);

            //ACT
            var result = sut.EnableDisableFiles(connectorId, dto);

            //ASSERT
            Assert.Equal(HttpStatusCode.BadRequest, result.StatusCode);
            Assert.False(result.IsSuccessStatusCode);

            SessionScaffolder.CleanupSession(_suid);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public async Task UpdateCompanyProfileForConnector_SuccessfulResponse()
        {
            //ARRANGE
            var connectorCompanyId = _fixture.Create<int>();
            var dto = _fixture.Build<ConnectorCompanyBrokerProfileDTO>()
                .With(x => x.ConnectorInterfaceType, "BDBI")
                .With(x => x.TaxLookupLocation, "Residence")
                .With(x => x.FileNameCompanyIdentifier, "TestFile")
                .Without(x => x.ConnectorDataFilters)
                .Without(x => x.ExportFileDefinitions).Create();
            var saveResult = new SaveResult() { RecordsChanged = _fixture.Create<int>() };

            _connectorValidationRepository.IsUniqueFileNameCompanyIdentifier("TestFile", 0).Returns(true);
            _connectorRepository.UpdateConnectorCompanyProfile(0, 0, ConnectorType.Broker, Arg.Any<ConnectorCompanyProfile>()).Returns(saveResult);
            var sut = GenerateConnectorController(false);

            //ACT
            var result = sut.UpdateCompanyProfileForConnector(connectorCompanyId, dto);

            //ASSERT
            var actual = await result.Content.ReadAsAsync<ISaveResult>();
            Assert.Equal(saveResult, actual);
            Assert.True(result.IsSuccessStatusCode);
            Assert.Equal(HttpStatusCode.OK, result.StatusCode);
            _connectorValidationRepository.Received(1).IsUniqueFileNameCompanyIdentifier(Arg.Any<string>(), Arg.Any<int>());
            _connectorRepository.Received(1).UpdateConnectorCompanyProfile(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<ConnectorType>(), Arg.Any<ConnectorCompanyProfile>());
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public async Task UpdateCompanyProfileForConnector_UnsuccessfulResponse()
        {
            //ARRANGE
            var connectorCompanyId = _fixture.Create<int>();
            var dto = _fixture.Build<ConnectorCompanyBrokerProfileDTO>()
                .With(x => x.ConnectorInterfaceType, "BDBI")
                .With(x => x.TaxLookupLocation, "Residence")
                .With(x => x.FileNameCompanyIdentifier, "TestFile")
                .Without(x => x.ConnectorDataFilters)
                .Without(x => x.ExportFileDefinitions).Create();
            var sut = GenerateConnectorController(false);

            //ACT
            var result = sut.UpdateCompanyProfileForConnector(connectorCompanyId, dto);

            //ASSERT
            var actual = await result.Content.ReadAsAsync<ISaveResult>();
            Assert.False(result.IsSuccessStatusCode);
            Assert.Equal(HttpStatusCode.BadRequest, result.StatusCode);
            _connectorValidationRepository.Received(1).IsUniqueFileNameCompanyIdentifier(Arg.Any<string>(), Arg.Any<int>());
            _connectorRepository.Received(0).UpdateConnectorCompanyProfile(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<ConnectorType>(), Arg.Any<ConnectorCompanyProfile>());
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public async Task EnableDisableFiles_SuccessfulResponseValidTransferTypeCode()
        {
            //ARRANGE
            var connectorId = _fixture.Create<int>();
            var dto = _fixture.Build<ConnectorCompanyEnabledFilesDTO>()
                .With(x => x.TransferTypeCode, "G")
            .Create();
            var saveResult = new SaveResult() { RecordsChanged = _fixture.Create<int>() };
            _connectorRepository.EnableDisableCompanyFiles(connectorId, 0, "G", 0, Arg.Any<int[]>()).Returns(saveResult);
            var sut = GenerateConnectorController(false);

            //ACT
            var result = sut.EnableDisableFiles(connectorId, dto);

            //ASSERT
            var actual = await result.Content.ReadAsAsync<ISaveResult>();
            Assert.Equal(saveResult, actual);
            Assert.True(result.IsSuccessStatusCode);
            Assert.Equal(HttpStatusCode.OK, result.StatusCode);
            _connectorRepository.Received(1).EnableDisableCompanyFiles(connectorId, 0, "G", 0, Arg.Any<int[]>());
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public async Task EnableDisableFiles_UnsuccessfulResponseFromRepo()
        {
            //ARRANGE
            var connectorId = _fixture.Create<int>();
            var dto = _fixture.Build<ConnectorCompanyEnabledFilesDTO>()
                .With(x => x.TransferTypeCode, "G")
            .Create();
            var saveResult = new SaveResult() { Errors = new List<string>() { "Error from repo" } };
            _connectorRepository.EnableDisableCompanyFiles(connectorId, 0, "G", 0, Arg.Any<int[]>()).Returns(saveResult);
            var sut = GenerateConnectorController(false);

            //ACT
            var result = sut.EnableDisableFiles(connectorId, dto);

            //ASSERT
            var actual = await result.Content.ReadAsAsync<ISaveResult>();
            Assert.Equal(saveResult, actual);
            Assert.False(result.IsSuccessStatusCode);
            Assert.Equal(HttpStatusCode.BadRequest, result.StatusCode);
            _connectorRepository.Received(1).EnableDisableCompanyFiles(connectorId, 0, "G", 0, Arg.Any<int[]>());
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public async Task EsppExportNowByFileId_SuccessfulResponse()
        {
            //ARRANGE
            var brokerId = _fixture.Create<int>();
            var exportType = "K";
            var asOdDate = _fixture.Create<DateTime>();
            var includePrevious = _fixture.Create<bool>();
            var startDate = _fixture.Create<DateTime>();
            var endDate = _fixture.Create<DateTime>();
            var fileIds = _fixture.CreateMany<int>().ToList();
            var connectorCompanyProfile = _fixture.Create<ConnectorCompanyProfile>();
            var saveResult = new SaveResult() { RecordsChanged = _fixture.Create<int>() };

            _connectorRepository.GetConnectorCompanyProfile(0, ConnectorType.Broker).Returns(connectorCompanyProfile);
            _connectorRepository.ExportDataByFileIds(fileIds, 0, ExportType.ToBroker, connectorCompanyProfile.ConnectorId, brokerId, 0, asOdDate, includePrevious, startDate, endDate)
                .Returns(saveResult);

            //ACT
            var sut = GenerateConnectorController(false);
            var result = sut.EsppExportNowByFileId(brokerId, exportType, asOdDate, includePrevious, startDate, endDate, fileIds);

            //ASSERT
            var actual = await result.Content.ReadAsAsync<ISaveResult>();
            Assert.Equal(saveResult, actual);
            Assert.True(result.IsSuccessStatusCode);
            Assert.Equal(HttpStatusCode.OK, result.StatusCode);
            _connectorRepository.Received(1).GetConnectorCompanyProfile(0, ConnectorType.Broker);
            _connectorRepository.Received(1).ExportDataByFileIds(fileIds, 0, ExportType.ToBroker, connectorCompanyProfile.ConnectorId, brokerId, 0, asOdDate, includePrevious, startDate, endDate);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public async Task EsppExportNowByFileId_UNSuccessfulResponseNoFieldIds()
        {
            //ARRANGE
            var brokerId = _fixture.Create<int>();
            var exportType = "K";
            var asOdDate = _fixture.Create<DateTime>();
            var includePrevious = _fixture.Create<bool>();
            var startDate = _fixture.Create<DateTime>();
            var endDate = _fixture.Create<DateTime>();
            var fileIds = new List<int>();
            var connectorCompanyProfile = _fixture.Create<ConnectorCompanyProfile>();


            //ACT
            var sut = GenerateConnectorController(false);
            var result = sut.EsppExportNowByFileId(brokerId, exportType, asOdDate, includePrevious, startDate, endDate, fileIds);

            //ASSERT
            var actual = await result.Content.ReadAsAsync<ISaveResult>();
            Assert.False(result.IsSuccessStatusCode);
            Assert.Equal(HttpStatusCode.BadRequest, result.StatusCode);
            Assert.Equal("No files are selected for export", actual.Errors[0]);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public async Task EnableDisableFiles_UnSuccessfulResponseInvalidTransferTypeCode()
        {
            //ARRANGE
            var connectorId = _fixture.Create<int>();
            var dto = _fixture.Build<ConnectorCompanyEnabledFilesDTO>().Create();

            var sut = GenerateConnectorController(false);

            //ACT
            var result = sut.EnableDisableFiles(connectorId, dto);

            //ASSERT
            var actual = await result.Content.ReadAsAsync<HttpError>();
            Assert.Equal("Incorrect transfer type code", actual.Message);
            Assert.False(result.IsSuccessStatusCode);
            Assert.Equal(HttpStatusCode.BadRequest, result.StatusCode);
        }


        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public async Task ScheduleEsppPurchaseCorrectionExport_SuccessfulResponse()
        {
            // ARRANGE  
            var asOfDate = _fixture.Create<DateTime?>();
            var connectorCompanyProfile = _fixture.Create<ConnectorCompanyProfile>();
            var exportType = "K";
            var purchaseDate = _fixture.Create<DateTime?>();
            var ticker = _fixture.Create<string>();
            var connectorCompanyFile = _fixture.Build<ConnectorCompanyFile>()
                .With(x => x.ConnectorCompanyFileId, _fixture.Create<int>())
                .Create();
            var saveResult = new SaveResult() { RecordsChanged = _fixture.Create<int>() };

            _connectorRepository.GetConnectorCompanyProfile(0, ConnectorType.Broker).Returns(connectorCompanyProfile);

            _connectorRepository.GetConnectorCompanyFiles(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
                .Returns(new List<ConnectorCompanyFile> { connectorCompanyFile });

            _connectorRepository.ScheduleEsppPurchaseExport(
                Arg.Any<int>(),
                Arg.Any<int>(),
                Arg.Any<int>(),
                ExportType.ToBroker,
                Arg.Any<int>(),
                Arg.Any<DateTime>(),
                Arg.Any<DateTime>(),
                Arg.Any<string>(),
                Arg.Any<CancellationToken>()
            ).Returns(saveResult);

            var sut = GenerateConnectorController(false);

            // ACT  
            var result = await sut.ScheduleEsppPurchaseCorrectionExport(asOfDate, exportType, purchaseDate, ticker, CancellationToken.None);

            // ASSERT  
            Assert.NotNull(result);
            var actual = await result.Content.ReadAsAsync<ISaveResult>();
            Assert.Equal(HttpStatusCode.OK, result.StatusCode);
            Assert.Equal(saveResult.RecordsChanged, actual.RecordsChanged);
            Assert.Empty(actual.Errors);
        }

      
        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public async Task ScheduleEsppPurchaseCorrectionExport_MissingTicker()
        {
            // ARRANGE  
            var asOfDate = _fixture.Create<DateTime?>();
            var exportType = "K";
            var purchaseDate = _fixture.Create<DateTime?>();
            string ticker = null;
            var sut = GenerateConnectorController(false);

            // ACT  
            var result = await sut.ScheduleEsppPurchaseCorrectionExport(asOfDate, exportType, purchaseDate, ticker, CancellationToken.None);

            // ASSERT  
            var actual = await result.Content.ReadAsAsync<ISaveResult>();
            Assert.Equal(HttpStatusCode.BadRequest, result.StatusCode);
            Assert.Equal("Ticker is required", actual.Errors[0]);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public async Task ScheduleEsppPurchaseCorrectionExport_MissingPurchaseDate()
        {
            // ARRANGE  
            var asOfDate = _fixture.Create<DateTime?>();
            var exportType = "K";
            DateTime? purchaseDate = null;
            var ticker = _fixture.Create<string>();
            var sut = GenerateConnectorController(false);

            // ACT  
            var result = await sut.ScheduleEsppPurchaseCorrectionExport(asOfDate, exportType, purchaseDate, ticker, CancellationToken.None);

            // ASSERT  
            var actual = await result.Content.ReadAsAsync<ISaveResult>();
            Assert.Equal(HttpStatusCode.BadRequest, result.StatusCode);
            Assert.Equal("Purchase Date is required", actual.Errors[0]);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public async Task ScheduleEsppPurchaseExport_SuccessfulResponse()
        {
            // ARRANGE  
            var connectorCompanyFileId = _fixture.Create<int?>();
            var asOfDate = _fixture.Create<DateTime?>();
            var exportType = "K";
            var purchaseDate = _fixture.Create<DateTime?>();
            var ticker = _fixture.Create<string>();
            var saveResult = new SaveResult() { RecordsChanged = _fixture.Create<int>() };
            var connectorCompanyProfile = _fixture.Create<ConnectorCompanyProfile>();

            _connectorRepository.GetConnectorCompanyProfile(0, ConnectorType.Broker).Returns(connectorCompanyProfile);
            _connectorRepository.IsConnectorCompanyFileIdExist(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<int>()).Returns(true);
            _connectorRepository.IsScheduledEsppPurchaseExportToBrokerAlreadyExist(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<DateTime>(), Arg.Any<CancellationToken>()).Returns(false);
            _connectorRepository.ScheduleEsppPurchaseExport(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<int>(), Arg.Any<ExportType>(), Arg.Any<int>(), asOfDate.Value, purchaseDate.Value, ticker, Arg.Any<CancellationToken>()).Returns(saveResult);

            var sut = GenerateConnectorController(false);

            // ACT  
            var result = await sut.ScheduleEsppPurchaseExport(connectorCompanyFileId, asOfDate, exportType, purchaseDate, ticker, CancellationToken.None);

            // ASSERT  
            var actual = await result.Content.ReadAsAsync<ISaveResult>();
            Assert.Equal(saveResult, actual);
            Assert.True(result.IsSuccessStatusCode);
            Assert.Equal(HttpStatusCode.OK, result.StatusCode);
            await _connectorRepository.Received(1).IsConnectorCompanyFileIdExist(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<int>());
            await _connectorRepository.Received(1).ScheduleEsppPurchaseExport(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<int>(), Arg.Any<ExportType>(), Arg.Any<int>(), asOfDate.Value, purchaseDate.Value, ticker, Arg.Any<CancellationToken>());
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public async Task ScheduleEsppPurchaseExport_AlreadyScheduledForToday()
        {
            // ARRANGE  
            var connectorCompanyFileId = _fixture.Create<int?>();
            var asOfDate = _fixture.Create<DateTime?>();
            var exportType = "K";
            var purchaseDate = _fixture.Create<DateTime?>();
            var ticker = _fixture.Create<string>();
            var saveResult = new SaveResult() { RecordsChanged = _fixture.Create<int>() };
            var connectorCompanyProfile = _fixture.Create<ConnectorCompanyProfile>();

            _connectorRepository.GetConnectorCompanyProfile(0, ConnectorType.Broker).Returns(connectorCompanyProfile);
            _connectorRepository.IsConnectorCompanyFileIdExist(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<int>()).Returns(true);
            _connectorRepository.IsScheduledEsppPurchaseExportToBrokerAlreadyExist(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<DateTime>(), Arg.Any<CancellationToken>()).Returns(true);
            _connectorRepository.ScheduleEsppPurchaseExport(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<int>(), Arg.Any<ExportType>(), Arg.Any<int>(), asOfDate.Value, purchaseDate.Value, ticker, Arg.Any<CancellationToken>()).Returns(saveResult);

            var sut = GenerateConnectorController(false);

            // ACT  
            var result = await sut.ScheduleEsppPurchaseExport(connectorCompanyFileId, asOfDate, exportType, purchaseDate, ticker, CancellationToken.None);
            
            // ASSERT  
            var actual = await result.Content.ReadAsAsync<ISaveResult>();
            Assert.False(result.IsSuccessStatusCode);
            Assert.Equal(HttpStatusCode.BadRequest, result.StatusCode);
            Assert.Equal("Another ESPP Purchase export is already scheduled for today", actual.Errors[0]);

        }


        private ConnectorController GenerateConnectorController(bool integrationTest)
        {
            var controllerContextGenerator = new ContextGenerator();
            var context = controllerContextGenerator.GenerateEmptyControllerContext();

            if (integrationTest)
            {
                var setup = SessionScaffolder;
                _suid = setup.DirectSessionGeneration(DefaultUser);
                _userId = setup.GetUserIdBySuid(_suid);
                setup.Setup(_suid, TestRoleId.ToInt(), TestCompanyId.ToInt());

                context = string.IsNullOrEmpty(_suid)
                    ? context
                    : controllerContextGenerator.GenerateControllerContext(_suid);

            }
            var controller = new ConnectorController(_connectorRepository, _connectorValidationRepository) { ControllerContext = context };

            return controller;
        }

    }
}
