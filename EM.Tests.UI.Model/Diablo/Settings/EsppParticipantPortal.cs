using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;

namespace EM.Tests.UI.Model.Diablo.Settings
{
    public class EsppParticipantPortal : BaseEmPage<EsppParticipantPortal>
    {
        private const string PATH = "/em/Settings/EsppParticipantPortal/Index";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "[ng-click='vm.actions[0].action()']")]
        private IWebElement saveBtn;

        [FindsBy(How = How.Id)]
        private IWebElement showPpWizard;

        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.participantportal.esppInitialEnrElecMsg']")]
        private IWebElement esppInitialEnrElecMsg;

        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.participantportal.esppChangeElectionMsg']")]
        private IWebElement esppChangeElectionMsg;

        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.participantportal.esppDeclineElectionMsg']")]
        private IWebElement esppDeclineElectionMsg;

#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;

        public EsppSalariesActions Actions { get; }
        //public UiGrid Grid { get; }

        public EsppParticipantPortal(IWebDriver driver)
            : this(driver, null) { }

        public EsppParticipantPortal(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
            Actions = new EsppSalariesActions(driver);
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.ElementDisplayed(showPpWizard);
            this.ElementDisplayed(esppInitialEnrElecMsg);
            this.ElementDisplayed(esppChangeElectionMsg);
            this.ElementDisplayed(esppDeclineElectionMsg);
            EnsureSpinnerInactive();
            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                driver.Open(PATH);
            }
        }

        public bool ShowEsppElectionWizardSelected => showPpWizard.Selected;
        public string EsppInitialEnrElecMsg => esppInitialEnrElecMsg.Value();
        public string EsppChangeElectionMsg => esppChangeElectionMsg.Value();
        public string EsppDeclineElectionMsg => esppDeclineElectionMsg.Value();

        public EsppParticipantPortal SetShowEsppElectionWizard(bool selected)
        {
            if (ShowEsppElectionWizardSelected != selected)
            {
                showPpWizard.Click();
            }
            return this;
        }


        public EsppParticipantPortal Save()
        {
            saveBtn.Click();
            new Alert(driver).ExpectingSucccess().Load();
            return new EsppParticipantPortal(driver).Load();
        }
    }
}
