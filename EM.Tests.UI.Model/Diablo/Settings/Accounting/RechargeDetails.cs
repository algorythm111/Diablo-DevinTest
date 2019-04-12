using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.Model.Diablo.Settings.Accounting
{
    public class RechargeDetails : BaseEmPage<RechargeDetails>
    {
        private const string PATH = "/em/Settings/Accounting/Index";
        private const string FRAGMENT = "/RechargeDetails";

        #region Elements
#pragma warning disable 649
        [FindsBy(How = How.CssSelector, Using = ".card[is-open='ctrl.emvSection.open'] list-page[datapager='ctrl.emvSection.dataPager'] .ui-grid-container")]
        private IWebElement exerciseMarketValuesGrid;

        [FindsBy(How = How.CssSelector, Using = ".card[is-open='ctrl.leSection.open'] #rechargeLegalEntities")]
        private IWebElement legalEntitiesPanel;

        [FindsBy(How = How.CssSelector, Using = ".card[is-open='ctrl.crlSection.open'] list-page[datapager='ctrl.crlSection.dataPager'] .ui-grid-container")]
        private IWebElement countryRuleListGrid;
#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;

        public RechargeDetails(IWebDriver driver)
            : this(driver, null) { }

        public RechargeDetails(IWebDriver driver, ILoadableComponent parentPage) :
            base(driver)
        {
            this.parentPage = parentPage;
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
            this.ElementDisplayed(exerciseMarketValuesGrid);
            this.ElementDisplayed(legalEntitiesPanel);
            this.ElementDisplayed(countryRuleListGrid);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[RechargeDetails] Spinner is displayed";
                return false;
            }

            return true;
        }
    }
}
