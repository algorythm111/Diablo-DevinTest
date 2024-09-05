using System;
using System.Threading.Tasks;
using Xunit;
using NSubstitute;
using EM.DTO.Logi;
using EM.LogiServices.Account.Services;
using EM.LogiServices.Common;
using System.Xml.Linq;
using System.Collections.Generic;

namespace EM.Tests.LogiServiceTests
{
    [Trait("TestCategory", "UnitTest")]
    public class LogiApiSessionServiceTest
    {
        private readonly ILogiAPICallHelper _logiAPICallHelper;
        private readonly LogiApiSessionService _service;
        public readonly string LOGI_LOG_ON_ROUTE = "LogOn/";

        public LogiApiSessionServiceTest()
        {
            _logiAPICallHelper = Substitute.For<ILogiAPICallHelper>();
            _service = new LogiApiSessionService(_logiAPICallHelper);
        }

        [Fact]
        public async Task CreateLogOnToken_ShouldReturnSuccessfulResponse()
        {
            // Arrange
            var name = "TestUser";
            var adminCreds = ("test", "pwd");

            _logiAPICallHelper.GetLogiAdminCreds().Returns(adminCreds);
            _logiAPICallHelper.PostAsync<LogiLogOnTokenDTO, LogiLogOnTokenResponseDTO>(
                Arg.Any<LogiLogOnTokenDTO>(),
                Arg.Any<string>(),
                Arg.Any<Dictionary<string, IEnumerable<string>>>())
                .Returns(new LogiAPIResponseDTO<LogiLogOnTokenResponseDTO>
                {
                    IsSuccess = true,
                    Result = new LogiLogOnTokenResponseDTO { LogOnToken = new Guid() }
                });

            // Act
            var result = await _service.CreateLogOnToken(name);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Result);
        }

        [Fact]
        public async Task CreateUserSession_ShouldReturnSuccessfulResponse()
        {
            // Arrange
            var logOnTokenRequest = new LogOnTokenRequest
            {
                LogOnToken = "1234"
            };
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
            var name = "TestUser";
            var adminCreds = ("test", "pwd");

            var logOnTokenDto = new LogiLogOnTokenDTO
            {
                EffectiveAccountName = name,
                AccountName = adminCreds.Item1,
                Password = adminCreds.Item2,
                isWindowsLogOn = false
            };
            Dictionary<string, IEnumerable<string>> headers = new Dictionary<string, IEnumerable<string>>();
            headers["Content-Type"] = new List<string> { "application/json" };
            headers["Accept"] = new List<string> { "application/xml" };
            var expectedSessionId = "session123";

            _logiAPICallHelper.GetLogiAdminCreds().Returns(adminCreds);
            _logiAPICallHelper.GetAdminLoginToken(logOnTokenDto.AccountName, logOnTokenDto.Password)
                .Returns(expectedSessionId);

            // Act
            var result = await _service.GetAdminSession();

            // Assert
            Assert.Equal(expectedSessionId, result);
        }
    }
}
