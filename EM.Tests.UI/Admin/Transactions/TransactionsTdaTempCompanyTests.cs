using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using EM.Tests.Core;
using EM.Tests.Core.Db;
using EM.Tests.UI.TestBase;
using NUnit.Framework;

namespace EM.Tests.UI.Admin.Transactions
{
    /// <summary>
    /// This class contains test cases for a temporary company
    /// </summary>
    class TransactionsTdaTempCompanyTests : BaseDiabloTempCompanyTest
    {
        [SetUp]
        public void SetUp()
        {
            Db.CreateTdaIssuerAssociation(CompanyId);
            Db.AddFeatureRecord(CompanyId, TestData.Feature.LongShares);
        }

        [TearDown]
        public void TearDown()
        {
            Db.EnableLongSharesFeature(CompanyId);
        }

        [Test]
        [Priority(2)]
        public void LongSharesTabDisplayedTest_TC45867()
        {
            EquityTransactionsList.Reload();
            Driver.Navigate().Refresh();
            var tabDisplayed = TransactionsTabBar.LongSharesDisplayed;

            Assert.That(tabDisplayed, Is.True);
        }
        
        [Category(TestCategory.Smoke)]
        [Test]
        [Priority(2)]
        public void OpenLongSharesTabTest_TC45867()
        {
            EquityTransactionsList.Reload();
            Driver.Navigate().Refresh();
            TransactionsTabBar.OpenLongShares();
        }

        [Test]
        [Priority(2)]
        public void LongSharesTabNotDisplayedWhenFeatureDisabledTest_TC45867()
        {
            Db.DisableLongSharesFeature(CompanyId);
            EquityTransactionsList.Reload();
            Driver.Navigate().Refresh();
            var tabDisplayed = TransactionsTabBar.LongSharesDisplayed;

            Assert.That(tabDisplayed, Is.False);
        }
        
        [Test]
        [Priority(2)]
        public void LongSharesTabWhenDeletedAndCreatedAssociationTest_TC45867()
        {
            //Make sure the LS tab is deployed from the beginning
            EquityTransactionsList.Reload();
            Driver.Navigate().Refresh();
            var tabDisplayed = TransactionsTabBar.LongSharesDisplayed;
            Assert.That(tabDisplayed, Is.True);

            //Delete Tda (or as Issuer) association and make sure the LS tab is not displayed
            Db.DeleteTdaIssuerAssociation(CompanyId);
            EquityTransactionsList.Reload();
            Driver.Navigate().Refresh();
            var tabDisplayed2 = TransactionsTabBar.LongSharesDisplayed;
            Assert.That(tabDisplayed2, Is.False);

            //Add Tda (or as Issuer) association and make sure the LS tab is not displayed,
            //before the enabled feature is added
            Db.CreateTdaIssuerAssociation(CompanyId);
            EquityTransactionsList.Reload();
            Driver.Navigate().Refresh();
            var tabDisplayed3 = TransactionsTabBar.LongSharesDisplayed;
            Assert.That(tabDisplayed3, Is.False);

            //Add the enabled feature and make sure the LS tab is displayed now
            Db.AddFeatureRecord(CompanyId, TestData.Feature.LongShares);
            EquityTransactionsList.Reload();
            Driver.Navigate().Refresh();
            var tabDisplayed4 = TransactionsTabBar.LongSharesDisplayed;
            Assert.That(tabDisplayed4, Is.True);
        }

    }
}
