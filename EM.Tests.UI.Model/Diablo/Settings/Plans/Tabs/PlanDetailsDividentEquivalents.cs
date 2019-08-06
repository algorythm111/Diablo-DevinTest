using EM.BusinessLogic.Awards.Enums;
using EM.Tests.UI.Model.Components;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs
{
    public class PlanDetailsDividendEquivalents : BaseEmPage<PlanDetailsDividendEquivalents>
    {
        const string PATH = "/em/Settings/Plan/Detail/";
        const string FRAGMENT = "/DividendEquivalents";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.Id)]
        IWebElement cpsuDividendEquivalentRate;

        [FindsBy(How = How.Id)]
        IWebElement cpsuDividendEquivalentVestingMethod;

        [FindsBy(How = How.Id)]
        IWebElement crsuDividendEquivalentRate;

        [FindsBy(How = How.Id)]
        IWebElement crsuDividendEquivalentVestingMethod;

        [FindsBy(How = How.Id)]
        IWebElement psuDividendEquivalentRate;

        [FindsBy(How = How.Id)]
        IWebElement psuDividendEquivalentVestingMethod;

        [FindsBy(How = How.Id)]
        IWebElement rsuDividendEquivalentRate;

        [FindsBy(How = How.Id)]
        IWebElement rsuDividendEquivalentVestingMethod;

#pragma warning restore 649
        #endregion

        readonly ILoadableComponent parentPage;
        readonly int? id;
        readonly string path;

        public PlanDetailsDividendEquivalents(IWebDriver driver)
            : this(driver, null, null) { }

        /// <summary>
        /// New Dividend
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="parentPage"></param>
        public PlanDetailsDividendEquivalents(IWebDriver driver, ILoadableComponent parentPage)
            : this(driver, null, parentPage) { }

        public PlanDetailsDividendEquivalents(IWebDriver driver, int? id, ILoadableComponent parentPage)
            : base(driver, TimeSpan.FromSeconds(30))
        {
            this.parentPage = parentPage;
            this.id = id;
            this.path = id == null ? PATH : PATH + "/" + id;
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathMatch(PATH);
            this.FragmentEqual(FRAGMENT);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[DividendEquivalents] Spinner is displayed";
                return false;
            }

            //return driver.CurrentPathMatches(PATH) && driver.CurrentFragmentEqualsTo(FRAGMENT);

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                driver.Open(path, FRAGMENT);
            }
        }

        public PlanDetailsDividendEquivalents SelectCpsuRate(string value)
        {
            cpsuDividendEquivalentRate.Set(value);
            return this;
        }

        public PlanDetailsDividendEquivalents SelectCpsuVestingMethod(string value)
        {
            cpsuDividendEquivalentVestingMethod.Set(value);
            return this;
        }

        public PlanDetailsDividendEquivalents SelectCrsuRate(string value)
        {
            crsuDividendEquivalentRate.Set(value);
            return this;
        }

        public PlanDetailsDividendEquivalents SelectCrsuRate(DividendEquivalentType value)
        {
            return SelectCrsuRate(value.GetDescription());
        }

        public PlanDetailsDividendEquivalents SelectCrsuVestingMethod(string value)
        {
            crsuDividendEquivalentVestingMethod.Set(value);
            return this;
        }

        public PlanDetailsDividendEquivalents SelectPsuRate(string value)
        {
            psuDividendEquivalentRate.Set(value);
            return this;
        }

        public PlanDetailsDividendEquivalents SelectPsuVestingMethod(string value)
        {
            psuDividendEquivalentVestingMethod.Set(value);
            return this;
        }

        public PlanDetailsDividendEquivalents SelectRsuRate(string value)
        {
            rsuDividendEquivalentRate.Set(value);
            return this;
        }

        public PlanDetailsDividendEquivalents SelectRsuRate(DividendEquivalentType value)
        {
            return SelectRsuRate(value.GetDescription());
        }

        public PlanDetailsDividendEquivalents SelectRsuVestingMethod(string value)
        {
            rsuDividendEquivalentVestingMethod.Set(value);
            return this;
        }
    }
}
