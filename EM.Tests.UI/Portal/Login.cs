using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System.Linq;
using EM.Tests.UI.Model.Diablo.Settings.Utilities.UserAccounts;
using EM.Tests.UI.Model.Diablo;
using System;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;
using System.Web;
using EM.Tests.Core.Configuration;
using EM.Tests.UI.Model.Legacy;

namespace EM.Tests.UI.Portal
{
    [Category(TestCategory.NonTdaPortal)]
    public class Login : BaseDiabloTest
    {
        [Priority(2)]
        [TestCase("aB !\"#$%&'()*,-./:;<=>?@[\\]^_`{|}~", TestName = "LoginWithSpecificCharactersInPassword_TC28329(excluding plus)")]
        [TestCase("aB !\"#$%&'()*+,-./:;<=>?@[\\]^_`{|}~", TestName = "LoginWithSpecificCharactersInPassword_TC28329(including plus)")]
        public void LoginWithSpecificCharactersInPassword_TC28329(string newPassword)
        {
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            var account = ApiClient.GetUserAccountDetails(equityHolder.EquityHolderCode);

            LoginPage.Load();
            var box = LoginPage.LoginExpectingChangePassword(account.LoginId, account.Password);
            var login = box.ChangePassword(account.LoginId, account.Password, newPassword);

            Assume.That(() =>
                    login.LoginToPortal(account.LoginId, newPassword),
                Throws.Nothing, "Bug 28906:UX - Plus (+) Character in Password cause 'Invalid username or password' message when logging into the New UI");
        }

        [Priority(1)]
        [Test]
        public void LastUserLoginTime_TC30512()
        {
            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Initialize a portal user account
            var portalPassword = "Password11";
            var account = ApiClient.GetUserAccountDetails(equityHolder.EquityHolderCode);
            ApiClient.ChangeUserPassword(account.LoginId, account.Password, portalPassword).CheckSuccess();

            // Open the user account list
            UserAccountsList.Reload().FilterByParticipantId(equityHolder.EquityHolderCode);
            Assert.That(UserAccountsList.Grid.Count, Is.EqualTo(1));

            // Since the participant has never logged int to the portal, the LAST LOGIN field should be empty
            Assert.That(UserAccountsList.Grid.GetColumn(UserAccountsList.Column.LastLogin).Single(), Is.Empty);

            // Log in to the portal
            var portal = new PortalTest(Driver2, account.LoginId, portalPassword, account.EquityHolderCode);
            portal.Dashboard.Load();

            // Reload the user account list
            UserAccountsList.Reload().FilterByParticipantId(equityHolder.EquityHolderCode);
            Assert.That(UserAccountsList.Grid.Count, Is.EqualTo(1));

            // Now the LAST LOGIN field should not be empty
            var firstLoginTimeAsString = UserAccountsList.Grid.GetColumn(UserAccountsList.Column.LastLogin).Single();
            Assert.That(firstLoginTimeAsString, Is.Not.Empty);
            var dateAndTimeAsStrings = firstLoginTimeAsString.Split(' ');
            var firstLoginTime = DiabloHelper.ParseDate(dateAndTimeAsStrings[0]).Add(TimeSpan.Parse(dateAndTimeAsStrings[1]));

            // Wait 5 seconds (to ensure different login times) and log in to the portal again
            portal.NavBar.Logout();
            System.Threading.Thread.Sleep(5000);
            portal.LoginPage.LoginToPortal(account.LoginId, portalPassword);

            // Reload the user account list
            UserAccountsList.Reload().FilterByParticipantId(equityHolder.EquityHolderCode);
            Assert.That(UserAccountsList.Grid.Count, Is.EqualTo(1));

            // Now the LAST LOGIN field should contain a time later than the time of the first login
            var secondLoginTimeAsString = UserAccountsList.Grid.GetColumn(UserAccountsList.Column.LastLogin).Single();
            Assert.That(secondLoginTimeAsString, Is.Not.Empty);
            dateAndTimeAsStrings = secondLoginTimeAsString.Split(' ');
            var secondLoginTime = DiabloHelper.ParseDate(dateAndTimeAsStrings[0]).Add(TimeSpan.Parse(dateAndTimeAsStrings[1]));
            Assert.That(secondLoginTime, Is.GreaterThan(firstLoginTime));
        }

        [Priority(2)]
        [Test]
        public void DontAllowToOpenLegacyPortal_TC42667()
        {
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            var account = TestTemporaryEntities.CreatePortalUser(equityHolder);

            var portal = new PortalTest(Driver, account);
            portal.Dashboard.Load();

            var parameters = HttpUtility.ParseQueryString(new UriBuilder(Driver.Url).Query);
            var suid = parameters["suid"];
            Assert.That(suid, Is.Not.Empty);

            var builder = new UriBuilder(EnvironmentManager.Instance.BaseUrl);
            builder.Path = "sys/participant/default.aspx";
            builder.Fragment = "/dashboard";
            builder.Query = $"suid={suid}";
            Driver.Navigate().GoToUrl(builder.Uri.ToString());

            new LegacyUnauthorized(Driver).Load();
        }
    }
}
