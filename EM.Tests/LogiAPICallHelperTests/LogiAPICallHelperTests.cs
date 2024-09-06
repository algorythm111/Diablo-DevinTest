using EM.DTO.Logi;
using EM.LogiServices.Common;
using Newtonsoft.Json;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.LogiAPICallHelperTests
{
    public class LogiAPICallHelperTests : BaseTest
    {
        private class MockHttpMessageHandler : HttpMessageHandler
        {
            private readonly HttpResponseMessage _responseMessage;

            public MockHttpMessageHandler(HttpResponseMessage responseMessage)
            {
                _responseMessage = responseMessage;
            }

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                return Task.FromResult(_responseMessage);
            }
        }

        [Fact]
        //Tests the successful flow of the method
        public async Task GetLogiAdminCredsTest()
        {
            //Act
            var credentials = LogiAPICallHelper.GetLogiAdminCreds();

            //Assert
            Assert.NotNull(credentials);
            Assert.NotNull(credentials.userName);
            Assert.NotNull(credentials.password);
        }

        [Fact]
        //Tests the successful flow of the method
        public async Task GetAdminLoginToken_ShouldReturnvalidID()
        {
            //Arrange
            var credentials = LogiAPICallHelper.GetLogiAdminCreds();
            var sessionID = Guid.NewGuid();
            var expectedResponseJson = $"{{\"AdditionalDetails\":\"null\",\"LogOnFailureReason\":\"None\",\"SessionId\":\"{sessionID}\",\"Message\":\"Successful\"}}";
            var _logiAPICallHelper = GenerateLogiAPICallHelper(HttpStatusCode.OK, expectedResponseJson);
            
            //Act
            var tokenSessionID = await _logiAPICallHelper.GetAdminLoginToken(credentials.userName, credentials.password);

            //Assert
            Assert.Equal(sessionID.ToString(),tokenSessionID);
        }

        [Fact]
        //Tests the flow of the method when provided credentials are incorrect
        public async Task GetAdminLoginToken_ShouldReturnNullID()
        {
            //Arrange
            var expectedResponseJson = "{\"AdditionalDetails\":\"null\",\"LogOnFailureReason\":\"None\",\"SessionId\":\"null\",\"Message\":\"The provided user credentials were not recognized.\"}";
            var _logiAPICallHelper = GenerateLogiAPICallHelper(HttpStatusCode.OK, expectedResponseJson);

            //Act
            var tokenSessionID = await _logiAPICallHelper.GetAdminLoginToken(Arg.Any<string>(), Arg.Any<string>());

            //Assert
            Assert.Equal("null",tokenSessionID);
        }

        [Fact]
        //Tests the successful flow of the method
        public async Task GetAuthHeaderTest()
        {
            //Arrange
            var token = Guid.NewGuid().ToString();
            var expectedHeaderValue = $"{LogiConstants.BEARER} {token}";

            //Act
            var headers = LogiAPICallHelper.GetAuthHeader(token);
            var actualHeaderValue = headers[LogiConstants.AUTHORIZATION].First();

            //Assert
            Assert.NotNull(headers);
            Assert.NotNull(headers[LogiConstants.AUTHORIZATION]);
            Assert.Equal(expectedHeaderValue, actualHeaderValue);
        }

        [Fact]
        //Tests the successful flow of the method provided the valid parameters
        public async Task PostAsync_Case1ShouldReturnSuccessResponse()
        {
            var resourcePath = "Group/AddMembers/";
            var headers = await GenerateHeader();

            LogiAddGroupMemberDTO groupData = new LogiAddGroupMemberDTO
            {
                GroupIds = new[] { Guid.NewGuid() },
                AccountIds = new[] { Guid.NewGuid() }
            };

            var _logiAPICallHelper = GenerateLogiAPICallHelper(HttpStatusCode.OK, "");

            //Act
            var response = await _logiAPICallHelper.PostAsync<LogiAddGroupMemberDTO, string>(groupData, resourcePath + Guid.NewGuid(), headers);

            //Assert
            Assert.NotNull(response);
            Assert.True(response.IsSuccess);
            Assert.Equal(HttpStatusCode.OK,response.StatusCode);
        }

        [Fact]
        //Tests the flow of the method when incorrect resource path is given
        public async Task PostAsync_Case2InvalidResourcePathTest()
        {
            var resourcePath = "Group/AddMembers/";
            var headers = await GenerateHeader();

            LogiAddGroupMemberDTO groupData = new LogiAddGroupMemberDTO
            {
                GroupIds = new[] { Guid.NewGuid() },
                AccountIds = new[] { Guid.NewGuid() }
            };

            var _logiAPICallHelper = GenerateLogiAPICallHelper(HttpStatusCode.BadRequest, "");

            //Act
            var response = await _logiAPICallHelper.PostAsync<LogiAddGroupMemberDTO, string>(groupData, resourcePath, headers);

            //Assert
            Assert.NotNull(response);
            Assert.False(response.IsSuccess);
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        }

        [Fact]
        //Tests the successful flow of the method provided the valid parameters
        public async Task GetAsync_Case1ShouldReturnSuccessResponse()
        {
            //Arrange
            var resourcePath = "Group/GetMembers/";
            var headers = await GenerateHeader();
            var id = Guid.NewGuid();

            var expectedResponseJson = $"[[{{\"DisplayName\":\"\",\"Id\":\"{id}\",\"Name\":\"Test\",\"IsGlobal\":true,\"GroupKind\":null}}],[]]";
            var _logiAPICallHelper = GenerateLogiAPICallHelper(HttpStatusCode.OK, expectedResponseJson);

            //Act
            var response = await _logiAPICallHelper.GetAsync<List<List<LogiGetMemberInfoDto>>>(resourcePath + Guid.NewGuid(), headers);
            var actualResponseJson = JsonConvert.SerializeObject(response.Result);

            //Assert
            Assert.NotNull(response);
            Assert.True(response.IsSuccess);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal(expectedResponseJson, actualResponseJson);
        }

        [Fact]
        //Tests the flow of the method when incorrect resource path is given
        public async Task GetAsync_Case2InvalidResourcePathTest()
        {
            //Arrange
            var resourcePath = "Group/GetMembers/";
            var headers = await GenerateHeader();

            var _logiAPICallHelper = GenerateLogiAPICallHelper(HttpStatusCode.BadRequest, "");

            //Act
            var response = await _logiAPICallHelper.GetAsync<List<List<LogiGetMemberInfoDto>>>(resourcePath, headers);

            //Assert
            Assert.NotNull(response);
            Assert.False(response.IsSuccess);
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.Null(response.Result);
        }

        [Fact]
        //Tests the successful flow of the method provided the valid parameters
        public async Task PutAsync_Case1ShouldReturnSuccessResponse()
        {
            //Arrange
            var resourcePath = "Group/";
            var headers = await GenerateHeader();
            var groupId = Guid.NewGuid();

            var expectedResponseJson = $"{{\"Id\":\"{groupId}\"}}";
            var _logiAPICallHelper = GenerateLogiAPICallHelper(HttpStatusCode.OK, expectedResponseJson);
            LogiGroupDataPutDto groupData = new LogiGroupDataPutDto
            {
                Id = Guid.NewGuid()
            };

            //Act
            var response = await _logiAPICallHelper.PutAsync<LogiGroupDataPutDto, LogiGroupDataPutDto>(groupData, resourcePath + groupId, headers);

            //Assert
            Assert.NotNull(response);
            Assert.True(response.IsSuccess);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal(groupId, response.Result.Id);
        }

        [Fact]
        //Tests the flow of the method when incorrect resource path is given
        public async Task PutAsync_Case2InvalidResorcePathTest()
        {
            //Arrange
            var resourcePath = "Groups/";
            var headers = await GenerateHeader();
            var groupId = Guid.NewGuid();

            var _logiAPICallHelper = GenerateLogiAPICallHelper(HttpStatusCode.NotFound, "");
            LogiGroupDataPutDto groupData = new LogiGroupDataPutDto
            {
                Id = Guid.NewGuid()
            };

            //Act
            var response = await _logiAPICallHelper.PutAsync<LogiGroupDataPutDto, LogiGroupDataPutDto>(groupData, resourcePath + groupId, headers);

            //Assert
            Assert.NotNull(response);
            Assert.False(response.IsSuccess);
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            Assert.Null(response.Result);
        }

        [Fact]
        //Tests the successful flow of the method provided the valid parameters
        public async Task DeleteAsync_Case1ShouldReturnSuccessResponse()
        {
            //Arrange
            var resourcePath = "Group/";
            var headers = await GenerateHeader();
            var groupId = Guid.NewGuid();

            var _logiAPICallHelper = GenerateLogiAPICallHelper(HttpStatusCode.OK, "");
           
            //Act
            var response = await _logiAPICallHelper.DeleteAsync<string>(resourcePath + groupId, headers);

            //Assert
            Assert.NotNull(response);
            Assert.True(response.IsSuccess);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        //Tests the flow of the method when incorrect resource path is given
        public async Task DeleteAsync_Case2InvalidResorcePathTest()
        {
            //Arrange
            var resourcePath = "Groups/";
            var headers = await GenerateHeader();
            var groupId = Guid.NewGuid();

            var _logiAPICallHelper = GenerateLogiAPICallHelper(HttpStatusCode.BadRequest, "");

            //Act
            var response = await _logiAPICallHelper.DeleteAsync<string>(resourcePath + groupId, headers);

            //Assert
            Assert.NotNull(response);
            Assert.False(response.IsSuccess);
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        private LogiAPICallHelper GenerateLogiAPICallHelper(HttpStatusCode code, string data)
        {
            var _mockHttpClient = new HttpClient(new MockHttpMessageHandler(new HttpResponseMessage()
            {
                StatusCode = code,
                Content = new StringContent(data, Encoding.UTF8, "application/json")
            }));
            var _logiAPICallHelper = new LogiAPICallHelper(_mockHttpClient);

            return _logiAPICallHelper;
        }

        private async Task<Dictionary<string, IEnumerable<string>>> GenerateHeader()
        {
            var adminCreds = LogiAPICallHelper.GetLogiAdminCreds();
            if (!string.IsNullOrWhiteSpace(adminCreds.userName) && !string.IsNullOrWhiteSpace(adminCreds.password))
            {
                var sessionID = Guid.NewGuid();
                var expectedResponseJson = $"{{\"AdditionalDetails\":\"null\",\"LogOnFailureReason\":\"None\",\"SessionId\":\"{sessionID}\",\"Message\":\"Successful\"}}";
                var _logiAPICallHelper = GenerateLogiAPICallHelper(HttpStatusCode.OK, expectedResponseJson);

                var token = await _logiAPICallHelper.GetAdminLoginToken(adminCreds.userName, adminCreds.password);
                var headers = LogiAPICallHelper.GetAuthHeader(token);
                return headers;
            }
            return null;
        }
    }
}
