using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;

namespace EM.Tests.UI.Model.Diablo.Administration.OfferingPeriods
{
    public class OfferingPeriodsDetailsEnrollmentPeriods : BaseEmPage<OfferingPeriodsDetailsEnrollmentPeriods>
    {
        const string PATH = "/em/Administration/ESPPOfferingPeriods/Detail/";
        const string FRAGMENT = "/EnrollmentPeriods";

        public static class Column
        {
            public static readonly string EnrollmentPeriodNumber = "ENROLLMENT PERIOD NUMBER";
            public static readonly string Description = "DESCRIPTION";
            public static readonly string OpenDate = "OPEN DATE";
            public static readonly string CloseDate = "CLOSE DATE";
            public static readonly string CloseDayCutoffTime = "CLOSE DAY CUTOFF TIME";
            public static readonly string AppliesToPurchasePeriod = "APPLIES TO PURCHASE PERIOD";
        }

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.ClassName, Using = "ui-grid-container")]
        IWebElement gridContainer;

#pragma warning restore 649
        #endregion

        readonly ILoadableComponent parentPage;
        readonly string path;
        readonly int? id;

        public UiGrid Grid { get; }
        public OfferingPeriodsDetailsEnrollmentPeriodsActions Actions { get; }
        public OfferingPeriodsDetailsEnrollmentPeriods(IWebDriver driver)
            : this(driver, null, null) { }

        public OfferingPeriodsDetailsEnrollmentPeriods(IWebDriver driver, int? id, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
            this.id = id;
            this.path = id == null ? PATH : PATH + id;

            Grid = new UiGrid(driver, gridContainer);
            Actions = new OfferingPeriodsDetailsEnrollmentPeriodsActions(driver);
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathContains(PATH);
            this.FragmentEqual(FRAGMENT);
            this.ElementDisplayed(gridContainer);

            if (id.HasValue && id.Value >= 0 && id.Value != Id)
            {
                UnableToLoadMessage = "[OfferingPeriodsDetailsEnrollmentPeriods] Invalid id";
                return false;
            }

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[OfferingPeriodsDetailsEnrollmentPeriods] Spinner is displayed";
                return false;
            }

            if (DiabloHelper.HasPendingRequests(driver))
            {
                UnableToLoadMessage = "[OfferingPeriodsDetailsEnrollmentPeriods] HasPendingRequests";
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
        }
    }
}
