using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using AutoFixture;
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
using Xunit;

namespace EM.Tests.APIControllerTests
{
    public class ConnectorControllerTests : BaseTest
    {
        private const int TestCompanyId = 153600;
        private const int TestRoleId = 22;
        private readonly ConnectorController _controller;
        private readonly string _suid;
        private readonly int _userId;
        private readonly Fixture _fixture;
        private readonly IConnectorRepository _connectorRepository;
        private readonly IConnectorValidationRepository _connectorValidationRepository;
        

        public ConnectorControllerTests()
        {
            AutomapperFixture.Initialize();
            _fixture = AutoFixtureHelper.GetFixture();
            var setup = SessionScaffolder;
            _suid = setup.DirectSessionGeneration(DefaultUser);
            _userId = setup.GetUserIdBySuid(_suid);
            setup.Setup(_suid, TestRoleId.ToInt(), TestCompanyId.ToInt());
            SessionScaffolder.Setup(_suid, TestRoleId.ToInt(), TestCompanyId.ToInt());
            var context = new ContextGenerator().GenerateControllerContext(_suid);
            _connectorRepository = Substitute.For<IConnectorRepository>();
            _connectorValidationRepository = Substitute.For<IConnectorValidationRepository>();
            _controller = new ConnectorController(_connectorRepository, _connectorValidationRepository) { ControllerContext = context };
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

            //ACT
            var result = _controller.UpdateFilesTransferMode(connectorId, dto);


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

            //ACT
            var result = _controller.UpdateFilesTransferMode(connectorId, dto);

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

            //ACT
            var result = _controller.UpdateFilesTransferMode(connectorId, dto);

            //ASSERT
            Assert.Equal(HttpStatusCode.InternalServerError, result.StatusCode);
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

            //ACT
            var result = _controller.EnableDisableFiles(connectorId, dto);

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

            //ACT
            var result = _controller.EnableDisableFiles(connectorId, dto);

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

            //ACT
            var result = _controller.EnableDisableFiles(connectorId, dto);

            //ASSERT
            Assert.Equal(HttpStatusCode.BadRequest, result.StatusCode);
            Assert.False(result.IsSuccessStatusCode);

            SessionScaffolder.CleanupSession(_suid);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void EnableDisableFiles_ExceptionHandling()
        {
            //ARRANGE
            var connectorId = 123;
            var dto = _fixture.Build<ConnectorCompanyEnabledFilesDTO>().With(x => x.TransferTypeCode, "P").Create();
            _connectorRepository.EnableDisableCompanyFiles(connectorId, TestCompanyId, dto.TransferTypeCode, _userId, dto.FileIds)
                .Returns(x => throw new Exception());

            //ACT
            var result = _controller.EnableDisableFiles(connectorId, dto);

            //ASSERT
            Assert.Equal(HttpStatusCode.InternalServerError, result.StatusCode);
            var errorContent = result.Content.ReadAsAsync<ISaveResult>().Result;
            Assert.Equal("There was an error enabling/disabling connector company files.", errorContent.Errors[0]);

            SessionScaffolder.CleanupSession(_suid);
        }

    }
}
