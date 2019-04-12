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

namespace EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs
{
    public class PnqVestingEvents : BaseEmPage<PnqVestingEvents>
    {
        private const string PATH = "/em/Administration/Transactions/Index";
        private const string FRAGMENT = "/Transactions/PNQVestingEvents";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "a[ui-sref='Transactions.PNQVestingEvents'].tab-title-active")]
        private IWebElement activeTabElement;

        [FindsBy(How = How.ClassName, Using = "ui-grid-contents-wrapper")]
        private IWebElement gridContainer;

#pragma warning restore 649
        #endregion

        public UiGrid Grid { get; }
        public PnqVestingEventsActions Actions { get; }

        private readonly ILoadableComponent parentPage;

        public PnqVestingEvents(IWebDriver driver) : this(driver, null) { }

        public PnqVestingEvents(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
            Grid = new UiGrid(driver, gridContainer);
            Actions = new PnqVestingEventsActions(driver);
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.FragmentEqual(FRAGMENT);
            this.ElementDisplayed(activeTabElement);
            this.ElementDisplayed(gridContainer);
            EnsureSpinnerInactive();
            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                driver.Open(PATH, FRAGMENT);
            }
        }

        public static class Column
        {
            public const string Name = "NAME";
            public const string ParticipantId = "PARTICIPANT ID";
            public const string GrantNumber = "GRANT NUMBER";
            public const string Plan = "PLAN";
            public const string GrantDate = "GRANT DATE";
            public const string VestDate = "VEST DATE";
            public const string SharesGranted = "SHARES GRANTED";
            public const string IncrementalShares = "INCREMENTAL SHARES";
            public const string PerformanceCancelledShares = "PERFORMANCE CANCELLED SHARES";
        }
    }
}
