using System;
using System.Collections.Generic;
using System.Net.Http;
using EM.Services.Security;
using Xunit;

namespace EM.Tests.SecurityTests
{
    
    public class RouteAccessTests : BaseTest
    {
        

        public RouteAccessTests()
        {
            
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void CanAccessURLSuccessTest()
        {
            var validator = new RouteAccessValidator(UserRepository, FieldLevelRestrictionMaskingRepository);
            var mockRequest = new HttpRequestMessage();
            mockRequest.Method = HttpMethod.Post;
            mockRequest.RequestUri = new Uri("http://localhost/EM/api/ACCOUNT/VALIDATION/ERRORCOMPANYACK");

            // 139135 = ENGR user on ENGSPL4
            // 22 = SOA role

            var canAccess = validator.CanAccessURL(22, mockRequest);
            Assert.True(canAccess);

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void CanAccessURLCompanySpecificSuccessTest()
        {
            var validator = new RouteAccessValidator(UserRepository, FieldLevelRestrictionMaskingRepository);
            var mockRequest = new HttpRequestMessage();
            mockRequest.Method = HttpMethod.Post;
            mockRequest.RequestUri = new Uri("http://localhost/sys/plan_admin/Recharge_Eligible_Entities.aspx");

            // 139135 = ENGR user on ENGSPL4
            // 22 = SOA role

            var canAccess = validator.CanAccessURL(22, mockRequest);
            Assert.False(canAccess);

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void CanAccessURLFailTest()
        {
            var validator = new RouteAccessValidator(UserRepository, FieldLevelRestrictionMaskingRepository);
            var mockRequest = new HttpRequestMessage();
            mockRequest.Method = HttpMethod.Post;
            mockRequest.RequestUri = new Uri("http://localhost/EM/api/equityholder");

            // 139135 = ENGR user on ENGSPL4
            // 1 = sysadmin

            var canAccess = validator.CanAccessURL(1, mockRequest);
            Assert.False(canAccess);

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void SkipUrlSecurityLevelPostPassTest()
        {
            var validator = new RouteAccessValidator(UserRepository, FieldLevelRestrictionMaskingRepository);
            var mockRequest = new HttpRequestMessage();
            var skipUrlSecurityCheckMethodsList = new List<HttpMethod>() { HttpMethod.Post };
            mockRequest.Method = HttpMethod.Post;
            mockRequest.RequestUri = new Uri("http://localhost/EM/api/equityholder");

            // 22 - SOA

            var canAccess = validator.CanAccessURL(22, mockRequest, true, 1);
            Assert.True(canAccess);
        }
        
        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void SecurityLevelFailTest()
        {
            var validator = new RouteAccessValidator(UserRepository, FieldLevelRestrictionMaskingRepository);
            var mockRequest = new HttpRequestMessage();
            mockRequest.Method = HttpMethod.Post;
            mockRequest.RequestUri = new Uri("http://localhost/EM/api/equityholder");

            // 22 - SOA

            var canAccess = validator.CanAccessURL(22, mockRequest, false, 1);
            Assert.False(canAccess);
        }


    }
}
