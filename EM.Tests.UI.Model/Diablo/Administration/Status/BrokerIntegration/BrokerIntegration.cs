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

namespace EM.Tests.UI.Model.Diablo.Administration.Status.BrokerIntegration
{
    public class BrokerIntegrationList : BaseEmPage<BrokerIntegrationList>
    {
        private const string PATH = "/em/Administration/Status/Index";
        private const string FRAGMENT = "/BrokerInterface";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.ClassName, Using = "ui-grid-container")]
        private IWebElement gridContainer;

#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;

        public UiGrid Grid { get; }
        public BrokerIntegrationActions Actions { get; }

        public BrokerIntegrationList(IWebDriver driver)
            : this(driver, null) { }

        public BrokerIntegrationList(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
            this.Grid = new UiGrid(driver, gridContainer);
            this.Actions = new BrokerIntegrationActions(driver);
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
            EnsureUrl(PATH, FRAGMENT);
            ElementDisplayed(gridContainer);
            EnsureSpinnerInactive();
            return true;
        }

        public static class Column
        {
            public static readonly string ScheduledTime = "SCHEDULED TIME";
            public static readonly string FileType = "FILE TYPE";
            public static readonly string TransferType = "TRANSFER TYPE";
            public static readonly string Status = "STATUS";
            public static readonly string Retries = "RETRIES";
            public static readonly string LastAttemptedTime = "LAST ATTEMPTED TIME";
            public static readonly string Message = "MESSAGE";
        }
    }
}
