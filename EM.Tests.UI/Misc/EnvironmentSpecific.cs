using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Login;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using OpenQA.Selenium.Support.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Enums;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Misc
{
    public class EnvironmentSpecific : BaseDiabloTest
    {
        [Test]
        [Priority(2)]
        [Category(TestCategory.BamlAndNonBaml)]
        public void IECompatibilityTags_TC36082_TC36083()
        {
            // Log in as ESPP Plan Admin
            var securedPage = new SecuredPage(Driver, EnvironmentManager.Instance.MultipleRolesRW.Name, EnvironmentManager.Instance.MultipleRolesRW.Password, LoginRole.ESPPPlanAdmin, EnvironmentManager.Instance.Company);
            var dashboard = new DashboardPage(Driver, securedPage).Load();

            // The tag should be present if and only if it's a BAML environment
            var tagRegex = new Regex(@"<meta +http-equiv *= *""X-UA-Compatible"" +content *= *""IE=9; *IE=10; *IE=11; *IE=edge"" */?>");
            if (EnvironmentManager.Instance.IsBaml)
                Assert.That(tagRegex.IsMatch(Driver.PageSource), Is.True);
            else
                Assert.That(tagRegex.IsMatch(Driver.PageSource), Is.False);
        }

        [Test]
        [Priority(2)]
        [Category(TestCategory.BamlAndNonBaml)]
        public void BamlFavicon_TC36579()
        {
            // Log in as ESPP Plan Admin
            var securedPage = new SecuredPage(Driver, EnvironmentManager.Instance.MultipleRolesRW.Name, EnvironmentManager.Instance.MultipleRolesRW.Password, LoginRole.ESPPPlanAdmin, EnvironmentManager.Instance.Company);
            var dashboard = new DashboardPage(Driver, securedPage).Load();

            // The icon should be the BAML one if and only if it's a BAML environment
            var faviconHref = Driver.ExecuteJavaScript<string>("return $(\"head link[rel='icon']\")[0].href;");
            if (EnvironmentManager.Instance.IsBaml)
                Assert.That(new Uri(faviconHref).AbsolutePath, Is.EqualTo("/em/content/assets/baml/favicon.ico").IgnoreCase);
            else
                Assert.That(new Uri(faviconHref).AbsolutePath, Is.EqualTo("/em/content/assets/certent/favicon.ico").IgnoreCase);

            // Make sure the icon is accessible
            using (var webClient = new WebClient())
            {
                var iconData = webClient.DownloadData(faviconHref);
                Assert.That(iconData, Is.Not.Empty);
            }
        }
    }
}
