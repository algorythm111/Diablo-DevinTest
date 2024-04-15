using EM.BusinessLogic.FieldLevelRestriction;
using EM.BusinessLogic.Interfaces.Services;
using EM.DTO.FieldLevelRestriction;
using EM.Services.Controllers;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http.Hosting;
using System.Web.Http;
using Xunit;

namespace EM.Tests.APIControllerTests
{
    public class FieldLevelRestrictionMaskingControllerTest
    {
        [Fact]
        public void CreateMaskEntity_Returns_Ok()
        {
            // Arrange
            var mockService = new Mock<IFieldLevelRestrictionMaskingService>();
            var controller = new FieldLevelRestrictionMaskingController(mockService.Object);

            // Mock SessionVars
            controller.Request = new HttpRequestMessage();
            controller.Request.Properties.Add(HttpPropertyKeys.HttpConfigurationKey, new HttpConfiguration());
            controller.Request.Properties[HttpPropertyKeys.HttpConfigurationKey] = new HttpConfiguration();

            // Create fake mask entity as needed
            var fakeMaskEntity = new MaskEntitiesDTO
            {
                MaskId = 1,
                MaskName = "TestMask",
                CompanyId = 1,
                // Add other properties as needed
            };

            // Act
            var response = controller.CreateMaskEntity(fakeMaskEntity);

            // Assert
            Assert.NotNull(response);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task GetMaskEntitiesAsync_Returns_Ok()
        {
            // Arrange
            var mockService = new Mock<IFieldLevelRestrictionMaskingService>();
            var controller = new FieldLevelRestrictionMaskingController(mockService.Object);

            // Initialize controller's Request property with a new HttpRequestMessage
            var request = new HttpRequestMessage();
            var config = new HttpConfiguration();
            controller.Request = request;
            controller.Request.Properties[HttpPropertyKeys.HttpConfigurationKey] = config;

            // Mock successful service call returning an empty list
            //mockService.Setup(service => service.GetMaskEntitiesAsync(It.IsAny<int>())).ReturnsAsync(new List<MaskEntitiesResult>());

            // Act
            var response = await controller.GetMaskEntitiesAsync();

            // Assert
            Assert.NotNull(response);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task GetMaskEntitiesAsync_Returns_BadRequest_On_Service_Failure()
        {
            // Arrange
            var mockService = new Mock<IFieldLevelRestrictionMaskingService>();
            var controller = new FieldLevelRestrictionMaskingController(mockService.Object);

            // Initialize controller's Request property with a new HttpRequestMessage
            var request = new HttpRequestMessage();
            var config = new HttpConfiguration();
            controller.Request = request;
            controller.Request.Properties[HttpPropertyKeys.HttpConfigurationKey] = config;

            // Mock service call to throw an exception
            mockService.Setup(service => service.GetMaskEntitiesAsync(It.IsAny<int>())).ThrowsAsync(new Exception("Mock exception"));

            // Act
            var response = await controller.GetMaskEntitiesAsync();

            // Assert
            Assert.NotNull(response);
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }
        [Fact]
        public async Task GetMaskMembers_Returns_Ok()
        {
            // Arrange
            var mockService = new Mock<IFieldLevelRestrictionMaskingService>();
            var controller = new FieldLevelRestrictionMaskingController(mockService.Object);
            var maskId = 123;

            // Mocking HttpRequestMessage
            controller.Request = new HttpRequestMessage();

            // Mocking HttpConfiguration
            controller.Request.Properties[System.Web.Http.Hosting.HttpPropertyKeys.HttpConfigurationKey] = new System.Web.Http.HttpConfiguration();

            // Act
            var response = await controller.GetMaskMembers(maskId);

            // Assert
            Assert.NotNull(response);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task SaveMasking_Returns_Ok()
        {
            // Arrange
            var mockService = new Mock<IFieldLevelRestrictionMaskingService>();
            var controller = new FieldLevelRestrictionMaskingController(mockService.Object);
            var maskingDTO = new SaveMaskingDTO();

            // Mocking HttpRequestMessage
            controller.Request = new HttpRequestMessage();

            // Mocking HttpConfiguration
            controller.Request.Properties[System.Web.Http.Hosting.HttpPropertyKeys.HttpConfigurationKey] = new System.Web.Http.HttpConfiguration();

            // Act
            var response = await controller.SaveMasking(maskingDTO);

            // Assert
            Assert.NotNull(response);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }
    }
}
