using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Settings.ForfeiturePercentage
{
    public class EsppForfeiturePercentageDetail : BaseEmPage<EsppForfeiturePercentageDetail>
    {
        private const string PATH = "/em/Settings/ESPPForfeiturePercentage/Detail";
        private const string FRAGMENT = "/Profile";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.Id)]
        private IWebElement experienceGroupId;

        [FindsBy(How = How.Id)]
        private IWebElement asofdate;

        [FindsBy(How = How.Id)]
        private IWebElement ppmonths;

        [FindsBy(How = How.Id)]
        private IWebElement forfeiturePct;

#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;

        public EsppForfeiturePercentageDetailActions Actions { get; }

        public EsppForfeiturePercentageDetail(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver, TimeSpan.FromSeconds(30))
        {
            this.parentPage = parentPage;
            Actions = new EsppForfeiturePercentageDetailActions(driver);
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.FragmentEqual(FRAGMENT);
            this.ElementDisplayed(experienceGroupId);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[EsppForfeiturePercentageDetail] Spinner is displayed";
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
        }

        public EsppForfeiturePercentageDetail EnterEffectiveDate(string v)
        {
            asofdate.Set(v);
            return this;
        }

        public EsppForfeiturePercentageDetail EnterEffectiveDate(DateTime v)
        {
            return EnterEffectiveDate(DiabloHelper.Date(v));
        }

        public EsppForfeiturePercentageDetail EnterPercentage(string v)
        {
            forfeiturePct.Set(v);
            return this;
        }

        public EsppForfeiturePercentageDetail EnterPercentage(decimal v)
        {
            return EnterPercentage(v.ToString());
        }

        public bool PercentageFlagged => DiabloHelper.IsInvalid(forfeiturePct);

        public SelectElement PurchasePeriodMonths => new SelectElement(ppmonths);
    }
}
