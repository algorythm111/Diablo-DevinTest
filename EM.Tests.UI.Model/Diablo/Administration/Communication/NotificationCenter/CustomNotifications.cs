using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;

namespace EM.Tests.UI.Model.Diablo.Administration.Communication
{
    public class CustomNotifications : BaseEmPage<CustomNotifications>
    {
        private const string PATH = "/em/Administration/Communication/Index";
        private const string FRAGMENT = "/NotificationCenter/CustomNotifications";

        public static class Column
        {
            public static readonly string NotificationEvent = "NOTIFICATION EVENT";
            public static readonly string From = "FROM";
            public static readonly string Subject = "SUBJECT";
            public static readonly string Message = "MESSAGE";
            public static readonly string LastUpdated = "LAST UPDATED";
        }

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.ClassName, Using = "ui-grid-container")]
        private IWebElement gridContainer;

#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;
        public UiGrid Grid { get; }
        public CustomNotificationsActions Actions { get; }

        public CustomNotifications(IWebDriver driver)
            : this(driver, null) { }

        public CustomNotifications(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
            Grid = new UiGrid(driver, gridContainer);
            Actions = new CustomNotificationsActions(driver);
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                driver.Open(PATH, FRAGMENT);
            }

            Grid.Load();
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.FragmentEqual(FRAGMENT);
            this.ElementDisplayed(gridContainer);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = $"[{GetType().Name}] Spinner is displayed";
                return false;
            }

            return true;
        }
    }
}
