using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Helpers;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Entities.Enums;
using EM.Tests.UI.Flows;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;
using EM.Tests.UI.Model.Diablo.Exceptions;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using EM.BusinessLogic.Enums;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using static EM.Tests.UI.Model.Diablo.Administration.Grants.ProcessRsEventsPage;
using Assert = NUnit.Framework.Assert;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.Core.Enums;
using EM.BusinessLogic.Equityholders.Enums;
using EM.Tests.Core.Extensions;
using EM.Tests.Core.WebApi;
using EM.Tests.UI.Model.Components;

namespace EM.Tests.UI.Admin.Transactions
{
    public class Rs : BaseDiabloTest
    {
        private const decimal fmvForExerciseDate = 88;
        private string today;
        private string pastDate;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            var prices = SecurityFactory.CreateMarketPrices(DateTime.Today.AddYears(-1).AddDays(1), 7, fmvForExerciseDate);
            // prices.ForEach(p => ApiClient.CreateMarketPrice(TestData.SecurityId.OptionShares, p));
            Parallel.ForEach(prices, p => ApiClient.CreateMarketPrice(TestData.SecurityId.OptionShares, p));
        }

        [SetUp]
        public void SetUp()
        {
            today = DiabloHelper.Today();
            pastDate = DiabloHelper.Date(DateTime.Today.AddYears(-5));
        }

        /// <summary>
        /// 0.1 Navigate to Administration >  GRANTS
        /// 0.2 Open existing RSA and make sure that the Opted 83B Election = Yes 
        /// 1. Select the checkbox for this RSA from the Grants List Page, select ACTIONS > PROCESS RS EVENTS, 
        /// 2. Select EVENT TYPE = 83b, in the Select Records panel select the checkbox for this RSA, and then select ACTIONS > PROCESS SELECTED
        /// 3. Navigate to Administration >  TRANSACTIONS > Equity Transactions
        /// 4. Validate that a transaction has been created for the selected RSA and 83b event.
        /// </summary>
        [Priority(1)]
        [Test] // No such row: GRANT NUMBER = RSA83b-17952
        public void RsaTransaction_83bElection_TC17952()
        {
            var grantNumber = GetNextName();
            var creator = new GrantManager(Driver, SecuredPage)
            {
                EquityHolderCode = TestData.EquityHolderCode.Bmann,
                Plan = TestData.PlanName.OptionPlan,
                GrantDate = DiabloHelper.Date(DateTime.Now.AddYears(-1)),
                SharesGranted = StaticRandom.GetIntAsString(101, 1001),
                VestingTemplate = TestData.VestingTemplateName.Cliff
            };
            var details = creator.CreateRsa().Open();
            var awardId = details.Id;
            TestTemporaryEntities.QueueDisposal(c => c.DeleteAward(AwardType.RSA, awardId));
            details.Select83bElection("Yes");
            details.EnterGrantNumber(grantNumber);
            GrantDetailsActions.Save();
            creator.Activate();

            ProcessRsEventsPage.Load()
                .SelectEventType(RsEventTypes.Event83b)
                .EnterGrantNumber(grantNumber)
                .ViewRecords()
                .SelectByGrantNumber(grantNumber);
            // ProcessRsEventsPage.Grid.SelectWhere(grantNumber, ProcessRsEventsColumn.GrantNumber);
            var transactions = ProcessEventsActions.ProcessSelectedAndConfirm();
            transactions.Grid.FilterReset();
            transactions.Grid.FilterBy(EquityTransactionsList.Column.GrantNumber, grantNumber);
            var detailsPage = transactions.OpenTransactionDetails(0);
            var verifiedValue = detailsPage.EventType;
            Assert.That(verifiedValue.Trim(), Is.EqualTo("RSA, PSS, RSP 83(b) Election"));
        }

        /// <summary>
        /// RSA: Normal Vesting w/ Release
        /// </summary>
        [Test]
        [Category(TestCategory.Bvt)]
        [Priority(1)]
        public void NormalVestingWithRelease_TC17949()
        {
            var grantNumber = GetNextName();

            var creator = new GrantManager(Driver, SecuredPage)
            {
                EquityHolderCode = TestData.EquityHolderCode.Bmann,
                Plan = TestData.PlanName.OptionPlan,
                GrantDate = DiabloHelper.Date(DateTime.Now.AddYears(-1)),
                SharesGranted = StaticRandom.GetIntAsString(101, 1001),
                VestingTemplate = TestData.VestingTemplateName.Cliff
            };
            var profile = creator.CreateRsa().ActivateAndOpen().EnterGrantNumber(grantNumber); // may fail when filtering on GrantsList
            var awardId = profile.Id;
            TestTemporaryEntities.QueueDisposal(c => c.DeleteAward(AwardType.RSA, awardId));
            GrantDetailsActions.Save();
            var page = ProcessRsEventsPage.Load()
                .SelectEventType(RsEventTypes.VestWithRelease)
                .EnterGrantNumber(grantNumber)
                .SetVestDateRanges(pastDate, null)
                .SetGrantDateRanges(pastDate, today)
                .ViewRecords();
            page.Grid.FilterReset(Column.GrantNumber, grantNumber);
            page.SelectByGrantNumber(grantNumber);
            var list = ProcessEventsActions.ProcessSelectedAndConfirm();
            // Verify displayed on Transactions Page
            list.Grid.FilterReset(EquityTransactionsList.Column.GrantNumber, grantNumber);
            var verifiedValue = list.Grid.GetRow(0)[EquityTransactionsList.Column.EventType];
            Assert.That(verifiedValue.Trim(), Is.EqualTo("Normal Vesting w/ Release"));
        }

        /// <summary>
        /// RSU: Deferred Release
        /// 0.1 Create new RSU Grant Type
        /// 0.2 Grant date should be far enough in the past that some but not all shares have vested. 
        /// 0.3 Vest date needs to coincide with the Grant date so that some but not all shares have vested as of the current date. 
        /// 0.4 Release Date After Deferral should be any time after the first Vesting.
        /// 0.5 Activate Grant
        /// 1. Actions Process RS Event.  Event Type Deferred Release 
        /// 2. The begin date must be on or before the first vesting with the end date after the deferral date. 
        /// 3. This will cause the record to appear. 
        /// </summary>
        [Test]
        [Priority(1)]
        public void DeferredRelease_TC17950()
        {
            var grantNumber = GetNextName();

            var creator = new GrantManager(Driver, SecuredPage)
            {
                EquityHolderCode = TestData.EquityHolderCode.Bmann,
                Plan = TestData.PlanName.OptionPlan,
                GrantDate = DiabloHelper.Date(DateTime.Now.AddYears(-1)),
                SharesGranted = StaticRandom.GetIntAsString(101, 1001),
                VestingTemplate = TestData.VestingTemplateName.FourYear25,
                ReleaseDateAfterDeferral = DiabloHelper.Date(DateTime.Now.AddMonths(-2))
            };
            var profile = creator.CreateRsu().Open().EnterGrantNumber(grantNumber);
            var awardId = profile.Id;
            TestTemporaryEntities.QueueDisposal(c => c.DeleteAward(AwardType.RSU, awardId));
            GrantDetailsActions.Save();
            creator.Activate();

            ProcessRsEventsPage.Load()
                .SelectEventType(RsEventTypes.VestWithDeferral)
                .EnterGrantNumber(grantNumber)
                .SetVestDateRanges(pastDate, today)
                .ViewRecords().SelectByGrantNumber(grantNumber);
            //ProcessRsEventsPage.Grid.SelectAllWhere(ProcessRsEventsColumn.GrantNumber, grantNumber);
            ProcessEventsActions.ProcessSelectedAndConfirm();

            ProcessRsEventsPage.Load()
                .SelectEventType(RsEventTypes.DeferredRelease)
                .EnterGrantNumber(grantNumber)
                .ViewRecords();
            ProcessRsEventsPage.Grid.FilterReset();
            ProcessRsEventsPage.SelectByGrantNumber(grantNumber);
            //ProcessRsEventsPage.Grid.SelectAllWhere(ProcessRsEventsColumn.GrantNumber, grantNumber);

            var transactions = ProcessEventsActions.ProcessSelectedAndConfirm();
            transactions.Grid.FilterReset();
            transactions.Grid.FilterBy(EquityTransactionsList.Column.GrantNumber, grantNumber);
            transactions.Grid.FilterBy(EquityTransactionsList.Column.EventType, "Deferred Release");
            var verifiedValue = transactions.Grid.GetRow(0)[EquityTransactionsList.Column.EventType];
            Assert.That(verifiedValue.Trim(), Is.EqualTo("Deferred Release"));
        }

