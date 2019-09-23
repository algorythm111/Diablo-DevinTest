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

namespace EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs
{
    public class LongShares : BaseEmPage<LongShares>
    {
        private const string PATH = "/em/Administration/Transactions/Index";
        private const string FRAGMENT = "/Transactions/LongShares";

        public static class Column
        {
            public static readonly string ParticipantId = "PARTICIPANT ID";
            public static readonly string Name = "NAME";
            public static readonly string Status = "STATUS";
            public static readonly string SourceId = "SOURCE ID";

        }

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "a[ui-sref='Transactions.LongShares'].tab-title-active")]
        private IWebElement activeTabElement;

        [FindsBy(How = How.ClassName, Using = "ui-grid-container")]
        private IWebElement gridContainer;

#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;

        public UiGrid Grid { get; }

        public LongShares(IWebDriver driver) : this(driver, null)
        {
        }

        public LongShares(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
            Grid = new UiGrid(driver, gridContainer);
        }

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
            this.PathEqual(PATH);
            this.FragmentEqual(FRAGMENT);
            this.ElementDisplayed(activeTabElement);
            this.ElementDisplayed(gridContainer);
            EnsureSpinnerInactive();
            return true;
        }
    }
}
