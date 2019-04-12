using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.Model.Diablo.Administration.OfferingPeriods
{
    public class EnrollmentProfile : BaseEmPage<EnrollmentProfile>
    {
        private const string PATH_START = "/em/Administration/ESPPOfferingPeriods/Detail/";
        private const string FRAGMENT_START = "/Enrollment/";
        private const string FRAGMENT_END = "/Details";

        #region Elements
#pragma warning disable 649

        //Enrollment Profile
        [FindsBy(How = How.Id)]
        private IWebElement participantName;

        [FindsBy(How = How.Id)]
        private IWebElement participantStatus;

        [FindsBy(How = How.Id)]
        private IWebElement enrollmentStatus;

        // ...

        [FindsBy(How = How.Id, Using = "RolledFrom")]
        private IWebElement rolledFrom;

        [FindsBy(How = How.Id, Using = "RolledTo")]
        private IWebElement rolledTo;

        [FindsBy(How = How.Id)]
        private IWebElement limitResidualHandling;

        [FindsBy(How = How.Id)]
        private IWebElement fractionalResidualHandling;

        // Mid-Cycle Elections
        [FindsBy(How = How.ClassName, Using = "ui-grid-container")]
        private IWebElement gridContainer;

        [FindsBy(How = How.CssSelector, Using = "div[is-open='ctrl.electionSection.open'] actions-dropdown")]
        private IWebElement electionSectionActions;

#pragma warning restore 649
        #endregion

        private string path;
        private string fragment;
        private ILoadableComponent parentPage;

        public UiGrid Grid { get; }
        public EnrollmentProfileMidCycleElectionsActions MidCycleElectionActions { get; }

        public EnrollmentProfile(IWebDriver driver)
            : this(driver, null, null, null)
        {
        }

        public EnrollmentProfile(IWebDriver driver, int? offeringPeriodId, int? enrollmentId, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;

            if (offeringPeriodId.HasValue) path = PATH_START + offeringPeriodId;
            if (enrollmentId.HasValue) fragment = FRAGMENT_START + enrollmentId + FRAGMENT_END;

            Grid = new UiGrid(driver, gridContainer);
            MidCycleElectionActions = new EnrollmentProfileMidCycleElectionsActions(electionSectionActions, driver);
        }

        protected override bool EvaluateLoadedStatus()
        {
            if (path != null && fragment != null) EnsureUrl(path, fragment);
            ElementDisplayed(gridContainer);
            ElementDisplayed(fractionalResidualHandling);
            EnsureSpinnerInactive();
            return true;
        }

        protected override void ExecuteLoad()
        {
            if (path != null && fragment != null)
            {
                parentPage.Load();
                driver.Open(path, fragment);
            }

            Grid.Load();
        }

        public string ParticipantName => participantName.Value();
        public string ParticipantStatus => participantStatus.Value();
        public string EnrollmentStatus => enrollmentStatus.Value();

        public string RolledFrom => rolledFrom.Value();
        public EnrollmentProfile EnterRolledFrom(string value) => EnterValue(rolledFrom, value);
        public string RolledTo => rolledTo.Value();
        public EnrollmentProfile EnterRolledTo(string value) => EnterValue(rolledTo, value);
        public IReadOnlyList<string> LimitResidualHandlingOptions => limitResidualHandling.Values();
        public IReadOnlyList<string> FractionalResidualHandlingOptions => fractionalResidualHandling.Values();
    }
}
