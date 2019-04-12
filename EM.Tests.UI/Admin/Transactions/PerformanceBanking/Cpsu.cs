using EM.Tests.UI.Factory;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System;
using System.Collections.Generic;

namespace EM.Tests.UI.Admin.Transactions
{
    public class Cpsu : BaseDiabloTest
    {
        [Test]
        [Priority(1)]
        [Category(TestCategory.Bvt)]
        // Bug 28907:UX - Vested Shares field on Grant Details page is empty for some grant types -- fixed
        // Bug 32062:UX - CPSUB and PSUB cannot be processed when grant date is Feb 28 -- not fixed as of 27/04/2018
        public void VestedRelease_TC17934()
        {
            var date = DateTime.Now.AddMonths(-1).AddDays(-7);

            var award = AwardFactory.CreateCPSUB(TestData.EquityHolderId.Lorgana, awardDate: date);
            award.AwardNumber = GetNextName();
            award = FixtureTemporaryEntities.CreateAndGetAward(award, true);

            ProcessPerformanceEvents.Load();
            ProcessPerformanceEvents.PerformanceBanking(award.AwardNumber, 100);
            var bankingCycles = TransactionsTabBar.OpenBankingCycleEvents();
            bankingCycles.Grid.FilterReset(new Dictionary<string, string[]>() {
                { EquityTransactionsColumns.GrantType, new[] { award.AwardType.GetDescription() } },
                { EquityTransactionsColumns.GrantNumber, new[] { award.AwardNumber } }
            });

            var current = Driver.CurrentWindowHandle;
            var profile = BankingCycleEvents.Open(EquityTransactionsColumns.GrantNumber, award.AwardNumber);
            var actual = profile.OutstandingSharesAsDecimal;
            Driver.Close();
            Driver.SwitchTo().Window(current);
            Assert.AreEqual(award.SharesGranted, actual);
        }
    }
}
