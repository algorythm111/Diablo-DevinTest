using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;

namespace EM.Tests.UI.Model.Diablo.Settings.Securities.Tabs
{
    [Obsolete]
    public class BlackoutPeriodsEholders : BaseEmPage<BlackoutPeriodsEholders>
    {
        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.XPath, Using = "//*[@id='ctrl.insiderGroup.blackoutInsider']/..")]
        private IWebElement blackoutInsider;

        [FindsBy(How = How.XPath, Using = "//*[@id='ctrl.insiderGroup.section16Insider']/..")]
        private IWebElement section16Insider;

        [FindsBy(How = How.XPath, Using = "//*[@id='ctrl.insiderGroup.director']/..")]
        private IWebElement director;

        [FindsBy(How = How.XPath, Using = "//*[@id='ctrl.insiderGroup.namedExecutive']/..")]
        private IWebElement namedExecutive;

        [FindsBy(How = How.XPath, Using = "//*[@id='ctrl.insiderGroup.officers']/..")]
        private IWebElement officers;

        [FindsBy(How = How.XPath, Using = "//*[@id='ctrl.insiderGroup.tenPercentShareHolders']/..")]
        private IWebElement tenPercentShareHolders;

#pragma warning restore 649
        #endregion

        public BlackoutPeriodsEholders(IWebDriver Driver)
            : base(Driver, TimeSpan.FromSeconds(2))
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.ElementDisplayed(blackoutInsider);
            this.ElementDisplayed(section16Insider);
            this.ElementDisplayed(director);
            this.ElementDisplayed(namedExecutive);
            this.ElementDisplayed(officers);
            this.ElementDisplayed(tenPercentShareHolders);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = $"[{GetType().Name}] Spinner is displayed";
                return false;
            }

            return true;
        }

        protected override void ExecuteLoad()
        {
            //
        }

        public CheckboxElement BlackoutInsider => new CheckboxElement(blackoutInsider);
        public CheckboxElement Section16Insider => new CheckboxElement(section16Insider);
        public CheckboxElement Director => new CheckboxElement(director);
        public CheckboxElement NamedExecutive => new CheckboxElement(namedExecutive);
        public CheckboxElement Officers => new CheckboxElement(officers);
        public CheckboxElement TenPercentShareHolders => new CheckboxElement(tenPercentShareHolders);
    }
}
