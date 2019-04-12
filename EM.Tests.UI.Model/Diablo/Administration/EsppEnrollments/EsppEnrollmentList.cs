using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;

namespace EM.Tests.UI.Model.Diablo.Administration.EsppTransactions
{
    public class EsppEnrollmentList : BaseEmPage<EsppEnrollmentList>
    {
        private static readonly string PATH = "/em/Administration/EsppEnrollments/Index";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.ClassName, Using = "ui-grid-container")]
        private IWebElement uiGridContainer;

#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;

        public UiGrid Grid { get; }
        public EsppEnrollmentListActions Actions { get; }

        public EsppEnrollmentList(IWebDriver driver)
            : this(driver, null) { }

        public EsppEnrollmentList(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
            this.Grid = new UiGrid(driver, uiGridContainer);
            Actions = new EsppEnrollmentListActions(driver);
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.ElementDisplayed(uiGridContainer);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[EsppEnrollmentList] Spinner is displayed";
                return false;
            }

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                driver.Open(PATH);
            }
            Grid.Load();
        }

        public static class Column
        {
            public static readonly string Name = "Name";
            public const string ParticipantId = "PARTICIPANT ID";
        }

        public class EsppEnrollmentListActions : ActionsMenu<EsppEnrollmentListActions>
        {
            public bool RevealParticipantIdDisplayed => IsDisplayedByText(ActionOptions.RevealParticipantId);

            public EsppEnrollmentListActions(IWebDriver driver) : base(driver)
            {
            }
        }
    }
}
