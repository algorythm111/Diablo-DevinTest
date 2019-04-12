using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.Model.Diablo.Administration.Transactions
{
    public class TransferSharesPage : BaseEmPage<TransferSharesPage>
    {
        private const string PATH = "/EM/Administration/Transactions/Index";
        private const string FRAGMENT_PATTERN = @"/Transactions/SecurityTransactions/\d+/TransferShares";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "date-picker-input#transferDate input#transferDate ")]
        private IWebElement transferDate;

        [FindsBy(How = How.CssSelector, Using = ".card-body [ng-value^='ctrl.selectedTransaction.sharesIssued']")]
        private IWebElement sharesIssued;

        [FindsBy(How = How.ClassName, Using = "ui-grid-container")]
        private IWebElement gridContainer;

        [FindsBy(How = How.CssSelector, Using = ".card-body list-page [ng-click='vm.actions[0].action()']")]
        private IWebElement addSelectedToListButton;

        [FindsBy(How = How.CssSelector, Using = ".card-body[ng-if='ctrl.transferDate'] [ng-model='ctrl.sharesRunningTotal']")]
        private IWebElement sharesRunningTotal;

        [FindsBy(How = How.CssSelector, Using = ".card-body[ng-if='ctrl.transferDate'] .row[ng-repeat='user in ctrl.shareReceivers track by $index']")]
        private IList<IWebElement> transferElements;

#pragma warning restore 649
        #endregion

        public decimal SharesIssued => decimal.Parse(sharesIssued.Value());

        public UiGrid Grid { get; }

        public TransferSharesPageActions Actions { get; }

        public IReadOnlyList<Item> Items => transferElements.Select(e => new Item(e)).ToList().AsReadOnly();

        public decimal TotalShares => decimal.Parse(sharesRunningTotal.Value());

        private readonly ILoadableComponent parentPage;

        public TransferSharesPage(IWebDriver driver)
            : this(driver, null) { }

        public TransferSharesPage(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver, TimeSpan.FromSeconds(30))
        {
            this.parentPage = parentPage;
            Grid = new UiGrid(driver, gridContainer);
            Actions = new TransferSharesPageActions(driver);
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.FragmentMatch(FRAGMENT_PATTERN);
            this.ElementDisplayed(transferDate);

            return true;
        }

        protected override void ExecuteLoad()
        {
        }

        public void EnterTransferDate(DateTime value)
        {
            transferDate.Set(DiabloHelper.Date(value));
            new WebDriverWait(driver, TimeSpan.FromSeconds(30)).Until(d => gridContainer.IsDisplayed());
            driver.WaitForDiabloSpinner(2, 30);
        }

        public void AddParticipant(string equityHolderCode)
        {
            Grid.FilterReset("PARTICIPANT ID", equityHolderCode);
            if (Grid.Count != 1)
                throw new InvalidOperationException($"Grid must contain exactly one participant with ID = {equityHolderCode}");
            Grid.SelectRow(0);
            addSelectedToListButton.ClickOnceReady();
        }

        public void AddParticipantWithShares(string equityHolderCode, decimal shares)
        {
            AddParticipant(equityHolderCode);
            Items.Last(i => i.EquityHolderCode == equityHolderCode).EnterSharesToTransfer(shares);
        }

        public class Item : BaseComponent
        {
            #region Elements
#pragma warning disable 649

            [FindsBy(How = How.CssSelector, Using = "[ng-value='user.displayName']")]
            private IWebElement displayName;

            [FindsBy(How = How.CssSelector, Using = "[ng-value='user.equityHolderCode']")]
            private IWebElement equityHolderCode;

            [FindsBy(How = How.CssSelector, Using = "[ng-value='user.equityHolderInfo.securityHolderCategory']")]
            private IWebElement securityHolderCategory;

            [FindsBy(How = How.CssSelector, Using = "[ng-value='user.equityHolderInfo.securityHolderGroup']")]
            private IWebElement securityHolderGroup;

            [FindsBy(How = How.CssSelector, Using = "[ng-model='user.sharesToTransfer']")]
            private IWebElement sharesToTransfer;

#pragma warning restore 649
            #endregion

            public string DisplayName => displayName.Value();
            public string EquityHolderCode => equityHolderCode.Value();
            public string SecurityHolderCategory => securityHolderCategory.Value();
            public string SecurityHolderGroup => securityHolderGroup.Value();
            public string SharesToTransfer => sharesToTransfer.Value();
            public decimal SharesToTransferAsDecimal => decimal.Parse(sharesToTransfer.Value(), NumberStyles.AllowThousands);
            public void EnterSharesToTransfer(string value) => sharesToTransfer.Set(value);
            public void EnterSharesToTransfer(decimal value) => EnterSharesToTransfer(value.ToString());

            private IWebElement container;
            private IWebDriver driver;

            public Item(IWebElement container)
                : base(container)
            {
                this.container = container;
                this.driver = container.GetDriver();
            }
        }

        public class TransferSharesPageActions : ActionsMenu<TransferSharesPageActions>
        {
            public TransferSharesPageActions(IWebDriver driver)
                : base(driver)
            {
            }

            public SecurityTransactionDetails ProcessSecurityTransfer()
            {
                ClickOnAction(ActionOptions.ProcessSecurityTransfer);
                var newPage = new SecurityTransactionDetails(driver).Load();
                new Alert(driver).ExpectingSucccess().Load();
                return newPage;
            }

            public Alert ProcessSecurityTransferExpectingError()
            {
                ClickOnAction(ActionOptions.ProcessSecurityTransfer);
                return new Alert(driver).ExpectingError().Load();
            }
        }
    }
}
