using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Db;

namespace EM.Tests.UI.Portal2.Transactions
{
    public class SortTests : BasePortal2Test
    {
        private Pages page;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            // TODO rework hardcoded user
            var loginId = "bblock4";
            var password = Db.GetPassword(loginId);
            page = new Pages(Driver, loginId, password, "9");
        }

        [TestCase(Tab.AllTransactions, "OrderNo", "ordsequenceno")]
        [TestCase(Tab.AllTransactions, "OrderDate", "orderdate")]
        [TestCase(Tab.AllTransactions, "TransactionType", "transactiontype")]
        [TestCase(Tab.AllTransactions, "ExerciseSequence", "exercisesequenceno")]
        [TestCase(Tab.AllTransactions, "GrantNumber", "grantnumber")]
        [TestCase(Tab.AllTransactions, "GrantType", "granttype")]
        [TestCase(Tab.AllTransactions, "GrantDate", "grantdate")]
        [TestCase(Tab.AllTransactions, "OrderStatus", "statusdesc")]
        [TestCase(Tab.AllTransactions, "SharesTransacted", "requestedsharequantity")]

        [TestCase(Tab.OpenTransactions, "OrderNo", "ordsequenceno")]
        [TestCase(Tab.OpenTransactions, "OrderDate", "orderdate")]
        [TestCase(Tab.OpenTransactions, "TransactionType", "transactiontype")]
        [TestCase(Tab.OpenTransactions, "ExerciseSequence", "exercisesequenceno")]
        [TestCase(Tab.OpenTransactions, "GrantNumber", "grantnumber")]
        [TestCase(Tab.OpenTransactions, "GrantType", "granttype")]
        [TestCase(Tab.OpenTransactions, "GrantDate", "grantdate")]
        [TestCase(Tab.OpenTransactions, "OrderStatus", "statusdesc")]
        [TestCase(Tab.OpenTransactions, "SharesTransacted", "requestedsharequantity")]
        public void SortOrdersBy(Tab tabId, string propertyName, string sortHeader)
        {
            var transactions = page.Transactions.Load();
            var tab = transactions.Tabset.Tabs[(int)tabId];
            if (!tab.IsActive) tab.Activate();
            var header = transactions.Orders.Headers.Single(x => x.SortHeader == sortHeader);

            header.SortAscending();
            Assert.That(header.IsSortedAscending);
            Assert.That(transactions.Orders.Records, Is.Ordered.By(propertyName).Ascending);

            header.SortDescending();
            Assert.That(header.IsSortedDescending);
            Assert.That(transactions.Orders.Records, Is.Ordered.By(propertyName).Descending);
        }

        //[TestCase(Tab.AllTransactions, "TransactionType", "transactiontypecode")] // Bug 41028: [Transactions] Sorting by Payment Type is incorrect
        [TestCase(Tab.AllTransactions, "TransactionDate", "exercisedate")]
        //[TestCase(Tab.AllTransactions, "GrantNumber", "grantnumber")] // _ <> 1
        [TestCase(Tab.AllTransactions, "TransactionSequenceNumber", "exercisesequenceno")]
        [TestCase(Tab.AllTransactions, "ClientTransactionNo", "clientsequenceno")]
        [TestCase(Tab.AllTransactions, "Transacted", "sharesexercised")]
        [TestCase(Tab.AllTransactions, "SoldSwap", "soldswap")]
        [TestCase(Tab.AllTransactions, "Price", "price")]
        [TestCase(Tab.AllTransactions, "Fmv", "fmv")]
        //[TestCase(Tab.AllTransactions, "PaymentType", "grantpricepaymentmethod")] // Bug 40441: [Transactions] Sorting by Payment Type is incorrect
        [TestCase(Tab.AllTransactions, "Status", "status")]

        //[TestCase(Tab.OpenTransactions, "TransactionType", "transactiontypecode")] // Bug 41028: [Transactions] Sorting by Payment Type is incorrect
        [TestCase(Tab.OpenTransactions, "TransactionDate", "exercisedate")]
        //[TestCase(Tab.OpenTransactions, "GrantNumber", "grantnumber")] // _ <> 1
        [TestCase(Tab.OpenTransactions, "TransactionSequenceNumber", "exercisesequenceno")]
        [TestCase(Tab.OpenTransactions, "ClientTransactionNo", "clientsequenceno")]
        [TestCase(Tab.OpenTransactions, "Transacted", "sharesexercised")]
        [TestCase(Tab.OpenTransactions, "SoldSwap", "soldswap")]
        [TestCase(Tab.OpenTransactions, "Price", "price")]
        [TestCase(Tab.OpenTransactions, "Fmv", "fmv")]
        //[TestCase(Tab.OpenTransactions, "PaymentType", "grantpricepaymentmethod")] // Bug 40441: [Transactions] Sorting by Payment Type is incorrect
        [TestCase(Tab.OpenTransactions, "Status", "status")]
        public void SortTransactionsBy(Tab tabId, string propertyName, string sortHeader)
        {
            var transactions = page.Transactions.Load();
            var tab = transactions.Tabset.Tabs[(int)tabId];
            if (!tab.IsActive) tab.Activate();
            var header = transactions.Transactions.Headers.Single(x => x.SortHeader == sortHeader);

            header.SortAscending();

            log.Info($"{string.Join(Environment.NewLine, transactions.Transactions.Records.Select(x => x.GrantNumber))}");

            Assert.That(header.IsSortedAscending);
            Assert.That(transactions.Transactions.Records, Is.Ordered.By(propertyName).Ascending);

            header.SortDescending();
            Assert.That(header.IsSortedDescending);
            Assert.That(transactions.Transactions.Records, Is.Ordered.By(propertyName).Descending);
        }

        public enum Tab
        {
            AllTransactions,
            OpenTransactions,
        }
    }
}