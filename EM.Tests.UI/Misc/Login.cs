using EM.Tests.UI.Model.Components;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using OpenQA.Selenium.Support.Extensions;
using System;
using System.Drawing;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using Assert = NUnit.Framework.Assert;
using System.Text.RegularExpressions;
using System.Linq;

namespace EM.Tests.UI.Misc
{
    public class Login : BaseDiabloTest
    {
        [Category(TestCategory.BamlAndNonBaml)]
        [Test]
        [Priority(2)]
        public void LoginPageImageAndBorder_TC28325_TC37257()
        {
            var page = LoginPage.Load();
            var element = page.LoginCenterElement;

            var color = EnvironmentManager.Instance.IsBaml ?
                "1, 33, 105" : "233, 112, 36";

            var logo = EnvironmentManager.Instance.IsBaml ?
                "/content/assets/baml/trans-background.png" :
                "/content/assets/certent/trans-background.png";

            Assert.Multiple(() =>
            {
                Assert.That(page.LoginFormLogo, Does.EndWith(logo));
                Assert.That(page.BackgroundImage, Does.Contain("certent_login_bkgrnd.jpg"));

                Assert.That(element.GetCssValue("border-top-width"), Is.EqualTo("5px"));
                Assert.That(element.GetCssValue("border-right-width"), Is.EqualTo("5px"));
                Assert.That(element.GetCssValue("border-bottom-width"), Is.EqualTo("5px"));
                Assert.That(element.GetCssValue("border-left-width"), Is.EqualTo("5px"));

                Assert.That(element.GetCssValue("border-top-style"), Is.EqualTo("solid"));
                Assert.That(element.GetCssValue("border-right-style"), Is.EqualTo("solid"));
                Assert.That(element.GetCssValue("border-bottom-style"), Is.EqualTo("solid"));
                Assert.That(element.GetCssValue("border-left-style"), Is.EqualTo("solid"));

                Assert.That(element.GetCssValue("border-top-color"), Does.Contain(color));
                Assert.That(element.GetCssValue("border-right-color"), Does.Contain(color));
                Assert.That(element.GetCssValue("border-bottom-color"), Does.Contain(color));
                Assert.That(element.GetCssValue("border-left-color"), Does.Contain(color));
            });

            // not working in Firefox
            //Assert.AreEqual("5px solid rgb(233, 112, 36)", page.LoginBoxBorder);
        }


        [Test]
        [Priority(2)]
        public void LoginPageCompanyList_TC37262()
        {
            LoginPage.Load();
            var signInProfile = LoginPage.Login(Username, Password);
            signInProfile.SelectRole(Role);
            var companies = signInProfile.Companies;
            //foreach (var company in companies)
            //    Assert.That(company, Does.Match(@"^[a-zA-Z0-9\s\-\.,&()'/~_:]+$"));
            Assert.That(companies, Has.Count.Not.Zero.And.All.Match(@"^[a-zA-Z0-9\s\-\.,&()'/~_:]+$"));
        }

        [Test]
        [Priority(2)]
        public void LoginPageBackgroudImageSize_TC37280()
        {
            LoginPage.Load();
            var innerWidth = Driver.ExecuteJavaScript<long>("return window.innerWidth;");
            var innerHeight = Driver.ExecuteJavaScript<long>("return window.innerHeight;");
            var windowInnerSize = new Size(Convert.ToInt32(innerWidth), Convert.ToInt32(innerHeight));
            Assert.That(LoginPage.LoginPageSize, Is.EqualTo(windowInnerSize));
            Assert.That(LoginPage.BodySize, Is.EqualTo(windowInnerSize));
        }

        [Test]
        [Priority(2)]
        public void LoginPageDatabaseVersion_TC42787()
        {
            var backendVersionInDatabase = Db.Database.EMS_APP_VERSIONS
                .Where(x => !x.RELEASE_VERSION.ToUpper().Contains("AHMOD"))
                .OrderByDescending(x => x.INSTALL_DATE)
                .First()
                .RELEASE_VERSION;

            LoginPage.Load();
            var regex = new Regex(@"Versions: FE: \d+\.\d+\.\d+\.\d+ -- BE: (?<BE>\d+\.\d+\.\d+\.\d+)");
            var match = regex.Match(LoginPage.VersionLabelText);
            var backendVersionOnPage = match.Groups["BE"].Value;

            Assert.That(backendVersionOnPage, Is.EqualTo(backendVersionInDatabase));
        }

        [Test]
        [Priority(100)]
        public void LoginErrorWhenNoUsername()
        {
            var page = LoginPage.Load().EnterUsername("").EnterPassword("Foo").LoginExpectingError();
            Assert.That(page.LoginError, Is.EqualTo("Username and password are required."));
        }

        [Test]
        [Priority(100)]
        public void LoginErrorWhenNoPassword()
        {
            var page = LoginPage.Load().EnterUsername("Bar").EnterPassword("").LoginExpectingError();
            Assert.That(page.LoginError, Is.EqualTo("Username and password are required."));
        }

        [Test]
        [Priority(100)]
        public void LoginErrorWhenNoUsernameAndPassword()
        {
            var page = LoginPage.Load().EnterUsername("").EnterPassword("").LoginExpectingError();
            Assert.That(page.LoginError, Is.EqualTo("Username and password are required."));
        }

        [Test]
        [Priority(100)]
        public void LoginErrorWhenInvalidUsernameAndPassword()
        {
            var page = LoginPage.Load().EnterUsername("Foo").EnterPassword("Bar").LoginExpectingError();
            Assert.That(page.LoginError, Is.EqualTo("Invalid username or password"));
        }

        [Test]
        [Priority(100)]
        public void LoginErrorWhenInvalidPassword()
        {
            var page = LoginPage.Load().EnterUsername(Username).EnterPassword("Bar").LoginExpectingError();
            Assert.That(page.LoginError, Is.EqualTo("Invalid username or password"));
        }
    }
}