using System;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;

namespace EM.Tests.UI.Model.Diablo.Settings.Accounting
{
    public class EsppForfeiturePercentageList : BaseEmPage<EsppForfeiturePercentageList>
    {
        private const string PATH = "/em/Settings/Accounting/Index";
        private const string FRAGMENT = "/EsppForfeiturePercentage";

        public static class Column
        {
            public static readonly string ExperienceGroup = "Experience Group";
            public static readonly string EffectiveDate = "Effective Date";
            public static readonly string PurchasePeriodMonths = "Purchase Period Months";
            public static readonly string ForfeitureExperiencePercentage = "Forfeiture Experience Percentage";
            public static readonly string StatisticalForfeitureExperiencePercentage = "Statistical Forfeiture Experience Percentage";
        }

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.ClassName, Using = "ui-grid-contents-wrapper")]
        private IWebElement gridElement;

        [FindsBy(How = How.CssSelector, Using = "[ng-form='esppForfeiturePercentageForm'] #experienceGroupId[ng-model='ctrl.forfeiturepercentage.experienceGroupId']")]
        private IWebElement experienceGroupId;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='esppForfeiturePercentageForm'] #asofdate[name='asofdate'][ng-model='vm.dateModel']")]
        private IWebElement asofdate;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='esppForfeiturePercentageForm'] #ppmonths[ng-model='ctrl.forfeiturepercentage.ppmonths']")]
        private IWebElement ppmonths;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='esppForfeiturePercentageForm'] #forfeiturePct[name='forfeiturePct'][ng-model='ctrl.forfeiturepercentage.forfeiturePct']")]
        private IWebElement forfeiturePct;

        [FindsBy(How = How.CssSelector, Using = "[ng-form='esppForfeiturePercentageForm'] [ng-click='ctrl.persistForfeiture()']")]
        private IWebElement persistForfeiture;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='esppForfeiturePercentageForm'] [ng-click='ctrl.deleteSelected()']")]
        private IWebElement deleteSelected;

#pragma warning restore 649
        #endregion

        private ILoadableComponent parentPage;

        public UiGrid Grid { get; }

        public string ExperienceGroup => experienceGroupId.Value();
        public EsppForfeiturePercentageList SelectExperienceGroup(string value) => EnterValue(experienceGroupId, value);
        public DateTime EffectiveDate => GetDate(asofdate);
        public EsppForfeiturePercentageList EnterEffectiveDate(DateTime value) => EnterDate(asofdate, value);
        public string PurchasePeriodMonths => ppmonths.Value();
        public EsppForfeiturePercentageList SelectPurchasePeriodMonths(string value) => EnterValue(ppmonths, value);
        public decimal ForfeitureExperiencePercentage => GetDecimal(forfeiturePct);
        public EsppForfeiturePercentageList EnterForfeitureExperiencePercentage(decimal value) => EnterDecimal(forfeiturePct, value); public bool PercentageFlagged => DiabloHelper.IsInvalid(forfeiturePct);

        public EsppForfeiturePercentageList(IWebDriver driver) : this(driver, null) { }

        public EsppForfeiturePercentageList(IWebDriver driver, ILoadableComponent parentPage) : base(driver)
        {
            this.parentPage = parentPage;
            Grid = new UiGrid(driver, gridElement);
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

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.FragmentEqual(FRAGMENT);
            this.ElementDisplayed(gridElement);

            return true;
        }

        public Alert AddNew()
        {
            Alert.CloseAll(driver);
            persistForfeiture.Click();

            Alert.WaitSpinning(driver);
            return new Alert(driver).ExpectingSuccess().Load();
        }

        public Alert AddNewExpectingError()
        {
            Alert.CloseAll(driver);
            persistForfeiture.Click();

            Alert.WaitSpinning(driver);
            return new Alert(driver).ExpectingError().Load();
        }

        public void ClickDeleteSelected()
        {
            deleteSelected.Click();
        }

        public Alert DeleteSelectedAndConfirm()
        {
            Alert.CloseAll(driver);
            ClickDeleteSelected();

            new ConfirmDialog(driver).Load().Ok();
            return new Alert(driver).ExpectingSuccess().Load();
        }
    }
}
