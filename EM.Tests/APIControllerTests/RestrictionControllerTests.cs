using EM.BusinessLogic.Interfaces.Services;
using EM.DTO.FieldLevelRestriction;
using EM.Services.Controllers;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http.Hosting;
using System.Web.Http;
using Xunit;
using EM.BusinessLogic.Services;
using System.Runtime.CompilerServices;
using EM.BusinessLogic.FieldLevelRestriction;
using NSubstitute;
using EM.Tests.Fixtures;
using EM.Entities.Results;

namespace EM.Tests.APIControllerTests
{
    public class RestrictionControllerTests : BaseTest
    {
        private Mock<IRestrictionService> _mockService;
        private RestrictionController _controller;

        public RestrictionControllerTests()
        {
            AutomapperFixture.Initialize();
            _mockService = new Mock<IRestrictionService>();
        }

        private void SetupController()
        {
            _controller = new RestrictionController(_mockService.Object);

            // Mock SessionVars
            _controller.Request = new HttpRequestMessage();
            _controller.Request.Properties.Add(HttpPropertyKeys.HttpConfigurationKey, new HttpConfiguration());
            _controller.Request.Properties[HttpPropertyKeys.HttpConfigurationKey] = new HttpConfiguration();
        }

        [Fact]
        public async Task Save_Returns_Ok()
        {
            // Arrange
            SetupController();

            var request = new UserRestrictionRequestDTO
            {
                UserIds = new List<int>() { 1 },
                Restrictions = new List<RestrictionRequestDTO>() {
                    new RestrictionRequestDTO() {
                        Id = 1,
                        Type = DTO.FieldLevelRestriction.Enums.RestrictionType.ParticipantFieldMasking
                    }
                }
            };

            _mockService.Setup(service => service.SaveUserRestrictionAsync(It.IsAny<UserRestrictionsToSave>(), It.IsAny<int>(), It.IsAny<int>()))
                .ReturnsAsync(new SaveResult() { RecordsChanged = 1 });

            // Act
            var response = await _controller.Save(request);

            // Assert
            Assert.NotNull(response);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task Save_Returns_Failure()
        {
            // Arrange
            SetupController();

            var request = new UserRestrictionRequestDTO
            {
                UserIds = new List<int>() { },
                Restrictions = new List<RestrictionRequestDTO>() { }
            };

            _mockService.Setup(service => service.SaveUserRestrictionAsync(It.IsAny<UserRestrictionsToSave>(), It.IsAny<int>(), It.IsAny<int>()))
                .ReturnsAsync(new SaveResult() { RecordsChanged = 1 });

            // Act
            var response = await _controller.Save(request);

            // Assert
            Assert.NotNull(response);
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task GetUsers_Returns_Ok()
        {
            // Arrange
            SetupController();

            var request = new HttpRequestMessage();
            var config = new HttpConfiguration();
            _controller.Request = request;
            _controller.Request.Properties[HttpPropertyKeys.HttpConfigurationKey] = config;

            var users = new UserRestrictionsToGet() { UserId = 1, Name = "Smith", MaskId = 1, FilterId = 2, ReportRestrictionId = 3 };

            _mockService.Setup(service => service.GetUserRestrictionsAsync(It.IsAny<int>())).ReturnsAsync(new List<UserRestrictionsToGet>() { users });
            //.ThrowsAsync(new Exception("Mock exception"));

            // Act
            var response = await _controller.GetUsers();

            // Assert
            Assert.NotNull(response);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }
    }
}
