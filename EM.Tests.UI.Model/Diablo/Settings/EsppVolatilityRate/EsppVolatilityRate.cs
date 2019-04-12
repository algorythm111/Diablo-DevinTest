using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;

namespace EM.Tests.UI.Model.Diablo.Settings.EsppVolatilityRate
{
    public class EsppVolatilityRate : BaseEmPage<EsppVolatilityRate>
    {
        private const string PATH_START = "/em/Settings/ESPPVolatilityRate/Detail";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.Id)]
        private IWebElement esppSecurityList;

        [FindsBy(How = How.Id)]
        private IWebElement esppPlanList;

        [FindsBy(How = How.Id)]
        private IWebElement esppOfferingPeriodList;

        [FindsBy(How = How.Id)]
        private IWebElement esppPurchasePeriodList;

        [FindsBy(How = How.Id)]
        private IWebElement volatilityDate;

        [FindsBy(How = How.Id)]
        private IWebElement volatilityRate;

#pragma warning restore 649
        #endregion

        private ILoadableComponent parentPage;
        private string path;

        public EsppVolatilityRateActions Actions { get; }

        public EsppVolatilityRate(IWebDriver driver)
            : this(driver, null, null) { }

        public EsppVolatilityRate(IWebDriver driver, int? id, ILoadableComponent parentPage) : base(driver)
        {
            this.parentPage = parentPage;
            path = id < 0 ? PATH_START : id.HasValue ? PATH_START + "/" + id : null;
            Actions = new EsppVolatilityRateActions(driver);
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                driver.Open(path);
            }
        }

        protected override bool EvaluateLoadedStatus()
        {
            PathEqual(path);
            ElementDisplayed(esppSecurityList);
            ElementDisplayed(esppPlanList);
            ElementDisplayed(esppOfferingPeriodList);
            ElementDisplayed(esppPurchasePeriodList);
            EnsureSpinnerInactive();
            return true;
        }

        public string Security => esppSecurityList.Value();
        public string Plan => esppPlanList.Value();
        public string OfferingPeriod => esppOfferingPeriodList.Value();
        public string PurchasePeriod => esppPurchasePeriodList.Value();
        public IReadOnlyList<string> Securities => esppSecurityList.Values();
        public IReadOnlyList<string> Plans => esppPlanList.Values();
        public IReadOnlyList<string> OfferingPeriods => esppOfferingPeriodList.Values();
        public IReadOnlyList<string> PurchasePeriods => esppPurchasePeriodList.Values();
        public string VolatilityDate => volatilityDate.Value();
        public DateTime VolatilityDateAsDateTime => DiabloHelper.ParseDate(VolatilityDate);
        public string VolatilityRate => volatilityRate.Value();
        public decimal VolatilityRateAsDecimal => decimal.Parse(VolatilityRate);

        public EsppVolatilityRate SelectSecurity(string value)
        {
            esppSecurityList.Set(value);
            return new EsppVolatilityRate(driver).Load();
        }

        public EsppVolatilityRate SelectPlan(string value)
        {
            esppPlanList.Set(value);
            return new EsppVolatilityRate(driver).Load();
        }

        public EsppVolatilityRate SelectOfferingPeriod(string value)
        {
            esppOfferingPeriodList.Set(value);
            return new EsppVolatilityRate(driver).Load();
        }

        public EsppVolatilityRate SelectOfferingPeriod(int id)
        {
            new SelectElement(esppOfferingPeriodList).SelectByValue($"number:{id}");
            return new EsppVolatilityRate(driver).Load();
        }

        public EsppVolatilityRate SelectPurchasePeriod(string value)
        {
            esppPurchasePeriodList.Set(value);
            return this;
        }

        public EsppVolatilityRate EnterVolatilityDate(string value)
        {
            volatilityDate.Set(value);
            return this;
        }

        public EsppVolatilityRate EnterVolatilityDate(DateTime value)
        {
            return EnterVolatilityDate(DiabloHelper.Date(value));
        }

        public EsppVolatilityRate EnterVolatilityRate(string value)
        {
            volatilityRate.Set(value);
            return this;
        }

        public EsppVolatilityRate EnterVolatilityRate(decimal value)
        {
            return EnterVolatilityRate(value.ToString("N1"));
        }
    }
}
