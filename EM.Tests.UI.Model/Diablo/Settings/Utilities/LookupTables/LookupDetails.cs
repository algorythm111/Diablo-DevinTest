using EM.Entities.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using EM.Tests.Core.Enums;

namespace EM.Tests.UI.Model.Diablo.Settings.Utilities.LookupTables
{
    public class LookupDetails : BaseEmPage<LookupDetails>
    {
        private const string PATH = "/em/Settings/Utilities/Index";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.Id)]
        private IWebElement lookupcategory;

        [FindsBy(How = How.Id)]
        private IWebElement lookupValue;

        [FindsBy(How = How.Id)]
        private IWebElement lookupdescription;

        [FindsBy(How = How.Id)]
        private IWebElement lookupCountries;
        /*
        [FindsBy(How = How.Id)]
        IWebElement lookupCountryCurrencyCountries;
        */
        [FindsBy(How = How.Id)]
        private IWebElement lookupCountryCurrencySymbol;

        [FindsBy(How = How.Id)]
        private IWebElement lookupCountryCurrencyAbbreviation;

        [FindsBy(How = How.Id)]
        private IWebElement lookupCountryCurrencyName;

        [FindsBy(How = How.Id)]
        private IWebElement lookupStates;

        [FindsBy(How = How.Id)]
        private IWebElement lookupDistricts;

        [FindsBy(How = How.Id)]
        private IWebElement lookupstateCountries;

        [FindsBy(How = How.Id)]
        private IWebElement lookupStockExchanges;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.addAll()']")]
        private IWebElement addAllButton;

#pragma warning restore 649
        #endregion

        // Number = null for new
        private string LookupTableDetails => $"/LookupTables/Details/{number}";

        private readonly ILoadableComponent parentPage;
        private readonly int? number;

        public LookupDetailsActions Actions { get; }

        public LookupDetails(IWebDriver driver)
            : this(driver, null, null) { }

        public LookupDetails(IWebDriver driver, ILoadableComponent parentPage)
            : this(driver, parentPage, null) { }

        public LookupDetails(IWebDriver driver, ILoadableComponent parentPage, int? number)
            : base(driver, TimeSpan.FromSeconds(30))
        {
            this.parentPage = parentPage;
            this.number = number;
            Actions = new LookupDetailsActions(driver);
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.FragmentContains(LookupTableDetails);
            this.ElementDisplayed(lookupcategory);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[LookupDetails] Spinner is displayed";
                return false;
            }

            if (LookupCategories.Count < 2)
            {
                UnableToLoadMessage = "[LookupDetails] No Lookup Categories";
                return false;
            }

            driver.WaitForPendingRequestsAndDigestCycle(TimeSpan.FromSeconds(15));

            if (SelectedLookupCategory == LookupCategory.CountryCurrency.GetDescription() && !lookupCountryCurrencySymbol.IsDisplayed())
            {
                this.ElementDisplayed(lookupCountryCurrencySymbol);
                /*
                UnableToLoadMessage = "[LookupDetails] Country Currency Symbol field is not displayed";
                return false;
                */
            }

            if (SelectedLookupCategory == LookupCategory.Country.GetDescription())
            {
                this.ElementDisplayed(lookupCountries);
            }

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                driver.Open(PATH, LookupTableDetails);
            }
        }

        public IReadOnlyCollection<string> LookupCategories => lookupcategory.Values();

        public string SelectedLookupCategory => lookupcategory.Value();

        public LookupDetails SelectLookupCategory(string value)
        {
            new SelectElement(lookupcategory).SelectByText(value);
            return this;
        }

        public LookupDetails SelectLookupCategory(LookupCategories value)
        {
            return SelectLookupCategory(value.GetDescription());
        }

        public LookupDetails SelectLookupCategory(LookupCategory value)
        {
            return SelectLookupCategory(value.GetDescription());
        }

        public LookupDetails EnterLookupValue(string value)
        {
            lookupValue.Set(value);
            return this;
        }

        public LookupDetails EnterLookupDescription(string value)
        {
            lookupdescription.Set(value);
            return this;
        }

        public LookupDetails SelectCountry(string value)
        {
            lookupCountries.SelectOptionOnceReady(value, 60);
            return this;
        }

        /// <summary>
        /// Select value for the 'Countries' dropdown when the 'Distincts / Regions' category is selected
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public LookupDetails SelectLookupDistricts(string value)
        {
            lookupDistricts.Set(value);
            return this;
        }

        public LookupDetails SelectLookupstateCountries(string value)
        {
            lookupstateCountries.Set(value);
            return this;
        }

        public LookupDetails SelectLookupStockExchanges(string value)
        {
            lookupStockExchanges.Set(value);
            return this;
        }

        public LookupDetails SelectLookupState(string value)
        {
            lookupStates.Set(value);
            return this;
        }

        public IReadOnlyList<string> LookupDistricts => new SelectElement(lookupDistricts).Options.Select(e => e.Text).ToList().AsReadOnly();

        public LookupDetails EnterCurrencySymbol(string value)
        {
            lookupCountryCurrencySymbol.Set(value);
            return this;
        }
        public LookupDetails EnterCurrencyAbbreviation(string value)
        {
            lookupCountryCurrencyAbbreviation.Set(value);
            return this;
        }

        public LookupDetails EnterCurrencyName(string value)
        {
            lookupCountryCurrencyName.Set(value);
            return this;
        }

        private void ClickAddAll()
        {
            addAllButton.Click();
        }

        public ConfirmDialog AddAllCountries()
        {
            ClickAddAll();
            return new ConfirmDialog(driver).Load();
        }

        public LookupDetails AddAllCountriesAndConfirm()
        {
            AddAllCountries().Ok();
            new Alert(driver, TimeSpan.FromMinutes(3)).ExpectingSucccess().Load();
            return this;
        }

        // conv method
        public LookupDetails Save(LookupCategories category, string value, string description)
        {
            SelectLookupCategory(category);
            this.EnterLookupValue(value);
            this.EnterLookupDescription(description);
            return new LookupDetailsActions(driver).Save();
        }
    }
}
