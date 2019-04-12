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

namespace EM.Tests.UI.Model.Diablo.Administration.Transactions
{
    public class NewSecurityTransactionOwner : BaseEmPage<NewSecurityTransactionOwner>
    {
        const string PATH = "/EM/Administration/Transactions/Index";
        const string FRAGMENT = "/Transactions/SecurityTransactions/NewTransaction/SelectSecurityOwner";

        public static class Column
        {
            public static readonly string ParticipantId = "PARTICIPANT ID";
        }

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.ClassName, Using = "ui-grid-container")]
        IWebElement gridContainer;

#pragma warning restore 649
        #endregion

        public UiGrid Grid { get; }

        readonly ILoadableComponent parentPage;

        public NewSecurityTransactionOwner(IWebDriver driver)
            : this(driver, null) { }

        public NewSecurityTransactionOwner(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver, TimeSpan.FromSeconds(30))
        {
            this.parentPage = parentPage;

            this.Grid = new UiGrid(driver, gridContainer);
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.FragmentEqual(FRAGMENT);
            this.ElementDisplayed(gridContainer);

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
    }
}
