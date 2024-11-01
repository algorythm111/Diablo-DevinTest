using EM.BusinessLogic.Interfaces.Logi;
using EM.BusinessLogic.Reports;
using EM.BusinessLogic.Services.Logi;
using EM.BusinessLogic.Users;
using EM.DTO.Logi;
using EM.LogiServices.Common;
using EM.Services.Controllers.LogiApiControllers;
using EM.Services.Providers;
using EM.Tests.APIControllerTests;
using EM.Tests.Fixtures;
using NSubstitute;
using NSubstitute.Core;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Script.Serialization;
using System.Web.Security;
using Xunit;

namespace EM.Tests.LogiAPIControllerTests
{
    public class LogiAccountControllerTest : BaseTest
    {
        private readonly ILogiAccountService _logiAccountService;
        private readonly ISessionProvider _sessionProvider;
        private readonly ILogiAPIUserSessionManagement _logiAPIUserSessionManagement;

        public LogiAccountControllerTest()
        {
            AutomapperFixture.Initialize();
            _logiAccountService = Substitute.For<ILogiAccountService>();
            _sessionProvider = Substitute.For<ISessionProvider>();
            _logiAPIUserSessionManagement = Substitute.For<ILogiAPIUserSessionManagement>();
        }
        [Trait("TestCategory", "IntegrationTest")]
        [Fact]
        public async Task AccountGetAccountSessionSuccessTest()
        {
            //Arrange
            var ctrl = CreateCtrlInstance(_logiAccountService, _sessionProvider, _logiAPIUserSessionManagement, "Session1234");
            _logiAccountService.AccountSession(Arg.Any<LogiAccountDto>()).Returns(new LogiAPIResponseDTO<string>()
            {
                IsSuccess = true,
                Result = "123"
            });

            //Act
            var response = await ctrl.LogiAccountSession();
            var Jconverter = new JavaScriptSerializer();
            var responseData = (dynamic)Jconverter.DeserializeObject(await ParseResponseData(response));

            //Assert
            Assert.NotNull(response);
            Assert.Equal("Session1234", responseData["Data"]);
            Assert.Equal("OK", response.ReasonPhrase);
        }

