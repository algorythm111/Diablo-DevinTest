using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;

namespace EM.Tests.UI.Model.Diablo.Administration.OfferingPeriods
{
    public class OfferingPeriodsDetailsEnrollment : BaseEmPage<OfferingPeriodsDetailsEnrollment>
    {
        const string PATH = "/em/Administration/ESPPOfferingPeriods/Detail/";
        const string FRAGMENT = "/Enrollment";

        public static class Column
        {
            public static readonly string EnrollmentId = "ENROLLMENT ID";
            public static readonly string ParticipantName = "PARTICIPANT NAME";
            public static readonly string ParticipantId = "PARTICIPANT ID";
            public static readonly string EnrollmentDate = "ENROLLMENT DATE";
            public static readonly string EnrollmentElectionDate = "ENROLLMENT ELECTION DATE";
            public static readonly string LastElectionDate = "LAST ELECTION DATE";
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
        public OfferingPeriodsDetailsEnrollmentActions Actions { get; }

        public OfferingPeriodsDetailsEnrollment(IWebDriver driver)
            : this(driver, null, null) { }

        public OfferingPeriodsDetailsEnrollment(IWebDriver driver, int? id, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
            this.id = id;
            this.path = id == null ? PATH : PATH + id;

            Grid = new UiGrid(driver, gridContainer);
            Actions = new OfferingPeriodsDetailsEnrollmentActions(driver);
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathContains(PATH);
            this.FragmentEqual(FRAGMENT);
            this.ElementDisplayed(gridContainer);

            if (id.HasValue && id.Value >= 0 && id.Value != Id)
            {
                UnableToLoadMessage = "[OfferingPeriodsDetailsEnrollment] Invalid id";
                return false;
            }

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[OfferingPeriodsDetailsEnrollment] Spinner is displayed";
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

        public EnrollmentProfile Open(int index)
        {
            Grid.ClickRow(index);
            return new EnrollmentProfile(driver).Load();
        }
    }
}
