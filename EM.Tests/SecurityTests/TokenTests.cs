using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using EM.DTO;
using EM.DTO.Users;
using EM.Tests.Helpers;
using Microsoft.Owin.Testing;
using Xunit;

namespace EM.Tests.SecurityTests
{
    public class TokenTests : BaseTest
    {
        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void CopiedTokenTest()
        {
            var helper = new TokenGenerator(Database);
            var tokens = helper.GenerateAll();
            string originalBearer = tokens["access_token"];
            string originalRefresh = tokens["refresh_token"];
            string copiedRefresh = originalRefresh;

            // fire the first refresh request
            var newTokens = helper.FireRefresh(originalRefresh);
            string newBearer = newTokens["access_token"];
            string newRefresh = newTokens["refresh_token"];

            Assert.NotEqual(newBearer,originalBearer);
            Assert.NotEqual(newRefresh, originalRefresh);

            // fire the copied token
            var copiedTokens = helper.FireRefresh(copiedRefresh);
            Assert.Equal("invalid_grant", copiedTokens.First().Value);

            //Assert.Equal(true, response.Content.Contains("invalid_grant"));

        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void LoginTest()
        {
            var loginData = new TokenGenerator(Database).GenerateAll();
            var token = loginData["access_token"];
            Assert.NotEmpty(token);
            Assert.Equal(true,token.Length > 50);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void RefreshTokenTest()
        {
            var helper = new TokenGenerator(Database);
            var tokens = helper.GenerateAll();
            string bearer = tokens["access_token"];
            string refresh = tokens["refresh_token"];

            Assert.NotEqual("", bearer);
            Assert.NotEqual("", refresh);

            var newTokens = helper.FireRefresh(refresh);
            string newBearer = newTokens["access_token"];
            string newRefresh = newTokens["refresh_token"];

            Assert.NotEqual("", newBearer);
            Assert.NotEqual("", newRefresh);
            Assert.NotEqual(bearer, newBearer);
            Assert.NotEqual(refresh, newRefresh);
            
        }

        // disabled until I can work out the test server http client for raw api calls
        public void AlteredTokenTest()
        {
            var helper = new TokenGenerator(Database);
            var tokens = helper.GenerateAll();
            string bearer = tokens["access_token"];

            using (var server = TestServer.Create<TestingConfig>())
            {
                var client = server.HttpClient;
                // make sure we are OK. only care about response
                var api = new API(client, bearer);
                HttpStatusCode code;
                var response = api.GetData<MetaData<List<RoleDTO>>>("account/role", null, out code, bearer);
                Assert.Equal(HttpStatusCode.OK, code);
                Assert.NotEmpty(response.Data);

                bearer = "altered!";
                api.GetData<MetaData<List<RoleDTO>>>("account/role", null, out code, bearer);
                Assert.Equal(HttpStatusCode.Forbidden, code);
            }
            

        }

        // disabled until I can work out the test server http client for raw api calls
        public void TokenCrossOriginTest()
        {
            var helper = new TokenGenerator(Database);
            var tokens = helper.GenerateAll();
            string bearer = tokens["access_token"];

            // firing to different instance!
            var api = new API("https://engspl4.easiadmin.com/EM/api");
            HttpStatusCode code;
            api.GetData<MetaData<List<RoleDTO>>>("account/role", null, out code, bearer);

            Assert.Equal(HttpStatusCode.Forbidden, code);
        }


    }
}
