using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
            var messageText = GetNextName();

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
    }
}
