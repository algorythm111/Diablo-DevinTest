using EM.BusinessLogic.Awards.Enums;
using EM.Tests.UI.Model.Components;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs
{
    public class DividendEquivalents : BaseEmPage<DividendEquivalents>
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
        readonly string id;
        readonly string path;

        public DividendEquivalents(IWebDriver driver)
            : this(driver, null, null) { }

        /// <summary>
        /// New Dividend
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="parentPage"></param>
        public DividendEquivalents(IWebDriver driver, ILoadableComponent parentPage)
            : this(driver, null, parentPage) { }

        public DividendEquivalents(IWebDriver driver, string id, ILoadableComponent parentPage)
            : base(driver, TimeSpan.FromSeconds(30))
        {
            this.parentPage = parentPage;
            this.id = id;
            this.path = string.IsNullOrEmpty(id) ? PATH : PATH + "/" + id;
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

        public DividendEquivalents SelectCpsuRate(string value)
        {
            cpsuDividendEquivalentRate.Set(value);
            return this;
        }

        public DividendEquivalents SelectCpsuVestingMethod(string value)
        {
            cpsuDividendEquivalentVestingMethod.Set(value);
            return this;
        }

        public DividendEquivalents SelectCrsuRate(string value)
        {
            crsuDividendEquivalentRate.Set(value);
            return this;
        }

        public DividendEquivalents SelectCrsuRate(DividendEquivalentType value)
        {
            return SelectCrsuRate(value.GetDescription());
        }

        public DividendEquivalents SelectCrsuVestingMethod(string value)
        {
            crsuDividendEquivalentVestingMethod.Set(value);
            return this;
        }

        public DividendEquivalents SelectPsuRate(string value)
        {
            psuDividendEquivalentRate.Set(value);
            return this;
        }

        public DividendEquivalents SelectPsuVestingMethod(string value)
        {
            psuDividendEquivalentVestingMethod.Set(value);
            return this;
        }

        public DividendEquivalents SelectRsuRate(string value)
        {
            rsuDividendEquivalentRate.Set(value);
            return this;
        }

        public DividendEquivalents SelectRsuRate(DividendEquivalentType value)
        {
            return SelectRsuRate(value.GetDescription());
        }

        public DividendEquivalents SelectRsuVestingMethod(string value)
        {
            rsuDividendEquivalentVestingMethod.Set(value);
            return this;
        }
    }
}
