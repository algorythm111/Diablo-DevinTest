using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Model.Diablo.Administration.Transactions;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static EM.Tests.UI.Model.Diablo.Administration.Grants.ProcessRsEventsPage;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;
using EM.Utilities.Extensions;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Plans;
using EM.Tests.UI.Model.Components;
using System.Data;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.UI.Model.Diablo.Enums;

namespace EM.Tests.UI.Admin.Transactions
{
    public class SecurityIssuanceFractionalShares : BaseDiabloTest
    {
        private Security Security;
        private StockIncentivePlan Plan;

        [SetUp]
        public void SetUp()
        {
            // Create a security
            Security = SecurityFactory.CreateSecurity(CompanyId);
            Security.MarketPrices = SecurityFactory.CreateRandomMarketPrices(DateTime.Today.AddYears(-2), DateTime.Today.AddYears(1));
            Security.Id = TestTemporaryEntities.CreateSecurity(Security);

            // Create a plan
            Plan = PlanFactory.CreateStockIncentivePlan(CompanyId, Security.Id);
            Plan.PlanName = GetNextName();
            Plan.Id = TestTemporaryEntities.CreatePlan(Plan);

            var planEntity = Db.Database.BS__EMS_STOCK_OPTION_PLANS.Single(p => p.STOCKOPTIONPLANID == Plan.Id);
            planEntity.SHAREPRECISION = 8;
            Db.Database.SaveChanges();
        }

        [Test]
        public void RepurchasingFractionalShares()
        {
            var sharesGranted = StaticRandom.GetDecimal(10, 200);
            var sharesToRepurchase = StaticRandom.GetDecimal(5, sharesGranted);

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = AwardFactory.CreateRSA(equityHolder.Id, Plan.Id, TestData.VestingTemplateId.OneYear, DateTime.Today.AddYears(-1));
            award.AwardNumber = GetNextName();
            award.SharesGranted = sharesGranted;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Process Vest With Release
            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.VestWithRelease);

            // Find the transaction in list
            SecurityTransactionsList.Load();
            SecurityTransactionsList.Grid.FilterReset(SecurityTransactionsList.Column.ParticipantId, equityHolder.EquityHolderCode);
            SecurityTransactionsList.Grid.SelectAllWhere(SecurityTransactionsList.Column.ParticipantId, equityHolder.EquityHolderCode);

            // Process a repurchase
            var repurchasePage = SecurityTransactionsListActions.Load().RepurchaseSelectedShares();
            repurchasePage.EnterPurchaseDate(DateTime.Today);
            repurchasePage.EnterSharesToRepurchase(sharesToRepurchase);
            SecurityTransactionsRepurchaseSharesActions.ProcessRepurchase();

            // Find the original transaction in list
            SecurityTransactionsList.Load();
            SecurityTransactionsList.Grid.FilterReset();
            SecurityTransactionsList.Grid.FilterBy(SecurityTransactionsList.Column.ParticipantId, equityHolder.EquityHolderCode);
            SecurityTransactionsList.Grid.FilterBy(SecurityTransactionsList.Column.IssueType, IssueType.RestrictedStock.GetDescription());
            var row = SecurityTransactionsList.Grid.GetData().Rows[0];
            Assert.That(row.DecimalField(SecurityTransactionsList.Column.SharesIssued), Is.EqualTo(sharesGranted).Within(0.001));

            // Open transaction details
            SecurityTransactionsList.Grid.ClickRow(0);
            var transactionPage = new SecurityTransactionDetails(Driver).Load();
            Assert.That(transactionPage.Status, Is.EqualTo(IssueStatus.Repurchased));
            Assert.That(transactionPage.SharesIssued, Is.EqualTo(sharesGranted).Within(0.001));

            // Find the repurchase transaction in list
            SecurityTransactionsList.Load();
            SecurityTransactionsList.Grid.FilterReset();
            SecurityTransactionsList.Grid.FilterBy(SecurityTransactionsList.Column.ParticipantId, equityHolder.EquityHolderCode);
            SecurityTransactionsList.Grid.FilterBy(SecurityTransactionsList.Column.IssueType, IssueType.Purchase.GetDescription());
            row = SecurityTransactionsList.Grid.GetData().Rows[0];
            Assert.That(row.DecimalField(SecurityTransactionsList.Column.SharesIssued), Is.EqualTo(sharesToRepurchase).Within(0.001));

