using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;

namespace EM.Tests.UI.Model.Diablo.Administration.OfferingPeriods
{
    public class OfferingPeriodsPurchasePeriodContributions : BaseEmPage<OfferingPeriodsPurchasePeriodContributions>
    {
        private const string PATH_START = "/em/Administration/ESPPOfferingPeriods/Detail/";
        private const string FRAGMENT_START = "/PurchasePeriods/";
        private const string FRAGMENT_END = "/Contributions";

        public static class Column
        {
            public const string ParticipantId = "PARTICIPANT ID";
        }

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.Name, Using = "Contributions")]
        private IWebElement contributionsListPage;

        [FindsBy(How = How.ClassName, Using = "ui-grid-container")]
        private IWebElement gridContainer;

#pragma warning restore 649
        #endregion

        public UiGrid Grid { get; }
        public OfferingPeriodsPurchasePeriodContributionsActions Actions { get; }

        private readonly ILoadableComponent parentPage;
        private readonly int? offeringPeriodId;
        private readonly int? purchasePeriodId;
        private readonly string path;
        private readonly string fragment;

        public OfferingPeriodsPurchasePeriodContributions(IWebDriver driver)
            : this(driver, null, null, null) { }

        public OfferingPeriodsPurchasePeriodContributions(IWebDriver driver, int? offeringPeriodIdId, int? purchasePeriodId, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
            this.offeringPeriodId = offeringPeriodIdId;
            this.purchasePeriodId = purchasePeriodId;

            if (offeringPeriodIdId != null && purchasePeriodId != null)
            {
                this.path = $"{PATH_START}{offeringPeriodIdId}";
                this.fragment = $"{FRAGMENT_START}{purchasePeriodId}{FRAGMENT_END}";
            }

            Grid = new UiGrid(driver, gridContainer);
            Actions = new OfferingPeriodsPurchasePeriodContributionsActions(driver);
        }

        protected override bool EvaluateLoadedStatus()
        {
            ElementDisplayed(contributionsListPage);
            ElementDisplayed(gridContainer);

            if (offeringPeriodId.HasValue && offeringPeriodId.Value >= 0 && Ids[0] != offeringPeriodId)
            {
                SetUnableToLoadMessageAndThrow("Invalid offeringPeriodId");
            }

            if (purchasePeriodId.HasValue && purchasePeriodId.Value >= 0 && Ids[1] != purchasePeriodId)
            {
                SetUnableToLoadMessageAndThrow("Invalid purchasePeriodId");
            }

            EnsureSpinnerInactive();

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null && path != null && fragment != null)
            {
                parentPage.Load();
                driver.Open(path, fragment);
            }
            Grid.Load();
        }

    }
}
