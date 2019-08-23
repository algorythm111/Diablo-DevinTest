using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;

namespace EM.Tests.UI.Roles
{
    public class DashboardEditor : BaseDiabloTest
    {
        public DashboardEditor()
            : base(LoginRole.DashboardEditor, true, "", -1) { }

        [Test]
        public void RoleDashboardEditorDashboard()
        {
            DashboardPage.Load();
            Assert.That(DashboardPage.AlertsWidgetDisplayed, Is.False);
            Assert.That(DashboardPage.AnnouncementsWidgetDisplayed, Is.False);
            Assert.That(DashboardPage.MilestonesWidgetDisplayed, Is.False);
            Assert.That(DashboardPage.NewsWidgetDisplayed, Is.False);
            Assert.That(DashboardPage.ShareBalanceWidgetDisplayed, Is.False);
        }

        [Test]
        public void RoleDashboardEditorNavBar()
        {
            DashboardPage.Load();
            Assert.That(NavBar.DashboardDisplayed, Is.True);
            Assert.That(NavBar.AdministrationDisplayed, Is.False);
            Assert.That(NavBar.ReportsDisplayed, Is.False);
            Assert.That(NavBar.SettingsDisplayed, Is.True);
            Assert.That(NavBar.HelpMenuDisplayed, Is.True);

            NavBar.ExpandSettings();
        }

        [Test]
        public void RoleDashboardEditorTabs()
        {
            DashboardEditorMessagesEditor.Load();
            DashboardEditorMessagesEditor.TabBar.OpenImagesEditor();

            DashboardEditorImagesEditor.Load();
            DashboardEditorImagesEditor.TabBar.OpenMessagesEditor();
        }
    }
}