        /// <summary>
        /// RSU: Normal Vesting w/ Release
        /// 
        /// 1. Admin > Grants > Actions Process RS Event 
        /// 2. Event Type  Vest With Release > View Records : You may need to modify the Vest Date Range Start to several years in the past or the End date to several years in the future.
        /// 3. Select one of the records from below. 
        /// </summary>
        [Test]
        [Priority(1)]
        public void NormalVestingWithRelease_TC17984()
        {
            var grantNumber = GetNextName();
            var creator = new GrantManager(Driver, SecuredPage)
            {
                EquityHolderCode = TestData.EquityHolderCode.Bmann,
                Plan = TestData.PlanName.OptionPlan,
                GrantDate = DiabloHelper.Date(DateTime.Now.AddYears(-1)),
                SharesGranted = StaticRandom.GetIntAsString(101, 1001),
                VestingTemplate = TestData.VestingTemplateName.Cliff
            };
            var profile = creator.CreateRsu().Open().EnterGrantNumber(grantNumber);
            var awardId = profile.Id;
            TestTemporaryEntities.QueueDisposal(c => c.DeleteAward(AwardType.RSU, awardId));
            GrantDetailsActions.Save();
            creator.Activate();

            ProcessRsEventsPage.Load()
                .SelectEventType(RsEventTypes.VestWithRelease)
                .EnterGrantNumber(grantNumber)
                .SetVestDateRanges(pastDate, null)
                .SetGrantDateRanges(pastDate, today)
                .ViewRecords().SelectByGrantNumber(grantNumber);
            //ProcessRsEventsPage.Grid.SelectWhere(grantNumber, ProcessRsEventsColumn.GrantNumber);

            var transactions = ProcessEventsActions.ProcessSelectedAndConfirm();
            // Verify displayed on Transactions Page
            transactions.Grid.FilterReset();
            transactions.Grid.FilterBy(EquityTransactionsList.Column.GrantNumber, grantNumber);
            var verifiedValue = transactions.Grid.GetRow(0)[EquityTransactionsList.Column.EventType];
            Assert.That(verifiedValue.Trim(), Is.EqualTo("Normal Vesting w/ Release"));
        }

        [Test]
        [Priority(2)]
        public void NoSharesEarlyExercisedFieldInRSEventDetails_TC22253()
        {
            var awardDate = DateTime.Today.AddDays(-14);
            var vestingDate = awardDate.AddDays(1);
            var deferredReleaseDate = DateTime.Today.AddDays(-7);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var rsa = AwardFactory.CreateRSA(equityHolder.Id, null, TestData.VestingTemplateId.Cliff, awardDate);
            rsa.AwardNumber = GetNextName();
            rsa = TestTemporaryEntities.CreateAndGetAward(rsa, true);

            var rsu = AwardFactory.CreateRSU(equityHolder.Id, null, TestData.VestingTemplateId.Cliff, awardDate);
            rsu.AwardNumber = GetNextName();
            rsu.ReleaseDateAfterDeferral = deferredReleaseDate;
            rsu = TestTemporaryEntities.CreateAndGetAward(rsu, true);

            ApiClient.ProcessRestrictedAwardEvent(TaxEventType.VestWithRelease, rsa.Id, rsa.AwardNumber, vestingDate);
            ApiClient.ProcessRestrictedAwardEvent(TaxEventType.VestWithDeferral, rsu.Id, rsu.AwardNumber, vestingDate);
            ApiClient.ProcessRestrictedAwardEvent(TaxEventType.DeferredRelease, rsu.Id, rsu.AwardNumber, deferredReleaseDate);

            EquityTransactionsList.Reload();
            EquityTransactionsList.FilterByParticipantId(equityHolder.EquityHolderCode);
            var transactionPage = EquityTransactionsList.OpenTransactionWhere(EquityTransactionsList.Column.EventType, "Normal Vesting w/ Release");
            Assert.False(transactionPage.SharesEarlyExercisedDisplayed);

            EquityTransactionsList.Load();
            EquityTransactionsList.FilterByParticipantId(equityHolder.EquityHolderCode);
            transactionPage = EquityTransactionsList.OpenTransactionWhere(EquityTransactionsList.Column.EventType, "Vesting w/ Deferral");
            Assert.False(transactionPage.SharesEarlyExercisedDisplayed);

            EquityTransactionsList.Load();
            EquityTransactionsList.FilterByParticipantId(equityHolder.EquityHolderCode);
            transactionPage = EquityTransactionsList.OpenTransactionWhere(EquityTransactionsList.Column.EventType, "Deferred Release");
            Assert.False(transactionPage.SharesEarlyExercisedDisplayed);
        }

        [Test]
        [Priority(2)]
        public void ChangingSalePriceDoesntChangeOrdinaryIncome_TC28813()
        {
            var awardDate = DateTime.Today.AddDays(-7);
            var vestingDate = DateTime.Today.AddDays(-3);
            var salePrice = 500;

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var rsu = AwardFactory.CreateRSU(equityHolder.Id, null, TestData.VestingTemplateId.Cliff, awardDate);
            rsu.AwardNumber = GetNextName();
            rsu = TestTemporaryEntities.CreateAndGetAward(rsu, true);

            ApiClient.ProcessRestrictedAwardEvent(TaxEventType.VestWithRelease, rsu.Id, rsu.AwardNumber, vestingDate);

            EquityTransactionsList.Reload();
            var transactionPage = EquityTransactionsList.OpenTransaction(rsu.AwardNumber);
            var ordinaryIncome = transactionPage.OrdinaryIncomeAsDecimal;
            transactionPage.EnterSalePrice(salePrice);
            Assert.That(transactionPage.OrdinaryIncomeAsDecimal, Is.EqualTo(ordinaryIncome));

            transactionPage.Actions.SaveAndExit();
            EquityTransactionsList.OpenTransaction(rsu.AwardNumber);
            Assert.That(transactionPage.SalePriceAsDecimal, Is.EqualTo(salePrice));
            Assert.That(transactionPage.OrdinaryIncomeAsDecimal, Is.EqualTo(ordinaryIncome));
        }

