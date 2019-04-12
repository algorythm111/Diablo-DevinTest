using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Enums;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;

namespace EM.Tests.UI.Model.Diablo.Settings.EsppLookups
{
    public class EsppLookupDetails : BaseEmPage<EsppLookupDetails>
    {
        private const string PATH_START = "/em/Settings/ESPPLookups/Detail";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.Id)]
        private IWebElement lookupcategory;

        [FindsBy(How = How.Id)]
        private IWebElement lookupValue;

        [FindsBy(How = How.Id)]
        private IWebElement lookupdescription;

#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;
        private readonly int? id;
        private string path;

        public EsppLookupDetailsActions Actions { get; }

        public EsppLookupDetails(IWebDriver driver)
            : this(driver, null, null) { }

        public EsppLookupDetails(IWebDriver driver, ILoadableComponent parentPage)
            : this(driver, parentPage, null) { }

        public EsppLookupDetails(IWebDriver driver, ILoadableComponent parentPage, int? number)
            : base(driver, TimeSpan.FromSeconds(30))
        {
            this.parentPage = parentPage;
            this.id = number;
            this.path = number == null ? null : number < 0 ? PATH_START : $"{PATH_START}/{number}";
            Actions = new EsppLookupDetailsActions(driver);
        }

        protected override bool EvaluateLoadedStatus()
        {
            if (path != null)
            {
                PathEqual(path);
            }
            else
            {
                PathContains(PATH_START);
            }
            ElementDisplayed(lookupcategory);
            EnsureSpinnerInactive();

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                driver.Open(path);
            }
        }

        public IReadOnlyCollection<string> LookupCategories => lookupcategory.Values();

        public string LookupCategory => lookupcategory.Value();

        public EsppLookupDetails SelectLookupCategory(string value)
        {
            lookupcategory.Set(value);
            return this;
        }

        public EsppLookupDetails SelectLookupCategory(int id)
        {
            new SelectElement(lookupcategory).SelectByValue($"number:{id}");
            return this;
        }

        public EsppLookupDetails SelectLookupCategory(EsppLookupCategory value)
        {
            return SelectLookupCategory((int)value);
        }

        public EsppLookupDetails EnterLookupValue(string value)
        {
            lookupValue.Set(value);
            return this;
        }

        public EsppLookupDetails EnterLookupDescription(string value)
        {
            lookupdescription.Set(value);
            return this;
        }

        public EsppLookupDetails Save(EsppLookupCategory esppCategory, string value, string description)
        {
            SelectLookupCategory(esppCategory);
            EnterLookupValue(value);
            EnterLookupDescription(description);
            return new EsppLookupDetailsActions(driver).Save();
        }
    }
}
