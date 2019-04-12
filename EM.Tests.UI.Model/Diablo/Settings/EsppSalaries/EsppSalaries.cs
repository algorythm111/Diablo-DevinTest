using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;

namespace EM.Tests.UI.Model.Diablo.Settings
{
    public class EsppSalaries : BaseEmPage<EsppSalaries>
    {
        private const string PATH = "/em/Settings/EsppSalaries/Index";

        public static class Column
        {
            public const string NameLastFirst = "Name (Last, First)";
            public const string ParticipantId = "Participant ID";
            public const string Date = "Date";
            public const string AnnualSalary = "Annual Salary";
            public const string PayFrequency = "Pay Frequency";
        }

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.ClassName, Using = "ui-grid-container")]
        private IWebElement gridElement;

#pragma warning restore 649
        #endregion

        readonly ILoadableComponent parentPage;

        public EsppSalariesActions Actions { get; }
        public UiGrid Grid { get; }

        public EsppSalaries(IWebDriver driver)
            : this(driver, null) { }

        public EsppSalaries(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
            this.Grid = new UiGrid(driver, gridElement);
            Actions = new EsppSalariesActions(base.driver);
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[EsppSalaries] Spinner is displayed";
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
    }
}
