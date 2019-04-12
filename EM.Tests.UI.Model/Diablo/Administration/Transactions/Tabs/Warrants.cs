using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;

namespace EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs
{
    public class Warrants : BaseEmPage<Warrants>
    {
        const string PATH = "/em/Administration/Transactions/Index";
        const string FRAGMENT = "/Transactions/Warrants";

        public static class Column
        {
            public static readonly string OwrnerName = "OWNER NAME";
            public static readonly string UnderliyingSecurity = "UNDERLYING SECURITY";
            public static readonly string Shares = "SHARES";
            public static readonly string IssueDate = "ISSUE DATE";
            public static readonly string ExpirationDate = "EXPIRATION DATE";
            public static readonly string Status = "STATUS";
        }

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.ClassName, Using = "ui-grid-container")]
        IWebElement gridContainer;

#pragma warning restore 649
        #endregion

        readonly ILoadableComponent parentPage;

        public UiGrid Grid { get; }

        public Warrants(IWebDriver driver)
            : this(driver, null) { }

        public Warrants(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;

            Grid = new UiGrid(driver, gridContainer);
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.FragmentEqual(FRAGMENT);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[Warrants] spinner is displayed";
                return false;
            }

            return true;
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

        public Warrants Filter(string participantLastName, string securityName, string shares)
        {
            var filters = new Dictionary<string, string[]>()
            {
                { Column.OwrnerName, new [] { participantLastName } },
                { Column.UnderliyingSecurity, new [] { securityName } },
                { Column.Shares, new [] { shares } },
            };

            Grid.FilterReset(filters);
            return this;
        }

        public WarrantDetails OpenWarrant(int index)
        {
            Grid.ClickRow(index);
            return new WarrantDetails(driver).Load();
        }

        public WarrantDetails OpenWarrant(string participantLastName, string securityName, string shares)
        {
            Filter(participantLastName, securityName, shares);
            if (Grid.Count != 1) throw new InvalidOperationException("Grid.Count != 1");
            return OpenWarrant(0);
        }
    }
}