            // Open transaction details
            SecurityTransactionsList.Grid.ClickRow(0);
            transactionPage = new SecurityTransactionDetails(Driver).Load();
            Assert.That(transactionPage.Status, Is.EqualTo(IssueStatus.Active));
            Assert.That(transactionPage.SharesIssued, Is.EqualTo(sharesToRepurchase).Within(0.001));
            Assert.That(transactionPage.SharesFromTreasuryAsDecimal, Is.EqualTo(sharesToRepurchase).Within(1e-8));

            // Find the new stock sale in list
            SecurityTransactionsList.Load();
            SecurityTransactionsList.Grid.FilterReset();
            SecurityTransactionsList.Grid.FilterBy(SecurityTransactionsList.Column.ParticipantId, equityHolder.EquityHolderCode);
            SecurityTransactionsList.Grid.FilterBy(SecurityTransactionsList.Column.IssueType, IssueType.StockSale.GetDescription());
            row = SecurityTransactionsList.Grid.GetData().Rows[0];
            Assert.That(row.DecimalField(SecurityTransactionsList.Column.SharesIssued), Is.EqualTo(sharesGranted - sharesToRepurchase).Within(0.001));

            // Open transaction details
            SecurityTransactionsList.Grid.ClickRow(0);
            transactionPage = new SecurityTransactionDetails(Driver).Load();
            Assert.That(transactionPage.Status, Is.EqualTo(IssueStatus.Active));
            Assert.That(transactionPage.SharesIssued, Is.EqualTo(sharesGranted - sharesToRepurchase).Within(0.001));
        }

        [Test]
        public void TransferringFractionalShares()
        {
            var sharesIssued = StaticRandom.GetDecimal(10, 300);
            var sharesTransferred = StaticRandom.GetDecimal(5, sharesIssued);

            // Create two participants
            var equityHolder1 = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder1.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder1);
            var equityHolder2 = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder2.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder2);

            // Give an award to the first participant
            var award = AwardFactory.CreateRSA(equityHolder1.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.Cliff, DateTime.Today.AddMonths(-1));
            award.AwardNumber = GetNextName();
            award.SharesGranted = sharesIssued;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.VestWithRelease);

            // Find the security transaction in list
            SecurityTransactionsList.Load();
            SecurityTransactionsList.Grid.FilterReset(SecurityTransactionsList.Column.ParticipantId, equityHolder1.EquityHolderCode);
            SecurityTransactionsList.Grid.SelectRow(0);

            // Transfer shares to the second participant
            var transferPage = SecurityTransactionsListActions.TransferSelectedShares();
            transferPage.EnterTransferDate(DateTime.Today);
            transferPage.AddParticipantWithShares(equityHolder2.EquityHolderCode, sharesTransferred);
            Assert.That(transferPage.TotalShares, Is.EqualTo(sharesTransferred).Within(0.001));
            Assert.That(transferPage.SharesIssued, Is.EqualTo(sharesIssued).Within(0.001));
            transferPage.Actions.ProcessSecurityTransfer();

            // Run the report and verify numbers of shares owned by each participant
            using (var reportData = ReportsManager.RunCsv(ReportsEnum.OwnershipPercentSummaryReport))
            {
                var row1 = reportData.AsEnumerable().Single(r => (string)r["Owner ID"] == equityHolder1.EquityHolderCode);
                var row2 = reportData.AsEnumerable().Single(r => (string)r["Owner ID"] == equityHolder2.EquityHolderCode);
                var sharesOwnedByEquiltyHolder1 = decimal.Parse((string)row1["Vested/Owned Option Shares"]);
                var sharesOwnedByEquiltyHolder2 = decimal.Parse((string)row2["Vested/Owned Option Shares"]);
                Assert.That(sharesOwnedByEquiltyHolder2, Is.EqualTo(sharesTransferred).Within(1e-8));
                Assume.That(sharesOwnedByEquiltyHolder1, Is.EqualTo(sharesIssued - sharesTransferred).Within(1e-8), "Bug 36312: Ownership Percent Summary Report doesn't take repurchased RSA shares into account");
            }
        }
    }
}