        [TestCase(AwardType.RSA)]
        [TestCase(AwardType.RSU)]
        [TestCase(AwardType.RSP)]
        [TestCase(AwardType.PSSM)]
        [TestCase(AwardType.PSUM)]
        [TestCase(AwardType.CPSUM)]
        [Priority(2)]
        public void CalculationOfVestedAndOutstandingShares_TC29049(AwardType awardType)
        {
            var awardDate = DateTime.Today.AddMonths(-30);
            var sharesGranted = 100;
            var sharesToCancel = 8;
            var sharesVested = sharesGranted / 2;
            var sharesReleased = awardType == AwardType.CPSUM ? 0 : sharesGranted / 2;
            var sharesOutstanding = sharesGranted - sharesVested - sharesToCancel;

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, null, TestData.VestingTemplateId.FourYear25, null, awardDate);
            award.ShareBalance = 100;
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var grantDetailsPage = new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage).Load();
            var cancellationPage = GrantDetailsTabBar.OpenCancellations().NewCancellation();
            cancellationPage.EnterCancellationDate(DateTime.Today);
            cancellationPage.EnterEffectiveDate(DateTime.Today);
            cancellationPage.Items.Last().EnterCancel(sharesToCancel);
            cancellationPage.CancellationActions.ProcessCancellations();

            if (awardType.IsPerformance())
            {
                ProcessPerformanceEvents.Reload();
                if (awardType == AwardType.CPSUM)
                    ProcessPerformanceEvents.CpsuPayoutWithReleaseMultiplier(award.AwardNumber, 100);
                else
                    ProcessPerformanceEvents.VestWithReleaseMultiplier(award.AwardNumber, 100);
            }
            else
            {
                ProcessRsEventsPage.Reload();
                ProcessRsEventsPage.Process(award.AwardNumber, RsEventTypes.VestWithRelease);
            }

            grantDetailsPage.Reload();
            Assert.Multiple(() =>
            {
                Assert.That(grantDetailsPage.VestedBalanceAsDecimal, Is.EqualTo(sharesVested), "Vested Shares");
                Assert.That(grantDetailsPage.VestedReleasedAsDecimal, Is.EqualTo(sharesReleased), "Released Shares");
                Assert.That(grantDetailsPage.CancelledSharesAsDecimal, Is.EqualTo(sharesToCancel), "Cancelled Shares");
                Assert.That(grantDetailsPage.OutstandingSharesAsDecimal, Is.EqualTo(sharesOutstanding), "Outstanding Shares");
            });
        }

        [TestCase(AwardType.RSA)]
        [TestCase(AwardType.RSP)]
        [Priority(2)]
        public void DeferralNotAllowedForRsaAndRsp_TC20726(AwardType awardType)
        {
            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneMonth, awardDate: DateTime.Today.AddMonths(-6));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Open the award profile page and check that the Release Date After Deferral field is grayed out
            var awardProfilePage = new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage).Load();
            Assert.That(awardProfilePage.ReleaseDateAfterDeferralEnabled, Is.False);
            Assert.That(awardProfilePage.ReleaseDateAfterDeferral, Is.Empty);
        }

        [Test]
        [Priority(2)]
        public void DeletingRsaTransactionDecreasesNumberOfVestedShares_TC20963()
        {
            var awardType = AwardType.RSA;
            var awardNumber = GetNextName();
            var awardDate = DateTime.Today.AddYears(-4).AddMonths(-6);
            var sharesPerTranche = 30;
            var numTranches = 4;
            var sharesGranted = sharesPerTranche * numTranches;
            var expectedReleasedSharesAfterDeletingTransaction = sharesPerTranche * (numTranches - 1);

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award with vesting schedule "Four Year 25%"
            var award = (IRestrictedAward)AwardFactory.CreateAward(awardType, equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.FourYear25, awardDate: awardDate);
            award.AwardNumber = awardNumber;
            award.SharesGranted = sharesGranted;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Release shares in all 4 tranches
            ProcessRsEventsPage.Load().Process(awardNumber, RsEventTypes.VestWithRelease);

            // Open the award profile page and check the number of released shares
            var grantDetailsPage = new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage).Load();
            Assert.That(grantDetailsPage.VestedReleasedAsDecimal, Is.EqualTo(sharesGranted));

            // Open the transaction list and delete one of the 4 transactions
            EquityTransactionsList.Load().FilterByGrantNumberAndTransactionType(award.AwardNumber, TransactionType.FullRSTax);
            Assert.That(EquityTransactionsList.Grid.Count, Is.EqualTo(numTranches));
            EquityTransactionsList.Grid.SelectRow(0);
            EquityTransactionsActions.DeleteSelectedAndConfirm();

            // Open the award profile page and check the new number of released shares
            grantDetailsPage = new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage).Load();
            Assert.That(grantDetailsPage.VestedReleasedAsDecimal, Is.EqualTo(expectedReleasedSharesAfterDeletingTransaction));
        }

        [TestCase(AwardType.RSU)]
        [TestCase(AwardType.RSA)]
        [TestCase(AwardType.RSP)]
        [Priority(1)]
        public void DontAllowReleaseWithoutMarketPrice_TC31070(AwardType awardType)
        {
            var awardDate = new DateTime(2017, 1, 1);

            // Create a security without market prices
            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.SecurityName = GetNextName();
            security.MarketPrices.Clear();
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id, GetNextName());
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award ready to be released
            var award = (IRestrictedAward)AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.Cliff, null, awardDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Try to process Vest with Release and check that the award is not processable
            ProcessRsEventsPage.Reload();
            ProcessRsEventsPage.ViewRecords(award.AwardNumber, RsEventTypes.VestWithRelease);
            Assert.That(ProcessRsEventsPage.Grid.Count, Is.EqualTo(1));
            Assume.That(ProcessRsEventsPage.Grid.IsRowSelectable(0), Is.False,
                "Bug 33798:UX - Vest with Release can be processed on a day without market price");
        }

        [Test]
        [Priority(2)]
        public void RspAddingAndRemoving83bElection_TC17975_TC20716()
        {
            var awardType = AwardType.RSP;
            var awardDate = DateTime.SpecifyKind(new DateTime(2016, 8, 2), DateTimeKind.Unspecified);
            var fmvOnAwardDate = 120;
            var fmvOnVestingDate = 250;

            // Create a security with different market prices on the award date and the vesting date
            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.SecurityName = GetNextName();
            security.MarketPrices = new List<MarketPrice> {
                new MarketPrice {
                    HighPrice = fmvOnAwardDate,
                    LowPrice = fmvOnAwardDate,
                    ClosePrice = fmvOnAwardDate,
                    SpecialPrice = fmvOnAwardDate,
                    PriceDate = awardDate.AddDays(-1)
                },
                new MarketPrice {
                    HighPrice = fmvOnVestingDate,
                    LowPrice = fmvOnVestingDate,
                    ClosePrice = fmvOnVestingDate,
                    SpecialPrice = fmvOnVestingDate,
                    PriceDate = awardDate.AddMonths(1).AddDays(-1)
                }
            };
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id, GetNextName());
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create an award
            var award = AwardFactory.CreateAward(awardType, TestData.EquityHolderId.Aveers, plan.Id, TestData.VestingTemplateId.OneMonth, awardDate: awardDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Open award profile and file an 83(b) election
            var awardDetailsPage = new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage).Load();
            awardDetailsPage.Select83bElection(true);
            awardDetailsPage.Enter83bFilingDate(awardDate);
            awardDetailsPage.Actions.Save();

            // Process an 83(b) event
            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.Event83b);

            // Find the transaction in list
            EquityTransactionsList.Load().FilterByGrantNumberAndTransactionType(award.AwardNumber, TransactionType._83bElection);
            Assert.That(EquityTransactionsList.Grid.Count, Is.EqualTo(1));

            // Open the transaction page and verify FMV
            var transactionPage = EquityTransactionsList.OpenTransactionDetails();
            Assert.That(transactionPage.FmvOnEventDateAsDecimal, Is.EqualTo(fmvOnAwardDate));
            Assert.That(transactionPage.OrdinaryIncomeAsDecimal, Is.EqualTo(fmvOnAwardDate * transactionPage.VestedReleasedAsDecimal));

            // Delete the 83(b) transaction
            EquityTransactionsList.Load().FilterByGrantNumberAndTransactionType(award.AwardNumber, TransactionType._83bElection);
            EquityTransactionsList.Grid.SelectAllWhere(EquityTransactionsList.Column.GrantNumber, award.AwardNumber);
            EquityTransactionsList.Actions.DeleteSelectedAction();

            // Open award profile and remove the 83(b) election
            awardDetailsPage = new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage).Load();
            awardDetailsPage.Select83bElection(false);
            awardDetailsPage.Actions.Save();

            // Process a Normal Vesting event
            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.VestWithRelease);

            // Find the transaction in list
            EquityTransactionsList.FilterByGrantNumberAndTransactionType(award.AwardNumber, TransactionType.FullRSTax);
            Assert.That(EquityTransactionsList.Grid.Count, Is.EqualTo(1));

            // Open the transaction page and verify FMV
            transactionPage = EquityTransactionsList.OpenTransactionDetails();
            Assert.That(transactionPage.FmvOnEventDateAsDecimal, Is.EqualTo(fmvOnVestingDate));
            Assert.That(transactionPage.OrdinaryIncomeAsDecimal, Is.EqualTo(fmvOnVestingDate * transactionPage.VestedReleasedAsDecimal));
        }

        [TestCase(AwardType.RSA)]
        [TestCase(AwardType.RSP)]
        [TestCase(AwardType.RSU)]
        [TestCase(AwardType.PSSM)]
        [TestCase(AwardType.PSUM)]
        [Priority(2)]
        public void ReleaseSellToCoverDuringBlackout_TC18003(AwardType awardType)
        {
            var taxPaymentMethod = TaxPaymentMethod.SellToCover;
            var transactionType = TransactionType.FullRSTax;

            // Create a security with a blackout period
            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.SecurityName = GetNextName();
            security.MarketPrices = SecurityFactory.CreateRandomMarketPrices(DateTime.Today.AddMonths(-3), DateTime.Today.AddMonths(3));
            security.BlackoutPeriods.Add(SecurityFactory.CreateBlackoutPeriod(GetNextName(), DateTime.Today.AddMonths(-3), DateTime.Today.AddMonths(3)));
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            // Create a plan with Sell To Cover as the default tax payment method
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id, GetNextName());
            plan.AddAllTaxPaymentMethods();
            var taxPaymentConfiguration = plan.FindTaxPaymentConfiguration(awardType, transactionType);
            taxPaymentConfiguration.DefaultTaxPaymentMethod = taxPaymentMethod;
            taxPaymentConfiguration.DefaultTaxPaymentMethodDuringBlackout = taxPaymentMethod;
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a participant located in California (to ensure there will be taxes)
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.ResidentialAddress.Country = "United States";
            equityHolder.ResidentialAddress.State = "California";
            equityHolder.ResidentialAddress.AsOfDate = new DateTime(2001, 1, 1);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award with vested shares
            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.Cliff, awardDate: DateTime.Today.AddMonths(-2));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Process a release
            if (awardType.IsPerformance())
                ProcessPerformanceEvents.Reload().VestWithReleaseMultiplier(award.AwardNumber, 100);
            else
                ProcessRsEventsPage.Reload().Process(award.AwardNumber, RsEventTypes.VestWithRelease);

            // Open the transaction and verify the tax payment method
            try
            {
                var transactionPage = EquityTransactionsList.Load().OpenTransaction(award.AwardNumber, transactionType);
                Assert.That(transactionPage.TaxPaymentMethodAsEnum, Is.EqualTo(taxPaymentMethod));
            }
            catch (TransactionNotFoundException)
            {
                Assert.Inconclusive("Bug 34178:Unable to process a Vest with Release event during blackout using Sell to Cover payment method");
            }
        }

        [TestCase(AwardType.ISO)]
        [TestCase(AwardType.NQSO)]
        [TestCase(AwardType.CSAR)]
        [TestCase(AwardType.SSAR)]
        [TestCase(AwardType.PNQ)]
        [TestCase(AwardType.RSA)]
        [TestCase(AwardType.RSU)]
        [TestCase(AwardType.RSP)]
        [TestCase(AwardType.CRSU)]
        [TestCase(AwardType.PSSB)]
        [TestCase(AwardType.PSSM)]
        [TestCase(AwardType.PSUB)]
        [TestCase(AwardType.PSUM)]
        [TestCase(AwardType.CPSUM)]
        [TestCase(AwardType.CPSUB)]
        public void Enable83bElectionsOnlyForRsaAndRsp(AwardType awardType)
        {
            bool expected83bEnabled = awardType == AwardType.RSA || awardType == AwardType.RSP;

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, TestData.PlanId.OptionPlan);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, false);

            // Open the award profile page and check if 83(b) elections are available
            var detailsPage = new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage).Load();
            if (awardType == AwardType.PSSM || awardType == AwardType.PSSB || awardType == AwardType.CPSUB)
                Assume.That(detailsPage.Opted83bEnabled, Is.EqualTo(expected83bEnabled), "Bug 34189:UX - 83(b) election field in award profile is enabled for PSS and CPSUB awards");
            Assert.That(detailsPage.Opted83bEnabled, Is.EqualTo(expected83bEnabled));
            if (awardType == AwardType.RSP)
                Assume.That(detailsPage.TaxEvents.Any(e => e.TransactionType == TransactionType._83bElection), Is.EqualTo(expected83bEnabled), "Bug 34191:UX - Cannot choose a tax payment method for RSP awards");
            Assert.That(detailsPage.TaxEvents.Any(e => e.TransactionType == TransactionType._83bElection), Is.EqualTo(expected83bEnabled));
        }

        [TestCase(AwardType.RSU, true)]
        [TestCase(AwardType.RSU, false)]
        [TestCase(AwardType.PSUM, true)]
        [TestCase(AwardType.PSUM, false)]
        [Priority(1)]
        public void DeferredReleaseShouldOnlyBeProcessableWhenThereIsMarketPrice_TC31255(AwardType awardType, bool hasMarketPrice)
        {
            var awardDate = new DateTime(2016, 8, 1);
            var deferralDate = new DateTime(2018, 1, 5);

            // Create a security
            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.SecurityName = GetNextName();
            security.MarketPrices.Clear();
            security.AddMarketPrice(awardDate.AddYears(1).AddDays(-1), 50);
            if (hasMarketPrice)
                security.AddMarketPrice(deferralDate.AddDays(-1), 50);
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id, GetNextName());
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = (IRestrictedAward)AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneYear, null, awardDate);
            award.AwardNumber = GetNextName();
            award.ReleaseDateAfterDeferral = deferralDate;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Process Vest with Deferral
            if (awardType.IsPerformance())
            {
                ProcessPerformanceEvents.Reload();
                ProcessPerformanceEvents.VestWithDeferralMultiplier(award.AwardNumber, 100);
            }
            else
            {
                ProcessRsEventsPage.Reload();
                ProcessRsEventsPage.Process(award.AwardNumber, RsEventTypes.VestWithDeferral);
            }

            // Try to process Deferred Release and check if the award is processable
            if (awardType.IsPerformance())
            {
                ProcessPerformanceEvents.Load();
                ProcessPerformanceEvents.SelectEventType(PerformanceEventType.DeferredRelease);
                ProcessPerformanceEvents.ViewRecords();
                ProcessPerformanceEvents.FilterByGrantNumber(award.AwardNumber);
                Assert.That(ProcessPerformanceEvents.Grid.Count, Is.EqualTo(1));
                Assert.That(ProcessPerformanceEvents.Grid.IsRowSelectable(0), Is.EqualTo(hasMarketPrice));
            }
            else
            {
                ProcessRsEventsPage.Load();
                ProcessRsEventsPage.ViewRecords(award.AwardNumber, RsEventTypes.DeferredRelease);
                Assert.That(ProcessRsEventsPage.Grid.Count, Is.EqualTo(1));
                Assert.That(ProcessRsEventsPage.Grid.IsRowSelectable(0), Is.EqualTo(hasMarketPrice));
            }

            // If there is a market price, complete the Deferred Release event
            if (hasMarketPrice)
            {
                if (awardType.IsPerformance())
                {
                    ProcessPerformanceEvents.Grid.SelectAll();
                    ProcessPerformanceEvents.Actions.ProcessSelectedAndConfirm();
                }
                else
                {
                    ProcessRsEventsPage.Grid.SelectAll();
                    ProcessRsEventsPage.Actions.ProcessSelectedAndConfirm();
                }
            }
        }

        [Test]
        [Priority(2)]
        public void ReleasingMultipleTranches_TC24309_TC24310()
        {
            var awardType = AwardType.RSU;
            var awardDate = DateTime.Today.AddYears(-5);

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = (IRestrictedAward)AwardFactory.CreateAward(awardType, equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.FourYear25, null, awardDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Start processing Vest with Release
            ProcessRsEventsPage.Reload();
            ProcessRsEventsPage.SelectEventType(RsEventTypes.VestWithRelease);
            ProcessRsEventsPage.EnterGrantNumber(award.AwardNumber);
            ProcessRsEventsPage.SetVestDateRanges("01/01/1900", DiabloHelper.Today());
            ProcessRsEventsPage.ViewRecords();

            // 4 tranches should appear in the list
            Assert.That(ProcessRsEventsPage.Grid.Count, Is.EqualTo(4));

            // Process all 4 tranches
            ProcessRsEventsPage.Grid.SelectAll();
            var transactionListPage = ProcessRsEventsPage.Actions.ProcessSelectedAndConfirm();

            // Check that there are 4 release transactions in the list
            transactionListPage.FilterByGrantNumberAndTransactionType(award.AwardNumber, TransactionType.FullRSTax);
            Assert.That(transactionListPage.Grid.Count, Is.EqualTo(4));
        }

        [Test]
        [Priority(1)]
        public void UpdatingSharesWithheldToCoverInAwardDetails_TC32074()
        {
            var awardType = AwardType.RSA;

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.ResidentialAddress.Country = "United States";
            equityHolder.ResidentialAddress.State = "California";
            equityHolder.ResidentialAddress.AsOfDate = new DateTime(2001, 1, 1);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = (IRestrictedAward)AwardFactory.CreateAward(awardType, equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.Cliff, null, DateTime.Today.AddMonths(-1));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            award.SetAwardProcessingDefault(TransactionType.FullRSTax, ElectionMethod.WithholdToCover, AwardPaymentMethod.WithholdToCover, ShareElectionMethod.HoldRemaining);
            ApiClient.UpdateAward(award);

            // Process Vest with Release
            ProcessRsEventsPage.Reload().Process(award.AwardNumber, RsEventTypes.VestWithRelease);

            // Open the transaction details and remember the number of shares withheld
            var transactionPage = EquityTransactionsList.Load().OpenTransaction(award.AwardNumber, TransactionType.FullRSTax);
            var sharesWithheld = transactionPage.SharesWithheldForTaxesAsDecimal;
            Assert.That(sharesWithheld, Is.Positive);

            // Open the award details and check that the number of shares withheld matches that in the transaction details
            var grantDetailsPage = new GrantDetailsTransactions(Driver, awardType, award.Id, SecuredPage).Load();
            Assert.That(grantDetailsPage.TaxableEventsGrid.Count, Is.EqualTo(1));
            var sharesWithheldInAward = grantDetailsPage.TaxableEventsGrid.GetColumnOfDecimals(GrantDetailsTransactions.TaxableEventsGridColumn.SharesWithheld).Single();
            Assert.That(sharesWithheldInAward, Is.EqualTo(sharesWithheld));

            // Open the transaction details and add another tax item
            transactionPage = EquityTransactionsList.Load().OpenTransaction(award.AwardNumber, TransactionType.FullRSTax);
            transactionPage.AddTaxItem(TestData.TaxItem.Federal, TaxItemType.Rate, 10);

            // The number of shares withheld should increase
            var sharesWithheld2 = transactionPage.SharesWithheldForTaxesAsDecimal;
            Assert.That(sharesWithheld2, Is.GreaterThan(sharesWithheld));

            // Open the award details and check that the number of shares withheld matches the new value
            grantDetailsPage = new GrantDetailsTransactions(Driver, awardType, award.Id, SecuredPage).Load();
            Assert.That(grantDetailsPage.TaxableEventsGrid.Count, Is.EqualTo(1));
            var sharesWithheldInAward2 = grantDetailsPage.TaxableEventsGrid.GetColumnOfDecimals(GrantDetailsTransactions.TaxableEventsGridColumn.SharesWithheld).Single();
            Assert.That(sharesWithheldInAward2, Is.EqualTo(sharesWithheld2));
        }

        [Test]
        [Priority(2)]
        public void FilteringByGrantDateWhenProcessingVestWithRelease_TC22247()
        {
            var awardType = AwardType.RSA;
            var awardDate = DateTime.Today.AddYears(-5);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = (IRestrictedAward)AwardFactory.CreateAward(awardType, equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.Cliff, null, awardDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Filter by a date interval that includes the grant date, and check that the award appears in the list
            ProcessRsEventsPage.Reload();
            ProcessRsEventsPage.SelectEventType(RsEventTypes.VestWithRelease);
            ProcessRsEventsPage.ClearVestDateRanges();
            ProcessRsEventsPage.SetGrantDateRanges(awardDate.AddDays(-1), awardDate.AddDays(1));
            ProcessRsEventsPage.ViewRecords();
            ProcessRsEventsPage.Grid.FilterReset(Column.GrantNumber, award.AwardNumber);
            Assert.That(ProcessRsEventsPage.Grid.Count, Is.EqualTo(1));

            // Filter by a date interval that doesn't include the grant date, and check that the award doesn't appear in the list
            ProcessRsEventsPage.Reset();
            ProcessRsEventsPage.SelectEventType(RsEventTypes.VestWithRelease);
            ProcessRsEventsPage.ClearVestDateRanges();
            ProcessRsEventsPage.SetGrantDateRanges(awardDate.AddDays(-2), awardDate.AddDays(-3));
            ProcessRsEventsPage.ViewRecordsOrNoRecords();
            if (!ProcessRsEventsPage.NoRecordsDisplayed)
            {
                ProcessRsEventsPage.Grid.FilterReset(Column.GrantNumber, award.AwardNumber);
                Assert.That(ProcessRsEventsPage.Grid.Count, Is.EqualTo(0));
            }
        }

        [Test]
        [Priority(2)]
        public void FilteringByVestDateWhenProcessingVestWithRelease_TC22248()
        {
            var awardType = AwardType.RSA;
            var awardDate = DateTime.Today.AddYears(-5);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = (IRestrictedAward)AwardFactory.CreateAward(awardType, equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.Cliff, null, awardDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Filter by a date interval that includes the vesting date, and check that the award appears in the list
            ProcessRsEventsPage.Reload();
            ProcessRsEventsPage.SelectEventType(RsEventTypes.VestWithRelease);
            ProcessRsEventsPage.EnterVestStartDate(award.VestingStopDate.Value.AddDays(-1));
            ProcessRsEventsPage.EnterVestEndDate(award.VestingStopDate.Value.AddDays(1));
            ProcessRsEventsPage.ViewRecords();
            ProcessRsEventsPage.Grid.FilterReset(Column.GrantNumber, award.AwardNumber);
            Assert.That(ProcessRsEventsPage.Grid.Count, Is.EqualTo(1));

            // Filter by a date interval that doesn't include the vesting date, and check that the award doesn't appear in the list
            ProcessRsEventsPage.Reset();
            ProcessRsEventsPage.SelectEventType(RsEventTypes.VestWithRelease);
            ProcessRsEventsPage.EnterVestStartDate(award.VestingStopDate.Value.AddDays(-3));
            ProcessRsEventsPage.EnterVestEndDate(award.VestingStopDate.Value.AddDays(-2));
            ProcessRsEventsPage.ViewRecordsOrNoRecords();
            if (!ProcessRsEventsPage.NoRecordsDisplayed)
            {
                ProcessRsEventsPage.Grid.FilterReset(Column.GrantNumber, award.AwardNumber);
                Assert.That(ProcessRsEventsPage.Grid.Count, Is.EqualTo(0));
            }
        }

        [Test]
        [Priority(2)]
        public void EventScheduledDateFieldShouldBePresent_TC22252()
        {
            var awardType = AwardType.RSA;
            var awardDate = DateTime.Today.AddYears(-5);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = (IRestrictedAward)AwardFactory.CreateAward(awardType, equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.Cliff, null, awardDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.VestWithRelease);

            EquityTransactionsList.Load();
            var transactionPage = EquityTransactionsList.OpenTransaction(award.AwardNumber, TransactionType.FullRSTax);

            Assert.That(transactionPage.ScheduledDateVisible);
            Assert.That(transactionPage.ScheduledDateAsDateTime, Is.EqualTo(transactionPage.EventDateAsDateTime));
        }

        [TestCase(AwardType.RSA)]
        [TestCase(AwardType.RSU)]
        [TestCase(AwardType.RSP)]
        [Priority(2)]
        public void SubsidiaryCodeOnProcessRsEventsPage_TC31283(AwardType awardType)
        {
            var subsidiaryCode = GetNextName();
            TestTemporaryEntities.CreateLookup(LookupCategory.SubsidiaryCode, subsidiaryCode, subsidiaryCode);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.EquityHolderCompanyInfo.Subsidiary = subsidiaryCode;
            equityHolder.EquityHolderCompanyInfo.SubsidiaryAsOf = equityHolder.AsOfDate;
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = (IRestrictedAward)AwardFactory.CreateAward(awardType, equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.Cliff, null, DateTime.Today.AddMonths(-1));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            ProcessRsEventsPage.Reload();
            ProcessRsEventsPage.ViewRecords(award.AwardNumber, RsEventTypes.VestWithRelease);

            ProcessRsEventsPage.Grid.ScrollToColumn("SUBSIDIARY");
            var subsidiary = ProcessRsEventsPage.Grid.GetColumn("SUBSIDIARY").Single();
            Assert.That(subsidiary, Is.EqualTo(subsidiaryCode));
        }

        [Test]
        [Priority(2)]
        public void VestWithDeferralForSingleAward_TC35592()
        {
            var awardDate = new DateTime(2016, 6, 21);
            var deferredReleaseDate = new DateTime(2018, 6, 29);
            var filterDates = new[] { new DateTime(2018, 6, 1), new DateTime(2018, 6, 21) };

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award1 = AwardFactory.CreateRSU(equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.TwoYear50, awardDate);
            award1.AwardNumber = GetNextName();
            award1.ReleaseDateAfterDeferral = deferredReleaseDate;
            award1 = TestTemporaryEntities.CreateAndGetAward(award1, true);

            var award2 = AwardFactory.CreateRSU(equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.TwoYear50, awardDate);
            award2.AwardNumber = GetNextName();
            award2.ReleaseDateAfterDeferral = deferredReleaseDate;
            award2 = TestTemporaryEntities.CreateAndGetAward(award2, true);

            ProcessRsEventsPage.Load()
                .SelectEventType(RsEventTypes.VestWithDeferral)
                .SetVestDateRanges(filterDates[0], filterDates[1])
                .ViewRecords();
            ProcessRsEventsPage.Grid.SelectWhere(award1.AwardNumber, Column.GrantNumber, "GRANT NUMBER");
            var confirmDialog = ProcessEventsActions.ProcessSelected();
            Assert.That(confirmDialog.ModalBodyText, Does.Contain(" 1 Tax Event"));
            Assert.That(confirmDialog.ModalBodyText, Does.Contain(" 1 RSU Deferral"));

            confirmDialog.OkAndRedirect();
            EquityTransactionsList.Load();
            EquityTransactionsList.FilterByParticipantId(equityHolder.EquityHolderCode);
            Assert.That(EquityTransactionsList.Grid.Count, Is.EqualTo(1));
            EquityTransactionsList.FilterByGrantNumber(award2.AwardNumber);
            Assert.That(EquityTransactionsList.Grid.Count, Is.EqualTo(0));
        }

        [Test]
        [Priority(1)]
        public void DontAllowToProcessVestingWithoutMarketPrice_TC31392()
        {
            var awardDate = new DateTime(2016, 8, 1);
            var deferredReleaseDate = new DateTime(2018, 1, 3);

            // Create a security without market prices
            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.SecurityName = GetNextName();
            security.MarketPrices.Clear();
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id, GetNextName());
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create two awards with deferral dates
            var award1 = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneYear, awardDate);
            award1.AwardNumber = GetNextName();
            award1.ReleaseDateAfterDeferral = deferredReleaseDate;
            award1 = TestTemporaryEntities.CreateAndGetAward(award1, true);

            var award2 = AwardFactory.CreateRSA(equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneYear, awardDate);
            award2.AwardNumber = GetNextName();
            award2 = TestTemporaryEntities.CreateAndGetAward(award2, true);

            // The award should not be available for Vest with Deferral because there is no market price on the vesting date
            ProcessRsEventsPage.Reload()
                .SelectEventType(RsEventTypes.VestWithDeferral)
                .ClearVestDateRanges()
                .EnterGrantNumber(award1.AwardNumber)
                .ViewRecords();
            Assert.That(ProcessRsEventsPage.Grid.Count, Is.Positive);
            Assert.That(Enumerable.Range(0, ProcessRsEventsPage.Grid.Count).Select(i => ProcessRsEventsPage.Grid.IsRowSelectable(i)), Is.All.False);

            // Add a market price on the vesting date
            ApiClient.CreateMarketPrice(security.Id, SecurityFactory.CreateMarketPrice(awardDate.AddYears(1).AddDays(-1), 100, 100, 100, 100));

            // Now vesting can be processed
            ProcessRsEventsPage.Reload().Process(award1.AwardNumber, RsEventTypes.VestWithDeferral);
            ProcessRsEventsPage.Reload().Process(award2.AwardNumber, RsEventTypes.VestWithRelease);

            // The award should not be available for Deferral Release because there is no market price on the deferral date
            ProcessRsEventsPage.Load()
                .SelectEventType(RsEventTypes.DeferredRelease)
                .EnterGrantNumber(award1.AwardNumber)
                .ViewRecords();
            Assert.That(ProcessRsEventsPage.Grid.Count, Is.Positive);
            Assert.That(Enumerable.Range(0, ProcessRsEventsPage.Grid.Count).Select(i => ProcessRsEventsPage.Grid.IsRowSelectable(i)), Is.All.False);

            // Add a market price on the deferral date
            ApiClient.CreateMarketPrice(security.Id, SecurityFactory.CreateMarketPrice(deferredReleaseDate.AddDays(-1), 100, 100, 100, 100));

            // Now Deferred Release can be processed
            ProcessRsEventsPage.Reload().Process(award1.AwardNumber, RsEventTypes.DeferredRelease);
        }

        [TestCase(AwardType.RSA)]
        [TestCase(AwardType.CRSU)]
        [TestCase(AwardType.PSUB)]
        [TestCase(AwardType.CPSUM)]
        [Priority(2)]
        public void ParticipantStatusInTransactionDetails_TC44337(AwardType awardType)
        {
            var awardDate = DateTime.Today.AddMonths(-5);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, FixtureEntityBin.Plan.Id, FixtureEntityBin.VestingTemplateOneMonth.Id, null, awardDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            if (awardType.IsPerformance())
            {
                if (awardType.IsBankingModel())
                    ApiClient.ProcessPerformanceEvent(award.AwardNumber, PerformanceAwardType.Banking, PerformanceEventType.PerformanceBanking, 100);
                ApiClient.ProcessPerformanceEvent(
                    award.AwardNumber,
                    awardType.GetPerformanceAwardType(),
                    awardType.IsCashSettled() ? PerformanceEventType.CpsuPayoutWithRelease : PerformanceEventType.VestWithRelease,
                    100);
            }
            else
            {
                ApiClient.ProcessRestrictedAwardEvent(
                    awardType.IsCashSettled() ? TaxEventType.CRSUPayoutWithRelease : TaxEventType.VestWithRelease,
                    award.Id, award.AwardNumber,
                    award.VestingStopDate.Value);
            }

            EquityTransactionsList.Load();
            var transactionDetailsPage = EquityTransactionsList.OpenTransaction(award.AwardNumber);
            Assert.That(transactionDetailsPage.ParticipantStatusAsEnum, Is.EqualTo(EquityHolderStatus.Active));

            var participantProfile = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage);
            participantProfile.Load().Terminate(DateTime.Today, TermReason.Involuntary);

            EquityTransactionsList.Load();
            transactionDetailsPage = EquityTransactionsList.OpenTransaction(award.AwardNumber);
            Assert.That(transactionDetailsPage.ParticipantStatusAsEnum, Is.EqualTo(EquityHolderStatus.Terminated));
        }

        [TestCase(AwardType.RSA)]
        [TestCase(AwardType.CRSU)]
        public void SuspendVestProcessingDateRange(AwardType awardType)
        {
            var eventType = awardType.IsCashSettled() ? RsEventTypes.CrsuPayoutWithRelease : RsEventTypes.VestWithRelease;
            var awardDate = DateTime.Today.AddMonths(-5);
            var suspensionBegin = awardDate.AddMonths(11);
            var suspensionEnd = awardDate.AddMonths(13);

            var award = AwardFactory.CreateAward(awardType, FixtureEntityBin.EquityHolder.Id, FixtureEntityBin.Plan.Id, FixtureEntityBin.VestingTemplateOneYear.Id, FixtureEntityBin.PerformanceCycleOneYear.Id, awardDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var grantDetailsPage = new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage).Load();
            grantDetailsPage.SelectSuspendVestProcessing(AwardSuspensionType.Other);
            grantDetailsPage.EnterSuspenseEffectiveDate(suspensionBegin);
            grantDetailsPage.EnterSuspenseReleaseDate(suspensionEnd);
            grantDetailsPage.Actions.Save();

            // An award with suspension should not appear in the list unless "Unsuspended" is checked
            ProcessRsEventsPage.Load()
                .SelectEventType(eventType)
                .EnterGrantNumber(award.AwardNumber)
                .ClearVestDateRanges()
                .ViewRecordsOrNoRecords();
            Assert.That(ProcessRsEventsPage.NoRecordsDisplayed, Is.True, "NoRecordsDisplayed");

            // Select "Unsuspended" and find the award in the list
            ProcessRsEventsPage.Reset()
                .SelectEventType(eventType)
                .EnterGrantNumber(award.AwardNumber);
            ProcessRsEventsPage.Unsuspended.Select();
            ProcessRsEventsPage.SetVestDateRanges(awardDate, suspensionEnd);
            ProcessRsEventsPage.ViewRecords();
            Assert.That(ProcessRsEventsPage.Grid.Count, Is.EqualTo(1), "Grid.Count");
            Assert.That(ProcessRsEventsPage.Grid.GetColumn(Column.GrantNumber).Single(), Is.EqualTo(award.AwardNumber), "AwardNumber");
        }

        [Test]
        public void DeletingRsaVestWithReleaseShouldDeleteWithholdToCoverRepurchase()
        {
            // Create a tax item
            var taxItem = TaxItemFactory.CreateTaxItem(TestData.Country.UnitedStates, TestData.State.NorthDakota);
            taxItem.Name = GetNextName();
            taxItem.AddRate(DateTime.Today.AddYears(-10), 8);
            taxItem.Id = TestTemporaryEntities.CreateTaxItemForTransactionType(taxItem, "FullRSTax");

            // Create a participant the tax item applies to
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.WithAddress(AddressType.Residential, taxItem.Country, taxItem.StateOrProvince);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = AwardFactory.CreateRSA(equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.FourYear25);
            award.AwardNumber = GetNextName();
            award.SharesGranted = StaticRandom.GetInt(300, 1000);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Set tax election for Vest with Release to Withhold to Cover
            award.SetAwardProcessingDefault(TransactionType.FullRSTax, ElectionMethod.WithholdToCover, AwardPaymentMethod.WithholdToCover, ShareElectionMethod.HoldRemaining);
            ApiClient.UpdateAward(award);

            // Open award details and look at the number of shares issued
            var awardTransactionsPage = new GrantDetailsTransactions(Driver, award.AwardType, award.Id, SecuredPage).Load();
            var securityTransactionRows = awardTransactionsPage.SecurityTransactionsGridRows;
            var activeSharesIssued = securityTransactionRows.Where(r => r.Status == IssueStatus.Active && r.Type == IssueType.RestrictedStock)
                .Select(r => r.SharesIssued).ToArray();
            var purchases = securityTransactionRows.Where(r => r.Status == IssueStatus.Active && r.Type == IssueType.Purchase)
                .Select(r => r.SharesIssued).ToArray();
            Assert.That(purchases, Is.Empty);
            Assert.That(activeSharesIssued, Is.EqualTo(new[] { award.SharesGranted }));

            // Process Vest with Release
            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.VestWithRelease);

            // Open award details and look at the number of shares issued again
            awardTransactionsPage = new GrantDetailsTransactions(Driver, award.AwardType, award.Id, SecuredPage).Load();
            var sharesWithheld = awardTransactionsPage.TaxableEventsGrid.GetColumnOfDecimals(GrantDetailsTransactions.TaxableEventsGridColumn.SharesWithheld).ToArray();
            securityTransactionRows = awardTransactionsPage.SecurityTransactionsGridRows;
            activeSharesIssued = securityTransactionRows.Where(r => r.Status == IssueStatus.Active && r.Type == IssueType.RestrictedStock)
                .Select(r => r.SharesIssued).ToArray();
            purchases = securityTransactionRows.Where(r => r.Status == IssueStatus.Active && r.Type == IssueType.Purchase)
                .Select(r => r.SharesIssued).ToArray();

            // Now the WTC shares should be repurchased
            Assert.That(purchases, Is.EqualTo(sharesWithheld));
            Assert.That(activeSharesIssued, Is.EqualTo(new[] { award.SharesGranted - sharesWithheld.Sum() }));

            // Delete the Vest with Release event
            awardTransactionsPage.TaxableEventsGrid.SelectAll();
            awardTransactionsPage.DeleteTaxableEventsAndConfirm();

            // Security transactions should go back to the state before the vesting event
            securityTransactionRows = awardTransactionsPage.SecurityTransactionsGridRows;
            activeSharesIssued = securityTransactionRows.Where(r => r.Status == IssueStatus.Active && r.Type == IssueType.RestrictedStock)
                .Select(r => r.SharesIssued).ToArray();
            purchases = securityTransactionRows.Where(r => r.Status == IssueStatus.Active && r.Type == IssueType.Purchase)
                .Select(r => r.SharesIssued).ToArray();
            Assert.That(purchases, Is.Empty);
            Assert.That(activeSharesIssued, Is.EqualTo(new[] { award.SharesGranted }));
        }

        [TestCase(AwardType.RSA)]
        [TestCase(AwardType.RSU)]
        [TestCase(AwardType.PSUM)]
        [TestCase(AwardType.PSSB)]
        public void ChangingSharesWithheldForTaxesShouldChangeSecurityTransactions(AwardType awardType)
        {
            // Create a tax item
            var taxItem = TaxItemFactory.CreateTaxItem(TestData.Country.UnitedStates, TestData.State.NorthDakota);
            taxItem.Name = GetNextName();
            taxItem.AddRate(DateTime.Today.AddYears(-10), 8);
            taxItem.Id = TestTemporaryEntities.CreateTaxItemForTransactionType(taxItem, "FullRSTax");

            // Create a participant the tax item applies to
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.WithAddress(AddressType.Residential, taxItem.Country, taxItem.StateOrProvince);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = (IRestrictedAward)AwardFactory.CreateAward(awardType, equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.OneYear, TestData.PerformanceCycleId.OneYearCycle);
            award.AwardNumber = GetNextName();
            award.SetSharesGranted(StaticRandom.GetInt(300, 1000));
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Set tax election for Vest with Release to Withhold to Cover
            award.SetAwardProcessingDefault(TransactionType.FullRSTax, ElectionMethod.WithholdToCover, AwardPaymentMethod.WithholdToCover, ShareElectionMethod.HoldRemaining);
            ApiClient.UpdateAward(award);

            // Process a taxable event
            if (awardType.IsPerformance())
            {
                if (awardType.IsBankingModel())
                    ApiClient.ProcessPerformanceEvent(award.AwardNumber, PerformanceAwardType.Banking, PerformanceEventType.PerformanceBanking, 100);
                ApiClient.ProcessPerformanceEvent(award.AwardNumber, awardType.GetPerformanceAwardType(), awardType.IsCashSettled() ? PerformanceEventType.CpsuPayoutWithRelease : PerformanceEventType.VestWithRelease, 100);
            }
            else
            {
                ApiClient.ProcessRestrictedAwardEvent(awardType.IsCashSettled() ? TaxEventType.CRSUPayoutWithRelease : TaxEventType.VestWithRelease, award.Id, award.AwardNumber, award.VestingStopDate.Value);
            }

            var transactionDetailsPage = EquityTransactionsList.Load().OpenTransaction(award.AwardNumber);
            var oldSharesWithheld = awardType.IsPerformance() ? transactionDetailsPage.SharesWithheldAsDecimal : transactionDetailsPage.SharesWithheldForTaxesAsDecimal;
            Assert.That(oldSharesWithheld, Is.Positive);

            // Open award details and look at the number of shares issued
            var awardTransactionsPage = new GrantDetailsTransactions(Driver, award.AwardType, award.Id, SecuredPage).Load();
            var securityTransactionRows = awardTransactionsPage.SecurityTransactionsGridRows;
            var activeSharesIssued = securityTransactionRows
                .Where(r => r.Status == IssueStatus.Active && r.Type == IssueType.RestrictedStock)
                .Select(r => r.SharesIssued).ToArray();
            Assert.That(activeSharesIssued.Sum(), Is.EqualTo(award.SharesGranted - oldSharesWithheld));

            transactionDetailsPage = EquityTransactionsList.Load().OpenTransaction(award.AwardNumber);
            transactionDetailsPage.AddTaxItem(TestData.TaxItem.Federal, TaxItemType.Amount, 1000);
            var newSharesWithheld = awardType.IsPerformance() ? transactionDetailsPage.SharesWithheldAsDecimal : transactionDetailsPage.SharesWithheldForTaxesAsDecimal;
            Assert.That(newSharesWithheld, Is.GreaterThan(oldSharesWithheld));

            awardTransactionsPage.Reload();
            securityTransactionRows = awardTransactionsPage.SecurityTransactionsGridRows;
            activeSharesIssued = securityTransactionRows
                .Where(r => r.Status == IssueStatus.Active && r.Type == IssueType.RestrictedStock)
                .Select(r => r.SharesIssued).ToArray();
            Assert.That(activeSharesIssued.Sum(), Is.EqualTo(award.SharesGranted - newSharesWithheld));
        }
    }
}
