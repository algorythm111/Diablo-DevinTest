using EM.DTO.GlobalCacheContracts;
using EM.DTO.Logi;
using EM.DTO.Users;
using EM.Identity;
using EM.LogiServices.Common;
using EM.Tests.Fixtures;
using Microsoft.Extensions.Caching.Memory;
using Moq;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Xml.Linq;
using Xunit;

namespace EM.Tests.LogiAPIControllerTests
{
    public class LogiAPIUserSessionManagementTests : BaseTest
    {
        private readonly ILogiAPICallHelper _logiAPICallHelper;
        private readonly IEMSGlobalCache _emsGlobalCache;
        private readonly string _key = "EF629118A2DE549FB390680E26D85AFA";
        private string token;
        private Dictionary<string, IEnumerable<string>> headers;
        private const string ISVALIDSESSION_ROUTE = "Session/IsValid/";
        private const string KEEPALIVE_ROUTE = "Session/KeepAlive/";
        private const string GETSESSION_ROUTE = "Session/GetSession/";
        private const string DELETESESSION_ROUTE = "Session/Current/";
        private const string ADMINTOKEN = "ADMIN_TOKEN";

        public LogiAPIUserSessionManagementTests()
        {
            AutomapperFixture.Initialize();
            _logiAPICallHelper = Substitute.For<ILogiAPICallHelper>();
            _emsGlobalCache = Substitute.For<IEMSGlobalCache>();
            token = Guid.NewGuid().ToString();
            headers = new Dictionary<string, IEnumerable<string>>();
            headers[LogiConstants.AUTHORIZATION] = new string[] { $"{LogiConstants.BEARER} {token}" };
        }

        private static LogiAPIUserSessionManagement CreateLogiUserSessionManagementInstance(IEMSGlobalCache emsGlobalCache, ILogiAPICallHelper logiAPICallHelper, string keyValue)
        {
            var instance = new LogiAPIUserSessionManagement(emsGlobalCache, logiAPICallHelper);
            instance.SetKey = keyValue;
            return instance;
        }

        [Fact]
        public async Task DeleteUserSessionAsync_ShouldReturnSuccessResponse()
        {
            //Arrange
            _logiAPICallHelper.GetAuthHeader(token).Returns(headers);
            _logiAPICallHelper.GetAsync<bool>(DELETESESSION_ROUTE, headers).Returns(new LogiAPIResponseDTO<bool>()
            {
                IsSuccess = true,
                Result = true
            });

            var _logiUserManagementInstance = CreateLogiUserSessionManagementInstance(_emsGlobalCache, _logiAPICallHelper, _key);

            //Act
            var response = await _logiUserManagementInstance.DeleteUserSessionAsync(token);

            //Assert
            Assert.NotNull(response);
            Assert.True(response.IsSuccess);
            Assert.True(response.Result);
        }

        [Fact]
        public async Task DeleteUserSessionAsync_ShouldReturnFailureResponse()
        {
            //Arrange
            _logiAPICallHelper.GetAuthHeader(token).Returns(headers);
            _logiAPICallHelper.GetAsync<bool>(DELETESESSION_ROUTE, headers).Returns(new LogiAPIResponseDTO<bool>()
            {
                IsSuccess = false,
                Result = false
            });

            var _logiUserManagementInstance = CreateLogiUserSessionManagementInstance(_emsGlobalCache, _logiAPICallHelper, _key);

            //Act
            var response = await _logiUserManagementInstance.DeleteUserSessionAsync(token);

            //Assert
            Assert.NotNull(response);
            Assert.False(response.IsSuccess);
            Assert.False(response.Result);
        }

