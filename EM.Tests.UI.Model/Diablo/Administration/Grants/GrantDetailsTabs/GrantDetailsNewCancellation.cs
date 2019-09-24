using EM.BusinessLogic.Awards.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs
{
    public class GrantDetailsNewCancellation : BaseEmPage<GrantDetailsNewCancellation>
    {
        private static readonly string PATH = "/em/Administration/Grants/Detail/{type}/{id}";
        private static readonly string PATH_REGEXP = "/em/Administration/Grants/Detail/[A-Z]{3,5}/[\\d]+";
        private static readonly string FRAGMENT = "/Cancellations/NewCancellation";

        #region Elements
#pragma warning disable 649, 169

        // Grant Info
        [FindsBy(How = How.Id)]
        private IWebElement participantId;

        [FindsBy(How = How.Id)]
        private IWebElement participantName;

        [FindsBy(How = How.Id)]
        private IWebElement hireDate;

        [FindsBy(How = How.Id)]
        private IWebElement grantNumber;

        [FindsBy(How = How.Id)]
        private IWebElement grantType;

        [FindsBy(How = How.Id)]
        private IWebElement grantDate;

        [FindsBy(How = How.Id)]
        private IWebElement participantStatus;

        [FindsBy(How = How.Id)]
        private IWebElement sharesGranted;


        [FindsBy(How = How.Id)]
        private IWebElement cancellationDate;

        [FindsBy(How = How.Id)]
        private IWebElement effectiveDate;

        [FindsBy(How = How.Id)]
        private IWebElement enteredCancelPercentage;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.applyChanges()']")]
        private IWebElement applyChanges;


        [FindsBy(How = How.XPath, Using = "//*[contains(@ng-repeat, 'ctrl.cancellation.vestingSegments')]")]
        private IList<IWebElement> vestingSegments;

        [FindsBy(How = How.XPath, Using = "//*[contains(@ng-repeat, 'deu.vestingSegments')]")]
        private IList<IWebElement> deuVestingSegments;

#pragma warning restore 649, 169
        #endregion

        public GrantDetailsNewCancellationActions CancellationActions { get; }

        public IList<Item> Items => vestingSegments.Select(e => new Item(e)).ToList();
        public IList<Item> DeuItems => deuVestingSegments.Select(e => new Item(e)).ToList();

        public GrantDetailsNewCancellation(IWebDriver driver)
            : base(driver)
        {
            CancellationActions = new GrantDetailsNewCancellationActions(driver);
        }

        protected override bool EvaluateLoadedStatus()
        {
            PathMatch(PATH_REGEXP);
            FragmentEqual(FRAGMENT);
            ElementDisplayed(applyChanges);
            EnsureSpinnerInactive();

            return true;
        }

        protected override void ExecuteLoad()
        {
        }

        public decimal SharesGranted => GetDecimal(sharesGranted);

        public DateTime CancellationDate => DiabloHelper.ParseDate(cancellationDate.Value());
        public bool IsCancellationDateInvalid => DiabloHelper.IsInvalid(cancellationDate);
        public DateTime EffectiveDate => DiabloHelper.ParseDate(effectiveDate.Value());
        public decimal? CancellationPercentage => GetNullableDecimal(enteredCancelPercentage);
        public bool IsCancellationPercentageInvalid => DiabloHelper.IsInvalid(enteredCancelPercentage);
        public void EnterCancellationDate(string value)
        {
            cancellationDate.Set(value);
            cancellationDate.SendKeys(Keys.Tab);
            driver.WaitForPendingRequestsAndDigestCycle();
        }
        public void EnterCancellationDate(DateTime value) => EnterCancellationDate(DiabloHelper.Date(value));
        public void EnterEffectiveDate(DateTime value)
        {
            effectiveDate.Set(value);
            effectiveDate.SendKeys(Keys.Tab);
            driver.WaitForPendingRequestsAndDigestCycle();
        }
        public void EnterCancellationPercentage(decimal value) => enteredCancelPercentage.Set(value.ToString());
        public void EnterCancellationPercentage(string value) => enteredCancelPercentage.Set(value);

        public void ApplyPercentage()
        {
            applyChanges.Click();
            new ConfirmDialog(driver).Load().Ok();
        }

        public void ApplyPercentage(DateTime cancellationDate, DateTime effectiveDate, decimal percentage)
        {
            EnterCancellationDate(cancellationDate);
            EnterEffectiveDate(effectiveDate);
            EnterCancellationPercentage(percentage);
            ApplyPercentage();
        }

        //public Alert ApplyPercentageExpectingError()
        //{
        //    applyChanges.Click();
        //    return new Alert(driver).ExpectingError().Load();
        //}

        public class Item : BaseComponent
        {
            #region Elements
#pragma warning disable 649

            [FindsBy(How = How.XPath, Using = ".//*[contains(@ng-value, 'segment.vestDate')]")]
            private IWebElement vestDate;

            [FindsBy(How = How.XPath, Using = ".//*[contains(@ng-value, 'segment.vested')]")]
            private IWebElement vested;

            [FindsBy(How = How.XPath, Using = ".//*[contains(@ng-value, 'segment.cancelled')]")]
            private IWebElement cancelled;

            [FindsBy(How = How.XPath, Using = ".//*[contains(@ng-value, 'segment.unvested')]")]
            private IWebElement unvested;

            [FindsBy(How = How.XPath, Using = ".//*[contains(@ng-model, 'segment.continueToVest')]")]
            private IWebElement continueToVest;

            [FindsBy(How = How.XPath, Using = ".//*[contains(@ng-model, 'segment.cancel')]")]
            private IWebElement cancel;

            [FindsBy(How = How.XPath, Using = ".//*[contains(@ng-model, 'segment.cancellationReason')]")]
            private IWebElement cancellationReason;

#pragma warning restore 649
            #endregion

            private IWebElement element;

            public Item(IWebElement element)
                : base(element)
            {
                this.element = element;
            }

            public DateTime VestDate => DiabloHelper.ParseDate(vestDate.Value());
            public decimal Vested => decimal.Parse(vested.Value(), NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands);
            public decimal Cancelled => decimal.Parse(cancelled.Value(), NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands);
            public decimal Unvested => decimal.Parse(unvested.Value(), NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands | NumberStyles.AllowLeadingSign);
            public decimal ContinueToVest => decimal.Parse(continueToVest.Value(), NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands);
            public decimal Cancel => decimal.Parse(cancel.Value(), NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands | NumberStyles.AllowLeadingSign);
            public bool IsCancelInvalid => DiabloHelper.IsInvalid(cancel);
            public bool CancelEnabled => cancel.IsEnabled();
            public void EnterCancel(decimal value) => cancel.Set(value.ToString());
            public void EnterCancel(string value) => cancel.Set(value);
            public CancellationReason? CancellationReason => cancellationReason.Value().GetNullableValueFromDescription<CancellationReason>();
            public bool CancellationReasonEnabled => cancellationReason.IsEnabled();
            public void SelectCancellationReason(CancellationReason value) => cancellationReason.Set(value.GetDescription());
        }

        public class GrantDetailsNewCancellationActions : ActionsMenu<GrantDetailsNewCancellationActions>
        {
            public GrantDetailsNewCancellationActions(IWebDriver driver)
                : base(driver)
            {
            }

            public GrantDetailsCancellations ProcessCancellations()
            {
                ClickOnAction(ActionOptions.ProcessCancellations);
                Alert.WaitSpinning(driver);
                new Alert(driver).ExpectingSuccess().Load();
                driver.WaitForDiabloSpinner();
                return new GrantDetailsCancellations(driver).Load();
            }

            public Alert ProcessCancellationsExpectingError()
            {
                Alert.CloseAll(driver);
                ClickOnAction(ActionOptions.ProcessCancellations);
                Alert.WaitSpinning(driver);
                return new Alert(driver).ExpectingError().Load();
            }

            public GrantDetailsCancellations Exit()
            {
                ClickOnAction(ActionOptions.ExitWithoutSaving);
                return new GrantDetailsCancellations(driver).Load();
            }
        }
    }
}