        [Trait("TestCategory", "IntegrationTest")]
        [Fact]
        public async Task AccountControllerFail()
        {
            //Arrange

            var ctrl = CreateCtrlInstance(_logiAccountService, _sessionProvider, _logiAPIUserSessionManagement);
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
        [Fact]
        public async Task LogiAccountSessionTokenSuccess()
        {
            //Arrange
            var ctrl = CreateCtrlInstance(_logiAccountService, _sessionProvider, _logiAPIUserSessionManagement);


            var returnValues = new Dictionary<string, string>();
            returnValues.Add("LogiSessionId", "SessionId-1234");
            returnValues.Add("LogiSessionToken","SessionToken123");
            _logiAccountService.AccountSessionToken(Arg.Any<LogiAccountDto>(), Arg.Any<string>()).Returns(new LogiAPIResponseDTO<IDictionary<string, string>>()
            {
                IsSuccess = true,
                Result = returnValues
            });

            //Act
            var result = await ctrl.LogiAccountSessionToken();
            var logisessionid = HttpContext.Current.Items["LogiSessionId"];
            //Assert
            Assert.NotNull(result);
            Assert.Equal("OK", result.ReasonPhrase);
        }
        //(Skip = "Used for testing api only.")
        [Trait("TestCategory", "IntegrationTest")]
        [Fact]
        public async Task LogiAccountSessionTokenFail()
        {
            //Arrange

            var ctrl = CreateCtrlInstance(_logiAccountService, _sessionProvider, _logiAPIUserSessionManagement);
            var returnValues = new Dictionary<string, string>();
            returnValues.Add("LogiSessionId", "SessionId-1234");
            returnValues.Add("LogiSessionToken", "SessionToken123");

            _logiAccountService.AccountSessionToken(Arg.Any<LogiAccountDto>(), Arg.Any<string>()).Returns(new LogiAPIResponseDTO<IDictionary<string, string>>()
            {
                IsSuccess = false,
                Result = returnValues,
                ValidationMessages = new List<string> { "Failed" }
            });

            //Act
            var result = await ctrl.LogiAccountSessionToken();

            //Assert
            Assert.NotNull(result);
            Assert.Equal("Bad Request", result.ReasonPhrase);
        }

        [Trait("TestCategory", "IntegrationTest")]
        [Fact]
        public async Task LogiDataDiscoveryTokenSuccess()
        {
            //Arrange
            var ctrl = CreateCtrlInstance(_logiAccountService, _sessionProvider, _logiAPIUserSessionManagement);
            var returnValues = new Dictionary<string, string>();

            _logiAccountService.DataDiscoveryToken(Arg.Any<LogiAccountDto>()).Returns(new LogiAPIResponseDTO<IDictionary<string, string>>()
            {
                IsSuccess = true,
                Result = returnValues
            });

            //Act
            var result = await ctrl.LogiDataDiscoveryToken();

            //Assert
            Assert.NotNull(result);
            Assert.Equal("OK", result.ReasonPhrase);
        }

        [Trait("TestCategory", "IntegrationTest")]
        [Fact]
        public async Task LogiDataDiscoveryTokenFail()
        {
            //Arrange

            var ctrl = CreateCtrlInstance(_logiAccountService, _sessionProvider, _logiAPIUserSessionManagement);
            var returnValues = new Dictionary<string, string>();

            _logiAccountService.DataDiscoveryToken(Arg.Any<LogiAccountDto>()).Returns(new LogiAPIResponseDTO<IDictionary<string, string>>()
            {
                IsSuccess = false,
                Result = returnValues
            });

            //Act
            var result = await ctrl.LogiDataDiscoveryToken();

            //Assert
            Assert.NotNull(result);
            Assert.Equal("Bad Request", result.ReasonPhrase);
        }


        [Trait("TestCategory", "UnitTest")]
        [Fact]
        public async Task Test_KeepAliveLogiSession()
        {
            //Arrange
            var ctrl = CreateCtrlInstance(_logiAccountService, _sessionProvider, _logiAPIUserSessionManagement);
            _logiAPIUserSessionManagement.KeepAlive(Arg.Any<string>())
                .Returns(new LogiAPIResponseDTO<bool> { IsSuccess = true, Result = true, StatusCode = System.Net.HttpStatusCode.OK });
            //Act
            var response = await ctrl.KeepAliveLogiSession();
            var Jconverter = new JavaScriptSerializer();
            var responseData = (dynamic)Jconverter.DeserializeObject(await ParseResponseData(response));

            //Assert
            Assert.NotNull(response);
            Assert.NotNull(responseData);
            Assert.Equal("OK", response.ReasonPhrase);
        }

        private static LogiAccountController CreateCtrlInstance(ILogiAccountService logiAccountService, ISessionProvider sessionProvider, ILogiAPIUserSessionManagement logiAPIUserSessionManagement, string logiSessionId = "")
        {
            var req = new System.Net.Http.HttpRequestMessage();
            var ctrl = new LogiAccountController(logiAccountService, sessionProvider, logiAPIUserSessionManagement)
            {
                Request = req,
                Configuration = new HttpConfiguration(),

            };
            ctrl.Request.Properties.Add("SessionVars", new SessionValues { LogiSessionId = logiSessionId, SUID = "dfshsd" });

            HttpContext.Current = new HttpContext(
            new HttpRequest("", "http://tempuri.org", ""),
            new HttpResponse(new StringWriter())
            );

            return ctrl;
        }

        private  async Task<string> ParseResponseData(HttpResponseMessage response)
        {
           return  await response.Content.ReadAsStringAsync();
        }
    }
}