        [Fact]
        //Tests the flow when _memoryCache.TryGetValue doesn't returns a value
        public async Task GetAdminSessionTokenAsync_Case1Test()
        {
            //Arrange
            _emsGlobalCache.GetCacheValue<string>(ADMINTOKEN).Returns("");
            _emsGlobalCache.IsCacheExistsInDB(ADMINTOKEN).Returns(new EMSGlobalCacheDTO());
            _logiAPICallHelper.GetAdminLoginToken().Returns(token); 
            _logiAPICallHelper.GetAuthHeader(token).Returns(headers);
            _logiAPICallHelper.PostAsync<LogiGetSessionOptionsDTO, LogiSessionDataDTO>(Arg.Any<LogiGetSessionOptionsDTO>(), GETSESSION_ROUTE, headers)
                .Returns(new LogiAPIResponseDTO<LogiSessionDataDTO>()
                {
                    IsSuccess = true,
                    Result = new LogiSessionDataDTO()
                    {
                        ValidUntil = DateTime.UtcNow.AddMinutes(59),
                    }
                });
            var memoryCache = new MemoryCache(new MemoryCacheOptions());
            var _logiUserManagementInstance = CreateLogiUserSessionManagementInstance(_emsGlobalCache, _logiAPICallHelper, _key);

            //Act
            var response = _logiUserManagementInstance.GetAdminSessionIdAsync();

            //Assert
            Assert.NotNull(response);
            Assert.Equal(response.Result, token);
        }

        [Fact]
        //Tests the flow when _memoryCache.TryGetValue returns a value
        public async Task GetAdminSessionTokenAsync_Case2Test()
        {
            //Arrange
            _logiAPICallHelper.GetAdminLoginToken().Returns(token);
            var memoryCache = new MemoryCache(new MemoryCacheOptions());

            var cipherText  =SymmetricKeyEncryptDecrypt.EncryptString(_key,token);
            memoryCache.Set<string>("ADMIN_TOKEN", cipherText);
            _emsGlobalCache.GetCacheValue<string>(ADMINTOKEN).Returns(cipherText);
            var _logiUserManagementInstance = CreateLogiUserSessionManagementInstance(_emsGlobalCache, _logiAPICallHelper, _key);

            //Act
            var response = await _logiUserManagementInstance.GetAdminSessionIdAsync();

            //Assert
            Assert.NotNull(response);
            Assert.Equal(response, token);

        }

        [Fact]
        public async Task GetSessionDetailAsync_ShouldReturnSuccessResponse()
        { 
            //Arrange
            var id = Guid.NewGuid().ToString();
            var name = "Test";

            _logiAPICallHelper.GetAuthHeader(token).Returns(headers);
            _logiAPICallHelper.PostAsync<LogiGetSessionOptionsDTO, LogiSessionDataDTO>(Arg.Any<LogiGetSessionOptionsDTO>(), GETSESSION_ROUTE, headers)
                .Returns(new LogiAPIResponseDTO<LogiSessionDataDTO>()
                {
                    IsSuccess = true,
                    Result = new LogiSessionDataDTO()
                    {
                        AccountName = name,
                        AccountDisplayName = name,
                        AccountId = id
                    }
                });
            var _logiUserManagementInstance = CreateLogiUserSessionManagementInstance(_emsGlobalCache, _logiAPICallHelper, _key);

            //Act
            var response = await _logiUserManagementInstance.GetSessionDetailAsync(token);

            //Assert
            Assert.NotNull(response);
            Assert.True(response.IsSuccess);
            Assert.Equal(response.Result.AccountName, name);
            Assert.Equal(response.Result.AccountId, id);
        }

        [Fact]
        public async Task GetSessionDetailAsync_ShouldReturnFailureResponse()
        {
            //Arrange
            _logiAPICallHelper.GetAuthHeader(token).Returns(headers);
            _logiAPICallHelper.PostAsync<LogiGetSessionOptionsDTO, LogiSessionDataDTO>(Arg.Any<LogiGetSessionOptionsDTO>(), GETSESSION_ROUTE, headers)
                .Returns(new LogiAPIResponseDTO<LogiSessionDataDTO>()
                {
                    IsSuccess = false,
                });
            var _logiUserManagementInstance = CreateLogiUserSessionManagementInstance(_emsGlobalCache, _logiAPICallHelper, _key);

            //Act
            var response = await _logiUserManagementInstance.GetSessionDetailAsync(token);

            //Assert
            Assert.NotNull(response);
            Assert.False(response.IsSuccess);
            Assert.Null(response.Result);
        }

