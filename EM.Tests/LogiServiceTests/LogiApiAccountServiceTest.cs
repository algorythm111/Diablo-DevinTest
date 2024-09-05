using EM.BusinessLogic.Interfaces.Logi;
using EM.BusinessLogic.Services.Logi;
using EM.DTO.Logi;
using EM.Entities.Repositories.Logi;
using EM.LogiServices.Account.Interfaces;
using EM.LogiServices.Account.Services;
using EM.LogiServices.Common;
using EM.Tests.Fixtures;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Security;
using Xunit;


namespace EM.Tests.LogiServiceTests
{
    [Trait("TestCategory", "UnitTest")]
    public class LogiAPIAccountServiceTest : BaseTest
    {
        private readonly ILogiAPICallHelper _logiAPICallHelper;
        private const string LOGI_ACCOUNT_ROUTE = "Account/";
        private const string LOGI_ACCOUNT_NAME_ROUTE = LOGI_ACCOUNT_ROUTE + "Name/";
        public LogiAPIAccountServiceTest()
        {
            AutomapperFixture.Initialize();
            _logiAPICallHelper = Substitute.For<ILogiAPICallHelper>();
        }
        [Fact]
        public async Task CreateAccountSuccess()
        {
            LogiUserDetailDTO userDetail = new LogiUserDetailDTO
            {
                CompanyId = 1,
                UserId = 1,
                EmailAddress = "dd@dd.com",
                DisplayName = "User",
                Name = "UserName"
            };
            var logiCustomAttributeValue = new LogiCustomAttributeValue
            {
                Description = "Sample description",
                Id = "12345",
                IsBuiltIn = false,
                IsMultiValue = true,
                IsSecure = false,
                Name = "UserId",
                TenantId = "Tenant123"
            };
            var customAttribute = new LogiCustomAttributeDTO { Key = "user1", Value = logiCustomAttributeValue };
            int customAttributeValue = 134;
            CustomAttributeData customAttributeDatas = new CustomAttributeData
            {
                Key = customAttribute.Key,
                Value = new Value
                {
                    AttributeId = customAttribute.Key,
                    SingleValue = "test",
                    Values = new List<string> { customAttributeValue.ToString() }
                }
            };
            List<CustomAttributeData> customAttributesList = new List<CustomAttributeData>();
            customAttributesList.Add(customAttributeDatas);
            List<LogiCustomAttributeDTO> customAttributeDTO = new List<LogiCustomAttributeDTO>();
            customAttributeDTO.Add(customAttribute);
            string sessionId = "123";
            Dictionary<string, IEnumerable<string>> headers = new Dictionary<string, IEnumerable<string>>();
            headers["Content-Type"] = new List<string> { "application/json" };
            headers["Accept"] = new List<string> { "application/xml" };

            LogiAccountDataDTO accountData = new LogiAccountDataDTO
            {
                Name = userDetail.Name,
                Id = Guid.NewGuid(),
                AccountType = LogiConstants.DEFAULT_ACCOUNT_TYPE,
                SeatKind = LogiSeatKindDTO.PowerUser,
                Password = Membership.GeneratePassword(25, 10),
                DisplayName = userDetail.DisplayName,
                EmailAddress = userDetail.EmailAddress,
                CustomAttributes = customAttributesList
            };
            string url = "https://logidevng.certent.com/managed/";

            var svc = CreateServiceInstance(_logiAPICallHelper);

            _logiAPICallHelper.GetAuthHeader(sessionId).Returns(headers);
            _logiAPICallHelper.GetAsync<List<LogiCustomAttributeDTO>>(LogiConstants.LOGI_CUSTOM_ATTRIBUTE_ROUTE, headers)
                .Returns(new LogiAPIResponseDTO<List<LogiCustomAttributeDTO>>
                {
                    IsSuccess = true,
                    Result = customAttributeDTO
                });
            _logiAPICallHelper.GetAppBaseUrl().Returns(url);


            _logiAPICallHelper.PostAsync<LogiAccountDataDTO, LogiAccountDataDTO>(
                Arg.Any<LogiAccountDataDTO>(),
                LOGI_ACCOUNT_ROUTE,
                Arg.Any<Dictionary<string, IEnumerable<string>>>())
                .Returns(new LogiAPIResponseDTO<LogiAccountDataDTO>
                {
                    IsSuccess = true,
                    Result = accountData
                });


            //Act
            var result = await svc.CreateAccount(userDetail, sessionId);

            //Assert
            Assert.True(result.IsSuccess);
        }

