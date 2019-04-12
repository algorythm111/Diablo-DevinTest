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
    public class OfferingPeriodsDetailEligibility : BaseEmPage<OfferingPeriodsDetailEligibility>
    {
        const string PATH_START = "/em/Administration/ESPPOfferingPeriods/Detail/";
        const string FRAGMENT = "/Eligibility";

        public static class Column
        {
            public static readonly string ParticipantId = "PARTICIPANT ID";
            public static readonly string ParticipantName = "PARTICIPANT NAME";
            public static readonly string EnrollmentPeriodNumber = "ENROLLMENT PERIOD NUMBER";
            public static readonly string HireDate = "HIRE DATE";
            public static readonly string BirthDate = "BIRTH DATE";
            public static readonly string EligibilityStatus = "ELIGIBILITY STATUS";
        }

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "[ng-controller^='adminEsppOfferingPeriodsController'] .tab-title-active[ui-sref='Eligibility']")]
        IWebElement activeTabTitle;

        [FindsBy(How = How.ClassName, Using = "ui-grid-container")]
        IWebElement gridContainer;

#pragma warning restore 649
        #endregion

        readonly ILoadableComponent parentPage;
        readonly string path;
        readonly int? id;

        public UiGrid Grid { get; }
        public OfferingPeriodsDetailsEligibilityActions Actions { get; }

        public OfferingPeriodsDetailEligibility(IWebDriver driver)
            : this(driver, null, null) { }

        public OfferingPeriodsDetailEligibility(IWebDriver driver, int? id, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
            this.id = id;
            this.path = id == null ? PATH_START : PATH_START + id;

            Grid = new UiGrid(driver, gridContainer);
            Actions = new OfferingPeriodsDetailsEligibilityActions(driver);
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathMatch(path);
            this.FragmentEqual(FRAGMENT);
            this.ElementDisplayed(gridContainer);
            this.ElementDisplayed(activeTabTitle);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[OfferingPeriodsDetailEligibility] Spinner is displayed";
                return false;
            }

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null && id != null)
            {
                parentPage.Load();
                driver.Open(path, FRAGMENT);
            }
            Grid.Load();
        }

    }
}
