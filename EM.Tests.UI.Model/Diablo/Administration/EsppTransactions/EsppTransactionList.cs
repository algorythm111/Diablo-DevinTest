using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;

namespace EM.Tests.UI.Model.Diablo.Administration.EsppTransactions
{
    public class EsppTransactionList : BaseEmPage<EsppTransactionList>
    {
        private static readonly string PATH = "/em/Administration/EsppTransactions/Index";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.ClassName, Using = "ui-grid-container")]
        private IWebElement uiGridContainer;

#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;

        public UiGrid Grid { get; }
        public EsppTransactionListActions Actions { get; }

        public EsppTransactionList(IWebDriver driver)
            : this(driver, null) { }

        public EsppTransactionList(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
            this.Grid = new UiGrid(driver, uiGridContainer);
            Actions = new EsppTransactionListActions(driver);
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.ElementDisplayed(uiGridContainer);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[EsppTransactionList] Spinner is displayed";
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

        public class EsppTransactionListActions : ActionsMenu<EsppTransactionListActions>
        {
            public bool RevealParticipantIdDisplayed => IsDisplayedByText(ActionOptions.RevealParticipantId);

            public EsppTransactionListActions(IWebDriver driver) : base(driver)
            {
            }
        }
    }
}
