using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;
using NSubstitute;
using EM.DTO.Logi;
using EM.LogiServices.Account.Services;
using EM.LogiServices.Common;
using System.IO;
using System.Web;

namespace EM.Tests.LogiServiceTests
{
    [Trait("TestCategory", "UnitTest")]
    public class LogiApiSessionServiceTest
    {
        private readonly ILogiAPICallHelper _logiAPICallHelper;
        private readonly ILogiAPIUserSessionManagement _logiAPIUserSessionManagement;
        private readonly LogiApiSessionService _service;
        private readonly string LOGI_GET_DATADISCOVERYTOKEN = "Session/DataDiscoveryToken/";
        private readonly string _testUserName = "TestUser";
        private readonly (string, string) AdminCreds = ("test", "pwd");

        public LogiApiSessionServiceTest()
        {
            _logiAPICallHelper = Substitute.For<ILogiAPICallHelper>();
            _service = new LogiApiSessionService(_logiAPICallHelper, _logiAPIUserSessionManagement);
            HttpContext.Current = new HttpContext(
            new HttpRequest("", "http://tempuri.org", ""),
            new HttpResponse(new StringWriter())
            );
        }

        [Fact]
        public async Task CreateLogOnToken_ShouldReturnSuccessfulResponse()
        {
            // Arrange
            var logOnTokenResponse = new LogiLogOnTokenResponseDTO { LogOnToken = Guid.NewGuid() };
            SetupLogiAPICallHelperForLogOnToken(AdminCreds, logOnTokenResponse);

            // Act
            var result = await _service.CreateLogOnToken(_testUserName);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Result);
        }

        [Fact]
        public async Task CreateUserSession_ShouldReturnSuccessfulResponse()
        {
            // Arrange
            var logOnTokenRequest = new LogOnTokenRequest { LogOnToken = "1234" };
            var expectedResponse = new LogiAPIResponseDTO<LogiLogOnResultDataDTO>
            {
                IsSuccess = true,
                Result = new LogiLogOnResultDataDTO { AdditionalDetails = "success", Message = "OK" }
            };
            _logiAPICallHelper.PostAsync<LogOnTokenRequest, LogiLogOnResultDataDTO>(
                Arg.Any<LogOnTokenRequest>(), LogiConstants.LOGI_LOG_ON_ROUTE)
                .Returns(expectedResponse);

            // Act
            var result = await _service.CreateUserSession(logOnTokenRequest);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(expectedResponse.Result, result.Result);
        }

        [Fact]
        public async Task GetAdminSession_ShouldReturnSessionId()
        {
            // Arrange
            var expectedSessionId = "session123";
            SetupLogiAPICallHelperForAdminSession(AdminCreds, expectedSessionId);

            // Act
            var result = await _service.GetAdminSession();

            // Assert
            Assert.Equal(expectedSessionId, result);
        }

        [Fact]
        public async Task GetDataDiscoveryToken_ShouldReturnToken()
        {
            // Arrange
            var sessionId = "testSessionId";
            var expectedToken = "token123";
            SetupDataDiscovery(expectedToken);

            // Act
            var result = await _service.GetDataDiscoveryToken(sessionId);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(expectedToken, result.Result);
        }

        private void SetupLogiAPICallHelperForLogOnToken((string, string) adminCreds, LogiLogOnTokenResponseDTO tokenResponse)
        {
            _logiAPICallHelper.GetLogiAdminCreds().Returns(adminCreds);
            _logiAPICallHelper.PostAsync<LogiLogOnTokenDTO, LogiLogOnTokenResponseDTO>(
                Arg.Any<LogiLogOnTokenDTO>(),
                Arg.Any<string>(),
                Arg.Any<Dictionary<string, IEnumerable<string>>>())
                .Returns(new LogiAPIResponseDTO<LogiLogOnTokenResponseDTO>
                {
                    IsSuccess = true,
                    Result = tokenResponse
                });
        }

        private void SetupLogiAPICallHelperForAdminSession((string, string) adminCreds, string sessionId)
        {
            _logiAPICallHelper.GetLogiAdminCreds().Returns(adminCreds);
            _logiAPICallHelper.GetAdminLoginToken(adminCreds.Item1, adminCreds.Item2)
                .Returns(sessionId);
        }

        private void SetupDataDiscovery(string sessionToken)
        {
            _logiAPICallHelper.GetAsync<string>(
                 LOGI_GET_DATADISCOVERYTOKEN, Arg.Any<Dictionary<string, IEnumerable<string>>>())
                 .Returns(new LogiAPIResponseDTO<string>
                 {
                     IsSuccess = true,
                     Result = sessionToken
                 });
        }
    }
}
