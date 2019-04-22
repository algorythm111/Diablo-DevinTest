using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.Model.Misc;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.Model.Diablo
{
    public class SupportModal : Modal<SupportModal>
    {
        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = ".modal-body [href$='/Header/Netsuite']")]
        private IWebElement openSupportCaseLink;

        [FindsBy(How = How.CssSelector, Using = ".modal-body [ng-click='ctrl.caseNumberModal()']")]
        private IWebElement startChatLink;

#pragma warning restore 649
        #endregion

        public SupportModal(IWebDriver driver)
            : base(driver)
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.ElementDisplayed(openSupportCaseLink);

            return base.EvaluateLoadedStatus();
        }

        public void Close() => ClickCtrlOk();

        public ContivioChatPopup StartChat()
        {
            // Mock the request to AgentStats.jsp and pretend there are agents available
            // Without this, the request returns AvailableAgents=0 and the chat doesn't open
            var script = @"
                RequestAvailableAgents = function(authKey, callback, cookie, serviceId, queueId) {
                    var xml =
                        '<AgentStats>'+
                            '<Status val=""True""/>'+
                            '<Queue id=""'+queueId+'"">'+
                                '<CallsInQueue val=""0""/><ExpectedWaitInMinutes val=""1""/><ExpectedWaitInSeconds val=""1""/><LoggedInAgents val=""1""/><AvailableAgents val=""1""/>'+
                            '</Queue>'+
                        '</AgentStats>';
                    ResponseAvailableAgents(callback, cookie, serviceId, queueId, new DOMParser().parseFromString(xml, ""text/xml""));
                }";
            ((IJavaScriptExecutor)driver).ExecuteScript(script);

            startChatLink.Click();
            var caseNumberModal = new CaseNumberModal(driver).Load();

            var currentHandle = driver.CurrentWindowHandle;
            var newHandle = new PopupWindowFinder(driver).Invoke(caseNumberModal.BeginChat);
            driver.SwitchTo().Window(newHandle);
            return new ContivioChatPopup(driver, currentHandle).Load();
        }

        public class CaseNumberModal : Modal<CaseNumberModal>
        {
            #region Elements
#pragma warning disable 649

            [FindsBy(How = How.Id)]
            private IWebElement netsuiteCaseId;

#pragma warning restore 649
            #endregion

            public CaseNumberModal(IWebDriver driver)
                : base(driver)
            {
            }

            protected override bool EvaluateLoadedStatus()
            {
                this.ElementDisplayed(netsuiteCaseId);

                return base.EvaluateLoadedStatus();
            }

            public void BeginChat() => ClickCtrlOk();

            protected override void WaitForClose(int timeoutInSeconds = 30)
            {
                new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutInSeconds)).Until(e => !netsuiteCaseId.IsDisplayed());
            }
        }
    }
}
