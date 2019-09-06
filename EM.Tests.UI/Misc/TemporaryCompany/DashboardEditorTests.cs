using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Home;
using EM.BusinessLogic.Home.Enums;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Enums;
using EM.Tests.Core.WebApi;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Login;
using EM.Tests.UI.Model.Diablo.Settings.DashboardEditor;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;

namespace EM.Tests.UI.Misc.TemporaryCompany
{
    [Category(TestCategory.BamlAndNonBaml)]
    public class DashboardEditorTests : BaseDiabloTempCompanyTest
    {
        private const string MESSAGE_PREFIX = "~QAAUTO~";

        [TestCase(WidgetEnum.Alt, LoginRole.StockOptionAdmin)]
        [TestCase(WidgetEnum.Amt, LoginRole.StockOptionAdmin)]
        //[TestCase(WidgetEnum.Lgy, LoginRole.StockOptionAdmin)]
        //[TestCase(WidgetEnum.Mile, LoginRole.ESPPPlanAdmin)]
        [TestCase(WidgetEnum.Nws, LoginRole.StockOptionAdmin)]
        public void CreateDashboardMessage_TC45550_TC45552(WidgetEnum widget, LoginRole loginRole)
        {
            var messageTitle = MESSAGE_PREFIX + GetNextName();
            var messageText = MESSAGE_PREFIX + GetNextName();

            LoginPage.Load();
            var dashboardEditorSecuredPage = new SecuredPage(Driver, EnvironmentManager.Instance.MultipleRolesRW.Name, EnvironmentManager.Instance.MultipleRolesRW.Password, LoginRole.DashboardEditor, "", SecuredPage.LoginType.MultiRoleNoCompany);
            var messagesEditor = new DashboardEditorMessagesEditor(Driver, dashboardEditorSecuredPage).Load();
            var newMessageModal = messagesEditor.Actions.NewMessage();
            newMessageModal.EnterMessageTitle(messageTitle);
            newMessageModal.EnterMessageText(messageText);
            newMessageModal.SelectRole(loginRole);
            newMessageModal.EnterFirstDisplayDate(DateTime.Today.AddMonths(-1));
            newMessageModal.EnterLastDisplayDate(DateTime.Today.AddMonths(1));
            newMessageModal.SelectWidgetType(widget);
            newMessageModal.Save();

            var dashboardEditorApiClient = WebApiClient.Login(EnvironmentManager.Instance.MultipleRolesRW.Name, EnvironmentManager.Instance.MultipleRolesRW.Password, (int)LoginRole.DashboardEditor, 0);
            var messageId = dashboardEditorApiClient.GetAllDashboardMessages().Single(dm => dm.MessageTitle == messageTitle).Id;
            TestTemporaryEntities.QueueDisposal(() => dashboardEditorApiClient.DeleteDashboardMessage(messageId));

            LoginPage.Load();
            var securedPage = new SecuredPage(Driver, EnvironmentManager.Instance.MultipleRolesRW.Name, EnvironmentManager.Instance.MultipleRolesRW.Password, loginRole, CompanyName, SecuredPage.LoginType.MultiRoleMultiCompany);
            var dashboard = new DashboardPage(Driver, securedPage).Load();
            var messages = dashboard.WidgetMessages(widget);
            Assert.That(messages, Does.Contain(messageText));
        }

        //[TestCase(WidgetEnum.Alt, LoginRole.StockOptionAdmin)]
        [TestCase(WidgetEnum.Amt, LoginRole.StockOptionAdmin)]
        //[TestCase(WidgetEnum.Lgy, LoginRole.StockOptionAdmin)]
        //[TestCase(WidgetEnum.Mile, LoginRole.ESPPPlanAdmin)]
        //[TestCase(WidgetEnum.Nws, LoginRole.StockOptionAdmin)]
        public void UploadDashboardImage_TC45551_TC45553(WidgetEnum widget, LoginRole loginRole)
        {
            var fileName = EnvironmentManager.Instance.GetInputFile("DashboardImage.png");

            // Delete the custom image if one exists
            var dashboardEditorApiClient = WebApiClient.Login(EnvironmentManager.Instance.MultipleRolesRW.Name, EnvironmentManager.Instance.MultipleRolesRW.Password, (int)LoginRole.DashboardEditor, 0);
            dashboardEditorApiClient.DeleteDashboardImage((int)widget);

            // Create a message for the widget to make it appear on the dashboard
            var dashboardMessage = new DashboardMessage
            {
                RoleId = (int)loginRole,
                RoleName = loginRole.GetDescription(),
                Widget = widget,
                MessageTitle = MESSAGE_PREFIX + GetNextName(),
                Message = MESSAGE_PREFIX + GetNextName(),
                FirstDisplayDate = DateTime.Today.AddMonths(-1),
                LastDisplayDate = DateTime.Today.AddMonths(1),
            };
            var messageId = dashboardEditorApiClient.CreateDashboardMessage(dashboardMessage).CreatedId();
            TestTemporaryEntities.QueueDisposal(() => dashboardEditorApiClient.DeleteDashboardMessage(messageId));

            // Without a custom image, the default one should be displayed.
            // We can differentiate them by looking at the src attribute:
            // a URL for the default one, and base64-encoded data for a custom one.
            LoginPage.Load();
            var securedPage = new SecuredPage(Driver, EnvironmentManager.Instance.MultipleRolesRW.Name, EnvironmentManager.Instance.MultipleRolesRW.Password, loginRole, CompanyName, SecuredPage.LoginType.MultiRoleMultiCompany);
            var dashboard = new DashboardPage(Driver, securedPage).Load();
            Assert.That(dashboard.AnnouncementsImageSource, Does.Not.StartWith("data:image"));

            // Upload a custom image from the Dashboard Editor
            new LoginPage(Driver2).Load();
            var dashboardEditorSecuredPage = new SecuredPage(Driver2, EnvironmentManager.Instance.MultipleRolesRW.Name, EnvironmentManager.Instance.MultipleRolesRW.Password, LoginRole.DashboardEditor, "", SecuredPage.LoginType.MultiRoleNoCompany);
            var messagesEditor = new DashboardEditorImagesEditor(Driver2, dashboardEditorSecuredPage).Load();
            messagesEditor.SelectWidgetType(widget);
            messagesEditor.SetWidgetImageFileName(fileName);
            messagesEditor.Upload();

            TestTemporaryEntities.QueueDisposal(() => dashboardEditorApiClient.DeleteDashboardImage((int)widget));

            // Reload the dashboard and verify that the custom image is now displayed
            dashboard.Reload();
            Assert.That(dashboard.AnnouncementsImageSource, Does.StartWith("data:image"));
        }
    }
}
