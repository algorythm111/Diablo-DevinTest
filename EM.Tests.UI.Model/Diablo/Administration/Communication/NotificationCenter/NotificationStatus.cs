using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;

namespace EM.Tests.UI.Model.Diablo.Administration.Communication.NotificationCenter
{
    public class NotificationStatus : BaseEmPage<NotificationStatus>
    {
        private const string PATH = "/em/Administration/Communication/Index";
        private const string FRAGMENT = "/NotificationCenter/NotificationStatus";

        public static class Column
        {
            public static readonly string FirstName = "FIRST NAME";
            public static readonly string LastName = "LAST NAME";
            public static readonly string EmailAddress = "EMAIL ADDRESS";
            //EQUITYHOLDERCODE field should be changed to PARTICIPANT ID in the future
            public static readonly string EquityHolderCode = "EQUITYHOLDERCODE";
            public static readonly string EmailStatus = "EMAIL STATUS";

        }

        #region Elements

#pragma warning disable 649, 169

        [FindsBy(How = How.CssSelector, Using = "a[ui-sref='NotificationCenter.NotificationStatus']")]
        private IWebElement notificationStatusTab;

        [FindsBy(How = How.CssSelector, Using = "a[ui-sref='NotificationCenter.NotificationStatus'].tab-title-active")]
        private IWebElement notificationStatusTabActive;

        [FindsBy(How = How.ClassName, Using = "ui-grid-container")]
        private IWebElement gridContainer;


#pragma warning restore 649, 169

        #endregion

        public UiGrid Grid { get; }

        public NotificationStatus(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver, parentPage)
        {
            Grid = new UiGrid(driver, gridContainer);
        }

        public NotificationStatus(IWebDriver driver)
            : this(driver, null) { }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                driver.Open(PATH, FRAGMENT);
            }
        }
        
        protected override bool EvaluateLoadedStatus()
        {
            PathEqual(PATH);
            FragmentEqual(FRAGMENT);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[ActivationNotifications] spinner is displayed";
                log.Debug(UnableToLoadMessage);
                return false;
            }

            ElementDisplayed(notificationStatusTabActive);
            
            return true;
        }

    }
}
