using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Taxes.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Model.Diablo.Settings.Utilities.TaxItems
{
    public class TaxItemDetail : BaseEmPage<TaxItemDetail>
    {
        const string PATH = "/em/Settings/Utilities/Index";
        const string FRAGMENT = "/TaxItems/Details/";

        #region Elements

#pragma warning disable 649
        [FindsBy(How = How.Id, Using = "taxitem.name")]
        IWebElement name;

        [FindsBy(How = How.Id, Using = "taxitem.code")]
        IWebElement code;

        [FindsBy(How = How.XPath, Using = "//*[@id='textitem.defaultTaxItem']/..")]
        IWebElement defaultTaxItemCheckbox;

        [FindsBy(How = How.XPath, Using = "//*[@id='textitem.isFICAMedicare']/..")]
        IWebElement ficaMedicareCheckbox;

        [FindsBy(How = How.Id, Using = "taxItem.City")]
        IWebElement City;

        [FindsBy(How = How.Id, Using = "taxItem.districtRegion")]
        IWebElement districtOrRegion;

        [FindsBy(How = How.Id, Using = "taxItem.stateProvince")]
        IWebElement stateOrProvince;

        [FindsBy(How = How.Id, Using = "taxItem.country")]
        IWebElement country;

        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.taxItem.brokerJurisdictionDesc']")]
        IWebElement brokerJurisdictionDesc;

        #region ApplyTo

        [FindsBy(How = How.Id)]
        IWebElement Residence;

        [FindsBy(How = How.Id)]
        IWebElement Work;

        [FindsBy(How = How.Id)]
        IWebElement Home;

        [FindsBy(How = How.Id)]
        IWebElement Host;

        #endregion

        #region Rounding

        [FindsBy(How = How.Id)]
        IWebElement Down;

        [FindsBy(How = How.Id)]
        IWebElement FIVE4;

        [FindsBy(How = How.Id)]
        IWebElement Up;

        #endregion

        [FindsBy(How = How.Id, Using = "taxItem.Precision")]
        IWebElement precision;

        [FindsBy(How = How.Id, Using = "taxItem.MinAnnualSupplementalCompensation")]
        IWebElement minAnnualSupplementalCompensation;

        [FindsBy(How = How.Id, Using = "taxItem.MaxAnnualSupplementalCompensation")]
        IWebElement maxAnnualSupplementalCompensation;

        [FindsBy(How = How.Id)]
        IWebElement effectiveDate;

        #region Type

        [FindsBy(How = How.Id)]
        IWebElement Rate;

        [FindsBy(How = How.Id)]
        IWebElement Amount;

        #endregion

        [FindsBy(How = How.Id, Using = "newTaxItemRate.rate")]
        IWebElement rate;

        [FindsBy(How = How.Id, Using = "newTaxItemRate.AnnualSalaryLimit")]
        IWebElement annualSalaryLimit;

        [FindsBy(How = How.Id)]
        IWebElement AddNew;

        [FindsBy(How = How.Id)]
        IWebElement DeleteSelected;

        [FindsBy(How = How.ClassName, Using = "accounting-grid")]
        IWebElement gridContainer;

#pragma warning restore 649

        #endregion

        public UiGrid Grid { get; }
        public TaxItemDetailsActions Actions { get; }

        readonly ILoadableComponent parentPage;
        readonly int id;
        readonly string fragment;

        public TaxItemDetail(IWebDriver driver)
            : this(driver, 0, null) { }

        public TaxItemDetail(IWebDriver driver, ILoadableComponent parentPage)
            : this(driver, -1, parentPage) { }

        public TaxItemDetail(IWebDriver driver, int id, ILoadableComponent parentPage)
            : base(driver, TimeSpan.FromSeconds(30))
        {
            this.parentPage = parentPage;
            this.id = id;

            Grid = new UiGrid(driver, gridContainer);
            Actions = new TaxItemDetailsActions(driver);

            fragment = id > 0 ? FRAGMENT + id : FRAGMENT;
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.FragmentContains(fragment);
            this.ElementDisplayed(country);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[TaxItemDetail] Spinner is displayed";
                return false;
            }

            if (!Countries.Any())
            {
                UnableToLoadMessage = "[TaxItemDetail] No countries";
                return false;
            }

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                driver.Open(PATH, fragment);
            }
            Grid.Load();
        }

        public CheckboxElement DefaultTaxItem => new CheckboxElement(defaultTaxItemCheckbox);
        public CheckboxElement FicaMedicare => new CheckboxElement(ficaMedicareCheckbox);
        public IReadOnlyList<string> Countries => country.Values();
        public IReadOnlyList<string> StatesOrProvinces => stateOrProvince.Values();
        public bool BrokerJurisdictionDisplayed => brokerJurisdictionDesc.IsDisplayed();
        public string DistrictRegion => districtOrRegion.Value();

        #region Setters

        public TaxItemDetail EnterTaxItemName(string value)
        {
            name.Set(value);
            return this;
        }

        public TaxItemDetail EnterTaxCode(string value)
        {
            code.Set(value);
            return this;
        }

        public TaxItemDetail SelectCountry(string value)
        {
            country.Set(value);
            return this;
        }

        public TaxItemDetail SelectStateProvince(string value)
        {
            stateOrProvince.Set(value);
            return this;
        }

        public TaxItemDetail SelectDistrictRegion(string value)
        {
            districtOrRegion.Set(value);
            return this;
        }

        public TaxItemDetail EnterCity(string value)
        {
            City.Set(value);
            return this;
        }

        public TaxItemDetail Apply(TaxAddressApplication value)
        {
            switch (value)
            {
                case TaxAddressApplication.Residence: return ApplyToResidence();
                case TaxAddressApplication.Work: return ApplyToWork();
                case TaxAddressApplication.Home: return ApplyToHome();
                case TaxAddressApplication.Host: return ApplyToHost();
                default: throw new InvalidOperationException();
            }
        }

        public TaxItemDetail ApplyToResidence()
        {
            Residence.Click();
            return this;
        }

        public TaxItemDetail ApplyToWork()
        {
            Work.Click();
            return this;
        }

        public TaxItemDetail ApplyToHome()
        {
            Home.Click();
            return this;
        }

        public TaxItemDetail ApplyToHost()
        {
            Host.Click();
            return this;
        }

        public TaxItemDetail Rounding(RoundingRule value)
        {
            switch (value)
            {
                case RoundingRule.Down:
                    RoundingDown();
                    break;
                case RoundingRule.Standard54:
                    RoundingStandard54();
                    break;
                case RoundingRule.Up:
                    RoundingUp();
                    break;
            }
            return this;
        }

        public TaxItemDetail RoundingDown()
        {
            Down.Click();
            return this;
        }

        public TaxItemDetail RoundingStandard54()
        {
            FIVE4.Click();
            return this;
        }

        public TaxItemDetail RoundingUp()
        {
            Up.Click();
            return this;
        }

        public TaxItemDetail SelectPrecision(string value)
        {
            precision.Set(value);
            return this;
        }

        public TaxItemDetail SelectPrecision(int value)
        {
            return SelectPrecision(value.ToString());
        }

        public TaxItemDetail EnterMinAnnualSupplementalCompensation(string value)
        {
            minAnnualSupplementalCompensation.Set(value);
            return this;
        }

        public TaxItemDetail EnterMinAnnualSupplementalCompensation(decimal value)
        {
            return EnterMinAnnualSupplementalCompensation(value.ToString());
        }

        public TaxItemDetail EnterMaxAnnualSupplementalCompensation(string value)
        {
            maxAnnualSupplementalCompensation.Set(value);
            return this;
        }

        public TaxItemDetail EnterMaxAnnualSupplementalCompensation(decimal value)
        {
            return EnterMaxAnnualSupplementalCompensation(value.ToString());
        }

        public TaxItemDetail EnterEffectiveDate(string value)
        {
            effectiveDate.Set(value);
            return this;
        }

        public enum TaxType
        {
            Rate, Amount
        }

        public TaxItemDetail SelectTaxType(TaxType value)
        {
            switch (value)
            {
                case TaxType.Rate:
                    RateType();
                    break;
                case TaxType.Amount:
                    AmountType();
                    break;
                default:
                    break;
            }
            return this;
        }

        public TaxItemDetail RateType()
        {
            Rate.Click();
            return this;
        }

        public TaxItemDetail AmountType()
        {
            Amount.Click();
            return this;
        }

        public TaxItemDetail EnterRateAccount(string value)
        {
            rate.Set(value);
            return this;
        }

        public TaxItemDetail EnterRateAccount(decimal value)
        {
            return EnterRateAccount(value.ToString());
        }

        public TaxItemDetail EnterWithholdingSalaryLimit(string value)
        {
            annualSalaryLimit.Set(value);
            return this;
        }

        public TaxItemDetail EnterWithholdingSalaryLimit(decimal value)
        {
            return EnterWithholdingSalaryLimit(value.ToString());
        }

        public TaxItemDetail ClickAddNew()
        {
            AddNew.Click();
            return this;
        }

        public TaxItemDetail AddNewItem(DateTime date, TaxType type, decimal rate, decimal whLimit = -1)
        {
            EnterEffectiveDate(DiabloHelper.Date(date));
            SelectTaxType(type);
            EnterRateAccount(rate);
            if (whLimit >= 0) EnterWithholdingSalaryLimit(whLimit);
            ClickAddNew();
            return this;
        }

        public ConfirmDialog ClickDeleteSelected()
        {
            DeleteSelected.Click();
            return new ConfirmDialog(driver).Load();
        }

        public TaxItemDetail DeleteSelectedAndConfirm()
        {
            ClickDeleteSelected().Ok();
            return Load();
        }


        #endregion

        public TaxItemDetail Create(string name, string code, string country, TaxAddressApplication to, RoundingRule round, int precision)
        {
            EnterTaxItemName(name);
            EnterTaxCode(code);
            SelectCountry(country);
            Apply(to);
            Rounding(round);
            SelectPrecision(precision);
            new TaxItemDetailsActions(driver).Save();
            return new TaxItemDetail(driver).Load();
        }
    }
}