        [Fact]
        public async Task GetAccountByNameSuccess()
        {
            LogiUserDetailDTO userDetail = new LogiUserDetailDTO
            {
                CompanyId = 1,
                UserId = 1,
                EmailAddress = "dd@dd.com",
                DisplayName = "User",
                Name = "UserName"
            };
            var logiCustomAttributeValue = new LogiCustomAttributeValue
            {
                Description = "Sample description",
                Id = "12345",
                IsBuiltIn = false,
                IsMultiValue = true,
                IsSecure = false,
                Name = "UserId",
                TenantId = "Tenant123"
            };

            var customAttribute = new LogiCustomAttributeDTO { Key = "user1", Value = logiCustomAttributeValue };
            int customAttributeValue = 134;

            CustomAttributeData customAttributeDatas = new CustomAttributeData
            {
                Key = customAttribute.Key,
                Value = new Value
                {
                    AttributeId = customAttribute.Key,
                    SingleValue = "test",
                    Values = new List<string> { customAttributeValue.ToString() }
                }
            };
            List<CustomAttributeData> customAttributesList = new List<CustomAttributeData>();
            customAttributesList.Add(customAttributeDatas);
            List<LogiCustomAttributeDTO> customAttributeDTO = new List<LogiCustomAttributeDTO>();
            customAttributeDTO.Add(customAttribute);


            string sessionId = "123";
            Dictionary<string, IEnumerable<string>> headers = new Dictionary<string, IEnumerable<string>>();
            headers["Content-Type"] = new List<string> { "application/json" };
            headers["Accept"] = new List<string> { "application/xml" };
            LogiAccountDataDTO accountData = new LogiAccountDataDTO
            {
                Name = userDetail.Name,
                Id = Guid.NewGuid(),
                AccountType = LogiConstants.DEFAULT_ACCOUNT_TYPE,
                SeatKind = LogiSeatKindDTO.PowerUser,
                Password = Membership.GeneratePassword(25, 10),
                DisplayName = userDetail.DisplayName,
                EmailAddress = userDetail.EmailAddress,
                CustomAttributes = customAttributesList
            };
            string url = "https://logidevng.certent.com/managed/";

            var svc = CreateServiceInstance(_logiAPICallHelper);

            _logiAPICallHelper.GetAuthHeader(sessionId).Returns(headers);
            _logiAPICallHelper.GetAppBaseUrl().Returns(url);
            _logiAPICallHelper.PostAsync<string, LogiAccountDataDTO>(
                Arg.Any<string>(),
                LOGI_ACCOUNT_NAME_ROUTE,
                Arg.Any<Dictionary<string, IEnumerable<string>>>())
               .Returns(new LogiAPIResponseDTO<LogiAccountDataDTO>
               {
                   IsSuccess = true,
                   Result = accountData
               });

            //Act
            var result = await svc.GetAccountByName(userDetail.Name, sessionId);

            //Act
            Assert.NotNull(result);
            Assert.True(result.IsSuccess);
            Assert.Equal(accountData, result.Result);

        }

        private static LogiApiAccountService CreateServiceInstance(ILogiAPICallHelper logiAPICallHelper)
        {
            return new LogiApiAccountService(logiAPICallHelper);

        }
    }
}
