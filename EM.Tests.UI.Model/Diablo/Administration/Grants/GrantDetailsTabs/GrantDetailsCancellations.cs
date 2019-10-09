using EM.BusinessLogic.Awards.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs
{
    public class GrantDetailsCancellations : BaseEmPage<GrantDetailsCancellations>
    {
        private static readonly string PATH = "/em/Administration/Grants/Detail/{type}/{id}";
        private static readonly string PATH_REGEXP = "/em/Administration/Grants/Detail/[A-Z]{3,5}/[\\d]+";
        private static readonly string FRAGMENT = "/Cancellations";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.createNewCancellation()']")]
        private IWebElement createNewCancellation;

        // Grant Info
        [FindsBy(How = How.Id)]
        private IWebElement participantId;

        [FindsBy(How = How.Id)]
        private IWebElement participantName;

        [FindsBy(How = How.Id)]
        private IWebElement grantNumber;

        [FindsBy(How = How.Id)]
        private IWebElement grantType;

        [FindsBy(How = How.Id)]
        private IWebElement grantDate;

        [FindsBy(How = How.Id)]
        private IWebElement participantStatus;

        [FindsBy(How = How.Id)]
        private IWebElement terminationDate;

        [FindsBy(How = How.Id)]
        private IWebElement granted;

        [FindsBy(How = How.Id)]
        private IWebElement vestedAndEarned;

        [FindsBy(How = How.Id)]
        private IWebElement cancelled;

        [FindsBy(How = How.Id)]
        private IWebElement shareBalance;


        [FindsBy(How = How.CssSelector, Using = "[ng-form='detailForm.cancellationsForm'] .card[is-open='ctrl.detailSection.open']")]
        private IWebElement cancellationDetailCard;

        [FindsBy(How = How.XPath, Using = "//*[contains(@ng-repeat, 'grant.cancellations')]")]
        private IList<IWebElement> detailElements;

#pragma warning restore 649
        #endregion

        public GrantDetailsActions Actions { get; }

        private string type;
        private string id;

        public GrantDetailsCancellations(IWebDriver driver)
            : this(driver, null, null, null) { }

        public GrantDetailsCancellations(IWebDriver driver, string type,
            string id, ILoadableComponent parentPage)
            : base(driver, parentPage)
        {
            this.type = type;
            this.id = id;
            Actions = new GrantDetailsActions(driver);
        }

        public GrantDetailsCancellations(IWebDriver driver, AwardType type,
            int id, ILoadableComponent parentPage)
            : this(driver, type.GetDescription(), id.ToString(), parentPage)
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            ElementDisplayed(cancellationDetailCard);

            if (GetPath() != null && !driver.CurrentPathEqualsTo(GetPath()))
            {
                UnableToLoadMessage = "invalid path";
                return false;
            }
            else if (!driver.CurrentPathMatches(PATH_REGEXP))
            {
                UnableToLoadMessage = "path does not match regexp";
                return false;
            }

            if (!driver.CurrentFragmentEqualsTo(FRAGMENT))
            {
                UnableToLoadMessage = "invalid fragment";
                return false;
            }

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "spinner is displayed";
                return false;
            }

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null && GetPath() != null)
            {
                parentPage.Load();
                driver.Open(GetPath(), FRAGMENT);
            }
        }

        private string GetPath()
        {
            if (!string.IsNullOrEmpty(type) && !string.IsNullOrEmpty(id))
            {
                return PATH.Replace("{type}", type).Replace("{id}", id);
            }
            return null;
        }

        public NewCancellationModal NewCancellationModal()
        {
            createNewCancellation.ScrollIntoView(false).Click();
            return new NewCancellationModal(driver).Load();
        }

        public GrantDetailsNewCancellation NewCancellation()
        {
            createNewCancellation.ScrollIntoView(false).Click();
            var newCancellationPage = new GrantDetailsNewCancellation(driver).Load();

            // For certain award types, a dialog is expected to appear:
            // "You are attempting to process a cancellation for performance banking / PNQs..."
            if (new[] { AwardType.PSSB, AwardType.PSUB, AwardType.CPSUB, AwardType.PNQ }.Contains(GrantTypeAsEnum))
                new ConfirmDialog(driver).Load().CtrlOk();

            return newCancellationPage;
        }

        public ConfirmDialog ClickNewCancellationExpectingRedirectAndDialog()
        {
            createNewCancellation.ScrollIntoView(false).Click();
            new GrantDetailsNewCancellation(driver).Load();
            return new ConfirmDialog(driver).Load();
        }

        public ConfirmDialog ClickNewCancellationExpectingDialog()
        {
            createNewCancellation.ScrollIntoView(false).Click();
            return new ConfirmDialog(driver).Load();
        }

        // getters
        public string ParticipantId => participantId.Value();
        public string ParticipantName => participantName.Value();
        public string GrantNumber => grantNumber.Value();
        public string GrantType => grantType.Value();
        public AwardType GrantTypeAsEnum => GrantType.GetValueFromDescription<AwardType>();
        public string GrantDate => grantDate.Value();
        public string ParticipantStatus => participantStatus.Value();
        public string TerminationDate => terminationDate.Value();
        public DateTime? TerminationDateAsDateTime => TerminationDate == "" ? (DateTime?)null : DiabloHelper.ParseDate(TerminationDate);
        public string Granted => granted.Value();
        public decimal GrantedAsDecimal => decimal.Parse(Granted);
        public string VestedAndEarned => vestedAndEarned.Value();
        public decimal VestedAndEarnedAsDecimal => decimal.Parse(VestedAndEarned);
        public string Cancelled => cancelled.Value();
        public decimal CancelledAsDecimal => decimal.Parse(Cancelled);
        public string OutstandingShares => shareBalance.Value();
        public decimal OutstandingSharesAsDecimal => decimal.Parse(OutstandingShares);

        public List<Item> Items
        {
            get { return detailElements.Select(e => new Item(e)).ToList(); }
        }

        public class Item : BaseComponent
        {
            #region Elements
#pragma warning disable 649

            [FindsBy(How = How.XPath, Using = ".//*[contains(@ng-value, 'cancellation.cancellationDate')]")]
            private IWebElement cancellationDate;

            [FindsBy(How = How.XPath, Using = ".//*[contains(@ng-value, 'cancellation.cancellationReason')]")]
            private IWebElement cancellationReason;

            [FindsBy(How = How.XPath, Using = ".//*[contains(@ng-value, 'cancellation.sharesCancelled')]")]
            private IWebElement sharesCancelled;

            [FindsBy(How = How.XPath, Using = ".//*[contains(@ng-value, 'cancellation.deUsCancelled')]")]
            private IWebElement deUsCancelled;

            [FindsBy(How = How.XPath, Using = ".//*[contains(@date-model, 'cancellation.effectiveDate')]")]
            private IWebElement effectiveDate;

            [FindsBy(How = How.CssSelector, Using = "[ng-form='detailForm.cancellationsForm'] [ng-click='ctrl.deleteCancellation($index)']")]
            private IWebElement deleteCancellation;

#pragma warning restore 649
            #endregion

            private IWebElement element;

            public Item(IWebElement element)
                : base(element)
            {
                this.element = element;
            }

            public string CancellationDate => cancellationDate.Value();
            public DateTime CancellationDateAsDateTime => DiabloHelper.ParseDate(CancellationDate);

            public string Reason => cancellationReason.Value();

            public CancellationReason ReasonAsEnum => Reason.GetValueFromDescription<CancellationReason>();

            public decimal SharesCancelled => decimal.Parse(sharesCancelled.Value());

            public decimal DeSharesCancelled => decimal.Parse(deUsCancelled.Value());
            public bool DeSharesCancelledDisplayed => deUsCancelled.IsDisplayed();

            public string EffectiveDate => effectiveDate.Value();
            public DateTime EffectiveDateAsDateTime => DiabloHelper.ParseDate(EffectiveDate);

            public bool DeleteCancellationDisplayed => deleteCancellation.IsDisplayed();
            public bool DeleteCancellationEnabled => deleteCancellation.IsEnabled();

            public void DeleteCancellation()
            {
                deleteCancellation.Click();
            }
        }
    }
}
