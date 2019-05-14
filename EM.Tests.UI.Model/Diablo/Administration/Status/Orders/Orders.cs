using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Administration.Status.Orders
{
    public class Orders : BaseEmPage<Orders>
    {
        private const string PATH = "/em/Administration/Status/Index";
        private const string FRAGMENT = "/Orders";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "[ng-click='vm.actions[0].action()']")]
        private IWebElement exportSelected;

        [FindsBy(How = How.ClassName, Using = "ui-grid-container")]
        private IWebElement gridContainer;

#pragma warning restore 649
        #endregion

        readonly ILoadableComponent parentPage;

        public UiGrid Grid { get; }

        public Orders(IWebDriver driver)
            : this(driver, null) { }

        public Orders(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver, TimeSpan.FromSeconds(30))
        {
            this.parentPage = parentPage;
            this.Grid = new UiGrid(driver, gridContainer);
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
            if (!driver.CurrentPathEqualsTo(PATH) || !driver.CurrentFragmentEqualsTo(FRAGMENT))
            {
                UnableToLoadMessage = "[Orders] Invalid path or fragment";
                return false;
            }

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[Orders] Spinner is displayed";
                return false;
            }

            if (!gridContainer.Displayed)
            {
                UnableToLoadMessage = "[Orders] gridContainer is not displayed";
                return false;
            }

            return true;
        }


        #region Helper Methods

        public void ExportSelected()
        {
            exportSelected.Click();
        }

        /// <summary>
        /// Opens the Order Details popup by clicking on the specified row
        /// </summary>
        /// <param name="index">Specifies the row number to click on</param>
        /// <returns></returns>
        public OrderDetails OpenOrderDetails(int index)
        {
            Grid.ClickRow(index);
            return new OrderDetails(driver).Load();

        }

        #endregion

        public static class Column
        {
            public const string Broker = "BROKER";
            public const string BrokerOrderId = "BROKER ORDER ID";
            public const string BrokerStatus = "BROKER STATUS";
            public const string StatusMessage = "STATUS MESSAGE";
            public const string OrderSubmission = "ORDER SUBMISSION";
            public const string OrderExpiration = "ORDER EXPIRATION";
            public const string Advisor = "ADVISOR";
            public const string Ticker = "TICKER";
            public const string RequestedLimitPrice = "REQUESTED LIMIT PRICE";
            public const string FilledQuantity = "FILLED QUANTITY";
            public const string FilledPrice = "FILLED PRICE";
            public const string Form10B51Filed = "FORM 10B-51 FILED";
            public const string Form144Filed = "FORM 144 FILED";
            public const string TransactionType = "TRANSACTION TYPE";
            public const string OrderCancellationRejected = "ORDER CANCELLATION REJECTED";
            public const string GrantPaymentMethod = "GRANT PAYMENT METHOD";
            public const string TaxPaymentMethod = "TAX PAYMENT METHOD";
            public const string ShareElectionMethod = "SHARE ELECTION METHOD";
            public const string AccountNumber = "ACCOUNT NUMBER";
            public const string OrderComments = "ORDER COMMENTS";
            public const string ClientExerciseId = "CLIENT EXERCISE ID";
            public const string OrderCreationDate = "ORDER CREATION DATE";
            public const string OrderSeqNum = "ORDER SEQ NUM";
            public const string FixOrderId = "FIX ORDER ID";
            public const string ExerciseSeqNum = "EXERCISE SEQ NUM";
            public const string Name = "NAME";
            public const string ParticipantId = "PARTICIPANT ID";
            public const string ExerciseDate = "EXERCISE DATE";
            public const string SharesExercised = "SHARES EXERCISED";
            public const string SharesRequested = "SHARES REQUESTED";
            public const string OrderActionType = "ORDER ACTION TYPE";
            public const string OrderStatus = "ORDER STATUS";
            public const string ExerciseStatus = "EXERCISE STATUS";
            public const string LastStatusUpdate = "LAST STATUS UPDATE";
            public const string OrderCancellationReason = "ORDER CANCELLATION REASON";
        }
    }
}
