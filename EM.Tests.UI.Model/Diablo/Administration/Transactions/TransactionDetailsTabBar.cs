using EM.Tests.UI.Model.Diablo.SharedPages;
using System;
using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using static EM.Tests.UI.Model.Diablo.Administration.Transactions.TransactionDetails;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Details;

namespace EM.Tests.UI.Model.Diablo.Administration.Transactions
{
    public class TransactionDetailsTabBar : TabBar
    {
        public TransactionDetailsTabBar(IWebDriver driver) 
            : base(driver)
        {
        }

        public bool ExerciseDetailsDisplayed => IsDisplayedByUiSref("Transactions.EquityTransactions.Details.DetailsTab");
        public bool OrderDetailsDisplayed => IsDisplayedByUiSref("Transactions.EquityTransactions.Details.OrdersTab");

        public TransactionDetails ExerciseDetails()
        {
            ClickTabByText(Tab.ExerciseDetails);
            return new TransactionDetails(driver, -1, TransactionDetailsType.Detail, null).Load();
        }

        public ExerciseOrderDetails OrderDetails()
        {
            ClickTabByText(Tab.OrderDetails);
            return new ExerciseOrderDetails(driver).Load();
        }

        public static class Tab
        {
            public const string ExerciseDetails = "Exercise Details";
            public const string OrderDetails = "Order Details";
        }
    }
}
