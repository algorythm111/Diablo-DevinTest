using Xunit;
using Moq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http.Hosting;
using System.Web.Http;
using EM.BusinessLogic.Interfaces.Services;
using EM.DTO.FieldLevelRestriction;
using EM.Services.Controllers;
using System.Collections.Generic;
using System;
using EM.Entities.Results;
using EM.BusinessLogic.Interfaces.Logi;
using EM.Services.Providers;
using EM.DTO.Logi;

namespace EM.Tests.APIControllerTests
{
    public class FieldLevelRestrictionMaskingControllerTest
    {
        private Mock<IFieldLevelRestrictionMaskingService> _mockService;
        private Mock<ILogiAccountService> _logiAccountService;
        private Mock<ISessionProvider>  _sessionProvider;
        private FieldLevelRestrictionMaskingController _controller;

        public FieldLevelRestrictionMaskingControllerTest()
        {
            _mockService = new Mock<IFieldLevelRestrictionMaskingService>();
            _logiAccountService = new Mock<ILogiAccountService>();
            _sessionProvider = new Mock<ISessionProvider>();
        }

        private void SetupController()
        {
            _controller = new FieldLevelRestrictionMaskingController(_mockService.Object, _logiAccountService.Object, _sessionProvider.Object);

            // Mock SessionVars
            _controller.Request = new HttpRequestMessage();
            _controller.Request.Properties.Add(HttpPropertyKeys.HttpConfigurationKey, new HttpConfiguration());
            _controller.Request.Properties[HttpPropertyKeys.HttpConfigurationKey] = new HttpConfiguration();
        }

        [Fact]
        public void CreateMaskEntity_Returns_Ok()
        {
            // Arrange
            SetupController();

            var fakeMaskEntity = new MaskEntitiesDTO
            {
                MaskId = 1,
                MaskName = "TestMask",
                CompanyId = 1,
                // Add other properties as needed
            };

            // Act
            var response = _controller.CreateMaskEntity(fakeMaskEntity);

            // Assert
            Assert.NotNull(response);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task GetMaskEntitiesAsync_Returns_Ok()
        {
            // Arrange
            SetupController();

            var request = new HttpRequestMessage();
            var config = new HttpConfiguration();
            _controller.Request = request;
            _controller.Request.Properties[HttpPropertyKeys.HttpConfigurationKey] = config;

            // Act
            var response = await _controller.GetMaskEntitiesAsync();

            // Assert
            Assert.NotNull(response);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task GetMaskEntitiesAsync_Returns_BadRequest_On_Service_Failure()
        {
            // Arrange
            SetupController();

            // Mock service call to throw an exception
            _mockService.Setup(service => service.GetMaskEntitiesAsync(It.IsAny<int>())).ThrowsAsync(new Exception("Mock exception"));

            // Act
            var response = await _controller.GetMaskEntitiesAsync();

            // Assert
            Assert.NotNull(response);
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task GetMaskMembers_Returns_Ok()
        {
            // Arrange
            SetupController();

            var maskId = 123;

            _logiAccountService.Setup(service => service.AccountSession(It.IsAny<LogiAccountDto>()))
                .ReturnsAsync(new LogiAPIResponseDTO<string>());

            // Act
            var response = await _controller.GetMaskMembers(maskId);

            // Assert
            Assert.NotNull(response);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task SaveMasking_Returns_Ok()
        {
            // Arrange
            SetupController();

            var maskingDTO = new SaveMaskingDTO();

            // Act
            var response = await _controller.SaveMasking(maskingDTO);

            // Assert
            Assert.NotNull(response);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task DeleteMaskEntities_ValidMaskIds_Success()
        {
            // Arrange
            SetupController();

            var maskIds = new List<int> { 1, 2, 3 }; // Valid mask IDs
            var expectedResult = new SaveResult(); // Assuming success

            _mockService.Setup(x => x.DeleteMaskEntities(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<List<int>>()))
                       .ReturnsAsync(expectedResult);

            // Act
            var response = await _controller.DeleteMaskEntities(maskIds);

            // Assert
            Assert.NotNull(response);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }
    }
}
