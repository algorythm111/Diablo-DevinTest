using EM.BusinessLogic.Interfaces.Logi;
using EM.DTO.Logi;
using EM.Services.Controllers.LogiApiControllers;
using EM.Tests.Fixtures;
using NSubstitute;
using System.Threading.Tasks;
using System.Web.Http;
using Xunit;

namespace EM.Tests.LogiAPIControllerTests
{
    public class LogiAccountControllerTest : BaseTest
    {
        private readonly ILogiAccountService _logiAccountService;
        public LogiAccountControllerTest()
        {
            AutomapperFixture.Initialize();
            _logiAccountService = Substitute.For<ILogiAccountService>();
        }
        [Trait("TestCategory", "IntegrationTest")]
        [Fact(Skip = "Used for testing api only.")]
        public async Task AccountControllerSuccess()
        {
            //Arrange
            var ctrl = CreateCtrlInstance(_logiAccountService);
            _logiAccountService.AccountSession(Arg.Any<LogiAccountDto>()).Returns(new LogiAPIResponseDTO<string>()
            {
                IsSuccess = true,
                Result = "123"
            });

            //Act
            var result = await ctrl.LogiAccountSession();

            //Assert
            Assert.NotNull(result);
            Assert.Equal("OK", result.ReasonPhrase);
        }

        [Trait("TestCategory", "IntegrationTest")]
        [Fact(Skip = "Used for testing api only.")]
        public async Task AccountControllerFail()
        {
            //Arrange

            var ctrl = CreateCtrlInstance(_logiAccountService);
            _logiAccountService.AccountSession(Arg.Any<LogiAccountDto>()).Returns(new LogiAPIResponseDTO<string>()
            {
                IsSuccess = false,
                Result = "Session not created"
            });

            //Act
            var result = await ctrl.LogiAccountSession();

            //Assert
            Assert.NotNull(result);
            Assert.Equal("Bad Request", result.ReasonPhrase);
        }
        [Trait("TestCategory", "IntegrationTest")]
        [Fact(Skip = "Used for testing api only.")]
        public async Task LogiAccountSessionTokenSuccess()
        {
            //Arrange
            var ctrl = CreateCtrlInstance(_logiAccountService);
            _logiAccountService.AccountSessionToken(Arg.Any<LogiAccountDto>()).Returns(new LogiAPIResponseDTO<string>()
            {
                IsSuccess = true,
                Result = "123"
            });

            //Act
            var result = await ctrl.LogiAccountSessionToken();

            //Assert
            Assert.NotNull(result);
            Assert.Equal("OK", result.ReasonPhrase);
        }
        [Trait("TestCategory", "IntegrationTest")]
        [Fact(Skip = "Used for testing api only.")]
        public async Task LogiAccountSessionTokenFail()
        {
            //Arrange

            var ctrl = CreateCtrlInstance(_logiAccountService);
            _logiAccountService.AccountSessionToken(Arg.Any<LogiAccountDto>()).Returns(new LogiAPIResponseDTO<string>()
            {
                IsSuccess = false,
                Result = "Session Token not created"
            });

            //Act
            var result = await ctrl.LogiAccountSessionToken();

            //Assert
            Assert.NotNull(result);
            Assert.Equal("Bad Request", result.ReasonPhrase);
        }

        [Trait("TestCategory", "IntegrationTest")]
        [Fact(Skip = "Used for testing api only.")]
        public async Task LogiDataDiscoveryTokenSuccess()
        {
            //Arrange
            var ctrl = CreateCtrlInstance(_logiAccountService);
            _logiAccountService.DataDiscoveryToken(Arg.Any<LogiAccountDto>()).Returns(new LogiAPIResponseDTO<string>()
            {
                IsSuccess = true,
                Result = "123"
            });

            //Act
            var result = await ctrl.LogiDataDiscoveryToken();

            //Assert
            Assert.NotNull(result);
            Assert.Equal("OK", result.ReasonPhrase);
        }

        [Trait("TestCategory", "IntegrationTest")]
        [Fact(Skip = "Used for testing api only.")]
        public async Task LogiDataDiscoveryTokenFail()
        {
            //Arrange

            var ctrl = CreateCtrlInstance(_logiAccountService);
            _logiAccountService.DataDiscoveryToken(Arg.Any<LogiAccountDto>()).Returns(new LogiAPIResponseDTO<string>()
            {
                IsSuccess = false,
                Result = "Data Discovery Token not created"
            });

            //Act
            var result = await ctrl.LogiDataDiscoveryToken();

            //Assert
            Assert.NotNull(result);
            Assert.Equal("Bad Request", result.ReasonPhrase);
        }


        private static LogiAccountController CreateCtrlInstance(ILogiAccountService logiAccountService)
        {
            var req = new System.Net.Http.HttpRequestMessage();
            var ctrl = new LogiAccountController(logiAccountService)
            {
                Request = req,
                Configuration = new HttpConfiguration()
            };
            return ctrl;
        }
    }
}