        [Fact]
        public async Task IsValidSessionAsync_ShouldReturnSuccessResponse()
        {
            //Arrange
            _logiAPICallHelper.GetAuthHeader(token).Returns(headers);
            _logiAPICallHelper.PostAsync<LogiIsSessionValidDTO, bool>(Arg.Any<LogiIsSessionValidDTO>(), ISVALIDSESSION_ROUTE, headers).
                Returns(new LogiAPIResponseDTO<bool>()
                {
                    IsSuccess = true,
                    Result = true
                });

            var _logiUserManagementInstance = CreateLogiUserSessionManagementInstance(_emsGlobalCache, _logiAPICallHelper, _key);

            //Act
            var response = await _logiUserManagementInstance.IsValidSessionAsync(token);

            //Assert
            Assert.NotNull(response);
            Assert.True(response.IsSuccess);
            Assert.True(response.Result);
        }

        [Fact]
        public async Task IsValidSessionAsync_ShouldReturnFailureResponse()
        {
            //Arrange
            _logiAPICallHelper.GetAuthHeader(token).Returns(headers);
            _logiAPICallHelper.PostAsync<LogiIsSessionValidDTO, bool>(Arg.Any<LogiIsSessionValidDTO>(), ISVALIDSESSION_ROUTE, headers).
                Returns(new LogiAPIResponseDTO<bool>()
                {
                    IsSuccess = false,
                    Result = false
                });

            var _logiUserManagementInstance = CreateLogiUserSessionManagementInstance(_emsGlobalCache, _logiAPICallHelper, _key);

            //Act
            var response = await _logiUserManagementInstance.IsValidSessionAsync(token);

            //Assert
            Assert.NotNull(response);
            Assert.False(response.IsSuccess);
            Assert.False(response.Result);
        }

        [Fact]
        public async Task KeepAlive_ShouldReturnSuccessResponse()
        {
            //Arrange
            _logiAPICallHelper.GetAuthHeader(token).Returns(headers);
            _logiAPICallHelper.PostAsync<LogiKeepAliveSessionOptionsDTO, bool>(Arg.Any<LogiKeepAliveSessionOptionsDTO>(), KEEPALIVE_ROUTE, headers)
                .Returns(new LogiAPIResponseDTO<bool>()
                {
                    IsSuccess = true,
                    Result = true
                });
            var _logiUserManagementInstance = CreateLogiUserSessionManagementInstance(_emsGlobalCache, _logiAPICallHelper, _key);

            //Act
            var response = await _logiUserManagementInstance.KeepAlive(token);

            //Assert
            Assert.NotNull(response);
            Assert.True(response.IsSuccess);
            Assert.True(response.Result);
        }

        [Fact]
        public async Task KeepAlive_ShouldReturnFailureResponse()
        {
            //Arrange
            _logiAPICallHelper.GetAuthHeader(token).Returns(headers);
            _logiAPICallHelper.PostAsync<LogiKeepAliveSessionOptionsDTO, bool>(Arg.Any<LogiKeepAliveSessionOptionsDTO>(), KEEPALIVE_ROUTE, headers)
                .Returns(new LogiAPIResponseDTO<bool>()
                {
                    IsSuccess = false,
                    Result = false
                });
            var _logiUserManagementInstance = CreateLogiUserSessionManagementInstance(_emsGlobalCache, _logiAPICallHelper, _key);

            //Act
            var response = await _logiUserManagementInstance.KeepAlive(token);

            //Assert
            Assert.NotNull(response);
            Assert.False(response.IsSuccess);
            Assert.False(response.Result);
        }
    }
}
