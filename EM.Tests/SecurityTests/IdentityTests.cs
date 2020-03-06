using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using EM.Entities;
using EM.Identity;
using EM.Tests.Helpers;
using EM.Utilities.Extensions;
using Microsoft.AspNet.Identity;
using Microsoft.Owin.Testing;
using Newtonsoft.Json;
using Xunit;

namespace EM.Tests.SecurityTests
{
    
    public class IdentityTests : BaseTest
    {
        

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void AccountIsLockoutTrueTest()
        {
            var setup = SessionScaffolder;
            // set this up in Oracle and disable their account
            string user = "JKODY";
            string pass = setup.GetPassword(user);

            // manually lock out the account
            var entity = Database.BS__EMS_USERS.FirstOrDefault(x => x.LOGINID.ToUpper() == user.ToUpper());
            Assert.NotNull(entity);
            entity.ACCOUNTDISABLED = "Y";
            Database.SaveChanges();

            var response = FireLogin(user, pass);

            // lockout cleanup
            Database.Entry(entity).Reload();
            entity.ACCOUNTDISABLED = "N";
            Database.SaveChanges();

            string result = response.Content.ReadAsStringAsync().Result;
            var jsonObj = JsonConvert.DeserializeObject<Dictionary<string, string>>(result);
            var value = jsonObj["error"];

            Assert.Equal("Disabled",value);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void TriggerLockoutTest()
        {
            // set this up in Oracle and disable their account
            string user = "JKODY";
            string pass = "badpassword";

            // manually unlock out the account in case it is locked
            using (var context = new OracleContext())
            {
                var entity = context.BS__EMS_USERS.FirstOrDefault(x => x.LOGINID.ToUpper() == user.ToUpper());
                entity.ACCOUNTDISABLED = "N";
                entity.UNSUCCESSFULLOGINATTEMPTS = null;
                context.SaveChanges();
            }

            // the EMUserManager is set to fire lockout after 5 fails
            var response1 = FireLogin(user, pass);
            var response2 = FireLogin(user, pass);
            var response3 = FireLogin(user, pass);
            var response4 = FireLogin(user, pass);
            var response5 = FireLogin(user, pass);

            // at this point, it's just failed login and the lockout is triggered
            var jsonObj = JsonConvert.DeserializeObject<Dictionary<string, string>>(response5.Content.ReadAsStringAsync().Result);
            var value = jsonObj["error"];
            Assert.Equal("Failure",value);

            var response6 = FireLogin(user, pass);

            // now we are locked out!
            jsonObj = JsonConvert.DeserializeObject<Dictionary<string, string>>(response6.Content.ReadAsStringAsync().Result);
            value = jsonObj["error"];
            Assert.Equal("Disabled", value);

            // fix up the account again
            using (var context = new OracleContext())
            {
                var entity = context.BS__EMS_USERS.FirstOrDefault(x => x.LOGINID.ToUpper() == user.ToUpper());
                entity.ACCOUNTDISABLED = "N";
                entity.UNSUCCESSFULLOGINATTEMPTS = null;
                context.SaveChanges();
            }
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void PasswordHasherSuccessTest()
        {
            var hasher = new OraclePasswordHasher();
            var originalPassword = "Password123";
            var hashedOriginal = originalPassword.Base64Encode();
            var suppliedPassword = "Password123";
            var result = hasher.VerifyHashedPassword(hashedOriginal, suppliedPassword);

            Assert.Equal(PasswordVerificationResult.Success, result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void PasswordHasherMismatchFailTest()
        {
            var hasher = new OraclePasswordHasher();
            var originalPassword = "Password123";
            var hashedOriginal = originalPassword.Base64Encode();
            var suppliedPassword = "foo";
            var result = hasher.VerifyHashedPassword(hashedOriginal, suppliedPassword);

            Assert.Equal(PasswordVerificationResult.Failed, result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void PasswordHasherEncodingFailTest()
        {
            var hasher = new OraclePasswordHasher();
            var originalPassword = "Password123";
            var suppliedPassword = "Password123";
            var result = hasher.VerifyHashedPassword(originalPassword, suppliedPassword);

            Assert.Equal(PasswordVerificationResult.Failed, result);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void FindUserTest()
        {
            var loginId = "ENGR";
            var setup = new SessionScaffolder();
            var id = setup.GetUserId(loginId);
            var userManager = new EMUserManager(new EMUserStore(new OracleContext()));
            var user = userManager.FindByName(loginId);
            Assert.Equal(id, user.Id.ToInt());
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetUserPasswordHashTest()
        {
            var user = new EMUser();
            user.UserName = ConfigurationManager.AppSettings["username"];
            user.SetId("139135");
            var userStore = new EMUserStore(new OracleContext());
            var hashedPassword = userStore.GetPasswordHashAsync(user).Result;
            var expectedPassword = ConfigurationManager.AppSettings["password"];
            expectedPassword = expectedPassword.Base64Encode();
            Assert.Equal(hashedPassword,expectedPassword);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void InvalidSignInTest()
        {
            var signInHelper = new SignInHelper(new EMUserManager(new EMUserStore(new OracleContext())));
            string user = "fgnwi9gnaqgre9nver9";
            string pass = "hi";
            var status = signInHelper.PasswordSignin(user, pass).Result;
            Assert.Equal(SignInStatusExtended.Failure,status);
        }


        private HttpResponseMessage FireLogin(string user, string password)
        {
            using (var server = TestServer.Create<TestingConfig>())
            {
                var client = server.HttpClient;
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                var requestParams = new List<KeyValuePair<string, string>>();
                requestParams.Add(new KeyValuePair<string, string>("username", user));
                requestParams.Add(new KeyValuePair<string, string>("password", password));
                requestParams.Add(new KeyValuePair<string, string>("grant_type", "password"));
                var postContent = new FormUrlEncodedContent(requestParams);

                var response = client.PostAsync("token", postContent).Result;
                return response;
            }
            
        }

    }
}
