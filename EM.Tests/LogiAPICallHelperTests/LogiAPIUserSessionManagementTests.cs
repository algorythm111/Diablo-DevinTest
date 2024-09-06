using EM.DTO.Logi;
using EM.Identity;
using EM.LogiServices.Common;
using EM.LogiServices.Group.Services;
using EM.Tests.Fixtures;
using EM.Tests.SecurityTests;
using FluentValidation.Validators;
using Microsoft.Extensions.Caching.Memory;
using Moq;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.LogiAPIControllerTests
{
    public class LogiAPIUserSessionManagementTests : BaseTest
    {
        private readonly ILogiAPICallHelper _logiAPICallHelper;
        private readonly IMemoryCache _memoryCache;
        private readonly string _key = "EF629118A2DE549FB390680E26D85AFA";


        public LogiAPIUserSessionManagementTests()
        {
            AutomapperFixture.Initialize();
            _logiAPICallHelper = Substitute.For<ILogiAPICallHelper>();
        }

        private static LogiAPIUserSessionManagement CreateLogiUserSessionManagementInstance(IMemoryCache memoryCache, ILogiAPICallHelper logiAPICallHelper, string keyValue)
        {
           var instance = new LogiAPIUserSessionManagement(memoryCache, logiAPICallHelper);
            instance.SetKey = keyValue;
            return instance;
        }

        [Fact]
        public async Task DeleteUserSessionAsync_ShouldReturnSuccessResponse()
        {
            //Arrange
            var resourcePath = "Session/Current/";
            var token = Guid.NewGuid().ToString();
            Dictionary<string, IEnumerable<string>> headers = new Dictionary<string, IEnumerable<string>>();
            headers[LogiConstants.AUTHORIZATION] = new string[] { $"{LogiConstants.BEARER} {token}" };

            _logiAPICallHelper.GetAuthHeader(token).Returns(headers);
            _logiAPICallHelper.GetAsync<bool>(resourcePath, headers).Returns(new LogiAPIResponseDTO<bool>()
            {
                IsSuccess = true,
                Result = true
            });

            var _logiUserManagementInstance = CreateLogiUserSessionManagementInstance(_memoryCache, _logiAPICallHelper, _key);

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
            var resourcePath = "Session/Current/";
            var token = Guid.NewGuid().ToString();
            Dictionary<string, IEnumerable<string>> headers = new Dictionary<string, IEnumerable<string>>();
            headers[LogiConstants.AUTHORIZATION] = new string[] { $"{LogiConstants.BEARER} {token}" };

            _logiAPICallHelper.GetAuthHeader(token).Returns(headers);
            _logiAPICallHelper.GetAsync<bool>(resourcePath, headers).Returns(new LogiAPIResponseDTO<bool>()
            {
                IsSuccess = false,
                Result = false
            });

            var _logiUserManagementInstance = CreateLogiUserSessionManagementInstance(_memoryCache, _logiAPICallHelper, _key);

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
            var token = Guid.NewGuid().ToString();
            _logiAPICallHelper.GetAdminLoginToken().Returns(token); 
            var memoryCache = new MemoryCache(new MemoryCacheOptions());
            var _logiUserManagementInstance = CreateLogiUserSessionManagementInstance(memoryCache, _logiAPICallHelper, _key);

            //Act
            var response = _logiUserManagementInstance.GetAdminSessionTokenAsync();

            //Assert
            Assert.NotNull(response);
            Assert.Equal(response.Result, token);
        }

        [Fact]
        //Tests the flow when _memoryCache.TryGetValue returns a value
        public async Task GetAdminSessionTokenAsync_Case2Test()
        {
            //Arrange
            var token = Guid.NewGuid().ToString();
            _logiAPICallHelper.GetAdminLoginToken().Returns(token);
            var memoryCache = new MemoryCache(new MemoryCacheOptions());

            var cipherText  =SymmetricKeyEncryptDecrypt.EncryptString(_key,token);
            memoryCache.Set<string>("ADMIN_TOKEN", cipherText);
            var _logiUserManagementInstance = CreateLogiUserSessionManagementInstance(memoryCache, _logiAPICallHelper, _key);

            //Act
            var response = await _logiUserManagementInstance.GetAdminSessionTokenAsync();

            //Assert
            Assert.NotNull(response);
            Assert.Equal(response, token);

        }

        [Fact]
        public async Task GetSessionDetailAsync_ShouldReturnSuccessResponse()
        { 
            //Arrange
            var resourcePath = "Session/GetSession/";
            var token = Guid.NewGuid().ToString();
            Dictionary<string, IEnumerable<string>> headers = new Dictionary<string, IEnumerable<string>>();
            headers[LogiConstants.AUTHORIZATION] = new string[] { $"{LogiConstants.BEARER} {token}" };

            var id = Guid.NewGuid().ToString();
            var name = "Test";

            _logiAPICallHelper.GetAuthHeader(token).Returns(headers);
            _logiAPICallHelper.PostAsync<LogiGetSessionOptionsDTO, LogiSessionDataDTO>(Arg.Any<LogiGetSessionOptionsDTO>(), resourcePath, headers)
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
            var _logiUserManagementInstance = CreateLogiUserSessionManagementInstance(_memoryCache, _logiAPICallHelper, _key);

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
            var resourcePath = "Session/GetSession/";
            var token = Guid.NewGuid().ToString();
            Dictionary<string, IEnumerable<string>> headers = new Dictionary<string, IEnumerable<string>>();
            headers[LogiConstants.AUTHORIZATION] = new string[] { $"{LogiConstants.BEARER} {token}" };

            _logiAPICallHelper.GetAuthHeader(token).Returns(headers);
            _logiAPICallHelper.PostAsync<LogiGetSessionOptionsDTO, LogiSessionDataDTO>(Arg.Any<LogiGetSessionOptionsDTO>(), resourcePath, headers)
                .Returns(new LogiAPIResponseDTO<LogiSessionDataDTO>()
                {
                    IsSuccess = false,
                });
            var _logiUserManagementInstance = CreateLogiUserSessionManagementInstance(_memoryCache, _logiAPICallHelper, _key);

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
            var resourcePath = "Session/IsValid/";
            var token = Guid.NewGuid().ToString();
            Dictionary<string, IEnumerable<string>> headers = new Dictionary<string, IEnumerable<string>>();
            headers[LogiConstants.AUTHORIZATION] = new string[] { $"{LogiConstants.BEARER} {token}" };

            _logiAPICallHelper.GetAuthHeader(token).Returns(headers);
            _logiAPICallHelper.PostAsync<LogiIsSessionValidDTO, bool>(Arg.Any<LogiIsSessionValidDTO>(), resourcePath, headers).
                Returns(new LogiAPIResponseDTO<bool>()
                {
                    IsSuccess = true,
                    Result = true
                });

            var _logiUserManagementInstance = CreateLogiUserSessionManagementInstance(_memoryCache, _logiAPICallHelper, _key);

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
            var resourcePath = "Session/IsValid/";
            var token = Guid.NewGuid().ToString();
            Dictionary<string, IEnumerable<string>> headers = new Dictionary<string, IEnumerable<string>>();
            headers[LogiConstants.AUTHORIZATION] = new string[] { $"{LogiConstants.BEARER} {token}" };

            _logiAPICallHelper.GetAuthHeader(token).Returns(headers);
            _logiAPICallHelper.PostAsync<LogiIsSessionValidDTO, bool>(Arg.Any<LogiIsSessionValidDTO>(), resourcePath, headers).
                Returns(new LogiAPIResponseDTO<bool>()
                {
                    IsSuccess = false,
                    Result = false
                });

            var _logiUserManagementInstance = CreateLogiUserSessionManagementInstance(_memoryCache, _logiAPICallHelper, _key);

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
            var token =Guid.NewGuid().ToString();
            var resourcePath = "Session/KeepAlive/";
            var keepAliveSessionOptionsDto = new LogiKeepAliveSessionOptionsDTO() { SessionId = new Guid(token) };
            var headers = new Dictionary<string, IEnumerable<string>>();
            headers[LogiConstants.AUTHORIZATION] = new string[] { $"{LogiConstants.BEARER} {token}" };

            _logiAPICallHelper.GetAuthHeader(token).Returns(headers);
            _logiAPICallHelper.PostAsync<LogiKeepAliveSessionOptionsDTO, bool>(Arg.Any<LogiKeepAliveSessionOptionsDTO>(), resourcePath, headers).Returns(new LogiAPIResponseDTO<bool>()
            {
                IsSuccess = true,
                Result = true
            });
            var _logiUserManagementInstance = CreateLogiUserSessionManagementInstance(_memoryCache, _logiAPICallHelper, _key);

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
            var token = Guid.NewGuid().ToString();
            var resourcePath = "Session/KeepAlive/";
            var keepAliveSessionOptionsDto = new LogiKeepAliveSessionOptionsDTO() { SessionId = new Guid(token) };
            var headers = new Dictionary<string, IEnumerable<string>>();
            headers[LogiConstants.AUTHORIZATION] = new string[] { $"{LogiConstants.BEARER} {token}" };

            _logiAPICallHelper.GetAuthHeader(token).Returns(headers);
            _logiAPICallHelper.PostAsync<LogiKeepAliveSessionOptionsDTO, bool>(Arg.Any<LogiKeepAliveSessionOptionsDTO>(), resourcePath, headers).Returns(new LogiAPIResponseDTO<bool>()
            {
                IsSuccess = false,
                Result = false
            });
            var _logiUserManagementInstance = CreateLogiUserSessionManagementInstance(_memoryCache, _logiAPICallHelper, _key);

            //Act
            var response = await _logiUserManagementInstance.KeepAlive(token);

            //Assert
            Assert.NotNull(response);
            Assert.False(response.IsSuccess);
            Assert.False(response.Result);
        }
    }
}
