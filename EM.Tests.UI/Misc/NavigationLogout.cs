using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Misc
{
    [Priority(2)]
    [Category(TestCategory.Bvt)]
    [Category(TestCategory.Smoke)]
    [Category(TestCategory.BamlAndNonBaml)]
    public class NavigationLogout : BaseDiabloTest
    {
        [Test]
        public void NavBarUserSwitchProfile()
        {
            DashboardPage.Load();
            NavBar.SwitchProfile();
        }

        [Test]
        public void NavBarUserChangePassword()
        {
            DashboardPage.Load();
            using (var modal = NavBar.ChangePassword())
            {
                Assert.That(modal.ModalTitle, Is.EqualTo("Change Password"));
                modal.EnterLoginId("foo");
                modal.EnterCurrentPassword("foo");
                modal.EnterNewPassword("foo");
                modal.EnterConfirmPassword("foo");
            }
        }

        [Test]
        public void NavBarUserLegacy_TC32525()
        {
            DashboardPage.Load();
            if (EnvironmentManager.Instance.IsBaml)
                Assert.That(NavBar.ExpandUser().GoToLegacyDisplayed, Is.False);
            else
                NavBar.ClassicExperience();
        }

        [Test]
        public void NavBarUserLogout_TC36578()
        {
            DashboardPage.Load();
            NavBar.Logout();
        }
    }
}
