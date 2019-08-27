using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Home.Enums;
using EM.Tests.Core.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;

namespace EM.Tests.UI.Model.Diablo.Settings.DashboardEditor
{
    public class DashboardEditorNewMessageModal : Modal<DashboardEditorNewMessageModal>
    {
        #region Elements
#pragma warning disable 649, 169

        [FindsBy(How = How.CssSelector, Using = "[ng-form='messageDetailForm'] #subject[name='subject'][ng-model='ctrl.messageDTO.messageTitle']")]
        private IWebElement subject;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='messageDetailForm'] #roles[ng-model='ctrl.messageDTO.selectedRole']")]
        private IWebElement roles;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='messageDetailForm'] #firstDisplayDate[name='firstDisplayDate'][ng-model='vm.dateModel']")]
        private IWebElement firstDisplayDate;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='messageDetailForm'] #lastDisplayDate[name='lastDisplayDate'][ng-model='vm.dateModel']")]
        private IWebElement lastDisplayDate;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='messageDetailForm'] #widgetSelection[name='widgetSelection'][ng-model='ctrl.messageDTO.widget']")]
        private IWebElement widgetSelection;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='messageDetailForm'] #message[name='message'][ng-model='ctrl.messageDTO.message']")]
        private IWebElement message;
        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.saveOrUpdate()']")]
        private IWebElement saveOrUpdate;

#pragma warning restore 649, 169
        #endregion

        public string MessageTitle => subject.Value();
        public DashboardEditorNewMessageModal EnterMessageTitle(string value) => EnterValue(subject, value);
        public string Role => roles.Value();
        public DashboardEditorNewMessageModal SelectRole(string value) => EnterValue(roles, value);
        public DashboardEditorNewMessageModal SelectRole(LoginRole value) => EnterValue(roles, value.GetDescription());
        public DateTime FirstDisplayDate => GetDate(firstDisplayDate);
        public DashboardEditorNewMessageModal EnterFirstDisplayDate(DateTime value) => EnterDate(firstDisplayDate, value);
        public DateTime LastDisplayDate => GetDate(lastDisplayDate);
        public DashboardEditorNewMessageModal EnterLastDisplayDate(DateTime value) => EnterDate(lastDisplayDate, value);
        public WidgetEnum WidgetType => widgetSelection.Value().GetValueFromDescription<WidgetEnum>();
        public DashboardEditorNewMessageModal SelectWidgetType(WidgetEnum value) => EnterValue(widgetSelection, value.GetDescription());
        public string MessageText => message.Value();
        public DashboardEditorNewMessageModal EnterMessageText(string value) => EnterValue(message, value);

        public DashboardEditorNewMessageModal(IWebDriver driver)
            : base(driver) { }

        protected override bool EvaluateLoadedStatus()
        {
            ElementDisplayed(subject);
            EnsureSpinnerInactive();

            return base.EvaluateLoadedStatus();
        }

        public void Cancel() => ClickCancel();

        public void Save()
        {
            saveOrUpdate.Click();
            WaitForClose();
        }
    }
}
