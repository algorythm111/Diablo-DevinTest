using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Helpers;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Securities.Enums;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Flows;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using static EM.Tests.UI.Model.Diablo.Administration.Grants.ProcessRsEventsPage;
using Assert = NUnit.Framework.Assert;
using EM.BusinessLogic.Enums;

namespace EM.Tests.UI.Admin.Grants
{
    public class CreateGrantFractionalShares : BaseDiabloTest
    {
        private Security security;
        private StockIncentivePlan plan;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            security = SecurityFactory.CreateSecurity(CompanyId, SecurityType.CommonStock);
            security.MarketPrices = SecurityFactory.CreateRandomMarketPrices(DateTime.Today.AddMonths(-3), DateTime.Today.AddDays(1));
            security.Id = FixtureTemporaryEntities.CreateSecurity(security);

            plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.PlanName = security.SecurityName;
            plan.SharePrecision = 8;
            plan.AddAllTaxPaymentMethods();
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);
        }

        [TestCase(AwardType.RSA, 0.3478171123, null)]
        [TestCase(AwardType.RSU, 10.999, null)]
        [TestCase(AwardType.RSP, 1000.005, null)]
        [TestCase(AwardType.PSUM, 333.333, 88)]
        [TestCase(AwardType.PSSB, 5.5, 111)]
        public void VestWithReleaseFractionalShares(AwardType awardType, decimal sharesGranted, int? performanceFactor)
        {
            var awardDate = DateTime.Today.AddMonths(-2).AddDays(15);
            var expectedSharesReleased = sharesGranted * (performanceFactor ?? 100) / 100m;

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = (IRestrictedAward)AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneMonth, TestData.PerformanceCycleId.OneMonthCycle, awardDate);
            award.AwardNumber = GetNextName();
            award.SharesGranted = sharesGranted;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            if (awardType.IsPerformance())
            {
                if (awardType.IsBankingModel())
                {
                    ProcessPerformanceEvents.Load().PerformanceBanking(award.AwardNumber, performanceFactor.Value);
                    ProcessPerformanceEvents.Load().VestWithReleaseBanking(award.AwardNumber);
                }
                else
                {
                    ProcessPerformanceEvents.Load().VestWithReleaseMultiplier(award.AwardNumber, performanceFactor.Value);
                }
            }
            else
            {
                ProcessRsEventsPage.Load();
                ProcessRsEventsPage.ViewRecords(award.AwardNumber, RsEventTypes.VestWithRelease);
                Assert.That(ProcessRsEventsPage.Grid.Count, Is.EqualTo(1));
                var awardToProcessRow = ProcessRsEventsPage.Grid.GetRow(0);
                Assert.That(decimal.Parse(awardToProcessRow["SHARES GRANTED"]), Is.EqualTo(sharesGranted).Within(1e-8));
                Assert.That(decimal.Parse(awardToProcessRow["SHARES FOR EVENT"]), Is.EqualTo(sharesGranted).Within(1e-8));
                ProcessRsEventsPage.ProcessAllRecords();
            }

            var grantDetailsProfile = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage).Load();
            Assert.Multiple(() =>
            {
                Assert.That(grantDetailsProfile.SharesGrantedAsDecimal, Is.EqualTo(award.SharesGranted).Within(1e-8), "SharesGranted");
                Assert.That(grantDetailsProfile.VestedBalanceAsDecimal, Is.EqualTo(expectedSharesReleased).Within(1e-8), "VestedBalance");
                Assert.That(grantDetailsProfile.VestedReleasedAsDecimal, Is.EqualTo(expectedSharesReleased).Within(1e-8), "VestedReleased");
            });

            if (awardType.IsPerformance())
            {
                var grantDetailsPerformance = new GrantDetailsPerformance(Driver, award.AwardType, award.Id, SecuredPage).Load();
                Assert.That(grantDetailsPerformance.TargetSharesGrantedAsDecimal, Is.EqualTo(sharesGranted).Within(1e-8));
                Assert.That(grantDetailsPerformance.CycleSegments.GetColumnOfDecimals("Cycle Target Shares").Single(), Is.EqualTo(sharesGranted).Within(1e-8));
                Assert.That(grantDetailsPerformance.MetricSegments.GetColumnOfDecimals("Metric Target Shares").Single(), Is.EqualTo(sharesGranted).Within(1e-8));
            }

            var grantDetailsTransactions = new GrantDetailsTransactions(Driver, award.AwardType, award.Id, SecuredPage).Load();
            Assert.That(grantDetailsTransactions.TaxableEventsGrid.Count, Is.EqualTo(1));
            var transactionRow = grantDetailsTransactions.TaxableEventsGridRows.First();
            Assert.That(transactionRow.AwardSharesTaxed, Is.EqualTo(expectedSharesReleased).Within(1e-8));
            //Assert.That(grantDetailsTransactions.SecurityTransactionsGrid.Count, Is.EqualTo(1));
            //var securityTransactionRow = grantDetailsTransactions.SecurityTransactionsGrid.GetRow(0);          
            Assume.That(grantDetailsTransactions.SecurityTransactionsGrid.GetColumnOfDecimals(GrantDetailsTransactions.SecurityTransactionsGridColumn.SharesIssued).Sum(),
                Is.EqualTo(expectedSharesReleased).Within(1e-8),
                "Shares Issued / User Story 35719: IS4954: UX - Fractional Shares");

            var grantDetailsCancellations = new GrantDetailsCancellations(Driver, award.AwardType, award.Id, SecuredPage).Load();
            Assert.Multiple(() =>
            {
                Assert.That(grantDetailsCancellations.GrantedAsDecimal, Is.EqualTo(award.SharesGranted).Within(1e-8));
                Assert.That(grantDetailsCancellations.VestedAndEarnedAsDecimal, Is.EqualTo(expectedSharesReleased).Within(1e-8));
            });

            GrantsList.Load();
            GrantsList.Grid.FilterReset();
            GrantsList.FilterByGrantNumber(award.AwardNumber);
            Assert.That(GrantsList.Grid.Count, Is.EqualTo(1));
            var awardRow = GrantsList.Grid.GetRow(0);
            Assert.That(decimal.Parse(awardRow[GrantsList.Column.SharesGranted]), Is.EqualTo(sharesGranted).Within(1e-8));
            Assert.That(decimal.Parse(awardRow[GrantsList.Column.SharesVested]), Is.EqualTo(expectedSharesReleased).Within(1e-8));
            Assert.That(decimal.Parse(awardRow[GrantsList.Column.SharesReleased]), Is.EqualTo(expectedSharesReleased).Within(1e-8));

            EquityTransactionsList.Load();
            EquityTransactionsList.FilterByGrantNumber(award.AwardNumber);
            Assert.That(EquityTransactionsList.Grid.Count, Is.EqualTo(1));
            var equityTransactionRow = EquityTransactionsList.Grid.GetRow(0);
            Assert.That(decimal.Parse(equityTransactionRow[EquityTransactionsList.Column.SharesGranted]), Is.EqualTo(sharesGranted).Within(1e-8));
            Assert.That(decimal.Parse(equityTransactionRow[EquityTransactionsList.Column.EventShares]), Is.EqualTo(expectedSharesReleased).Within(1e-8));

            var transactionPage = EquityTransactionsList.OpenTransactionDetails();
            Assert.That(transactionPage.SharesGrantedAsDecimal, Is.EqualTo(sharesGranted).Within(1e-8));
            Assert.That(transactionPage.VestedReleasedAsDecimal, Is.EqualTo(expectedSharesReleased).Within(1e-8));

            SecurityTransactionsList.Load();
            SecurityTransactionsList.FilterByParticipantAndType(equityHolder.EquityHolderCode, IssueType.RestrictedStock);
            //Assert.That(SecurityTransactionsList.Grid.Count, Is.EqualTo(1));
            //var securityTransactionGridRow = SecurityTransactionsList.Grid.GetData().Rows[0];
            Assert.That(SecurityTransactionsList.Grid.GetColumnOfDecimals(SecurityTransactionsList.Column.SharesIssued).Sum(),
                Is.EqualTo(expectedSharesReleased).Within(1e-8));

            if (SecurityTransactionsList.Grid.Count == 1)
            {
                var securityTransactionPage = SecurityTransactionsList.Open(0);
                Assert.That(securityTransactionPage.SharesIssued, Is.EqualTo(expectedSharesReleased).Within(1e-8));
            }
        }

        [Priority(100)]
        [Test]
        public void VestWithDeferralFractionalShares(
            [Values(AwardType.PSUM)]AwardType awardType,
            [Values(10.987654321, 1.523456789, 1000.5, 1000)]decimal sharesGranted,
            [Values(100, 80, 120)]decimal performanceFactor)
        {
            var awardDate = DateTime.SpecifyKind(DateTime.Today.AddMonths(-2), DateTimeKind.Unspecified);
            var vestingTemplateId = TestData.VestingTemplateId.Cliff;
            var incrementalShares = performanceFactor < 100 ? 0 : 0.01m * (performanceFactor - 100) * sharesGranted;
            var cancelledShares = performanceFactor >= 100 ? 0 : 0.01m * (100 - performanceFactor) * sharesGranted;

            var award = (PerformanceRestrictedAward)AwardFactory.CreateAward(awardType, FixtureEntityBin.EquityHolder.BusinessObject.Id, plan.Id, vestingTemplateId, null, awardDate);
            award.AwardNumber = GetNextName();
            award.SharesGranted = sharesGranted;
            award.MinimumPerformanceFactor = 0;
            award.MaximumPerformanceFactor = 200;
            award.ReleaseDateAfterDeferral = awardDate.AddMonths(1);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            var grantDetailsProfile = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage);

            // Process vest with Deferral and then Deferred Release
            ProcessPerformanceEvents.Load().VestWithDeferralMultiplier(award.AwardNumber, performanceFactor);
            ProcessPerformanceEvents.Load().DeferredRelease(award.AwardNumber);

            grantDetailsProfile.Load();
            //Assert.That(grantDetailsProfile.VestedBalanceAsDecimal, Is.EqualTo(award.SharesGranted - cancelledShares).Within(1e-8), "VestedBalance");
            Assume.That(grantDetailsProfile.VestedBalanceAsDecimal, Is.EqualTo(award.SharesGranted).Within(1e-8),
                "VestedBalance / Bug 43123: Incorrect number of vested and released shares in the award profile after deferred release");
            Assert.That(grantDetailsProfile.VestedDeferredAsDecimal, Is.EqualTo(sharesGranted + incrementalShares - cancelledShares).Within(1e-8), "VestedDeferred");
            Assert.Multiple(() =>
            {
                Assert.That(grantDetailsProfile.SharesGrantedAsDecimal, Is.EqualTo(award.SharesGranted).Within(1e-8), "SharesGranted");
                //Assert.That(grantDetailsProfile.VestedBalanceAsDecimal, Is.EqualTo(award.SharesGranted - cancelledShares).Within(1e-8), "VestedBalance");
                Assert.That(grantDetailsProfile.VestedBalanceAsDecimal, Is.EqualTo(award.SharesGranted).Within(1e-8), "VestedBalance");
                Assert.That(grantDetailsProfile.CancelledSharesAsDecimal, Is.EqualTo(cancelledShares).Within(1e-8), "CancelledShares");
                Assert.That(grantDetailsProfile.VestedDeferredAsDecimal, Is.EqualTo(sharesGranted + incrementalShares - cancelledShares).Within(1e-8), "VestedDeferred");
                Assert.That(grantDetailsProfile.VestedReleasedAsDecimal, Is.Zero, "VestedReleased");
            });

            /*
            var filter = new Dictionary<string, string[]>()
            {
                {GrantsList.Column.ParticipantId, new [] { FixtureEntityBin.EquityHolder.BusinessObject.EquityHolderCode} },
                {GrantsList.Column.GrantNumber, new [] { award.AwardNumber} },
                {GrantsList.Column.Plan, new [] { plan.PlanName} },
            };

            GrantsList.Load();
            GrantsList.Grid.FilterBy(filter, true);
            Assert.That(GrantsList.Grid.Count, Is.EqualTo(1));
            var row = GrantsList.Grid.GetRow(0);
            Assert.That(row[GrantsList.Column.SharesGranted], Is.EqualTo(sharesGranted.ToString("N3")));
            Assert.That(row[GrantsList.Column.SharesVested], Is.EqualTo(sharesGranted.ToString("N3")));
            Assert.That(row[GrantsList.Column.OptionsSharesCancelled], Is.EqualTo(cancelledShares.ToString("N3")));
            */
        }

        [TestCase(AwardType.ISO, 1.25)]
        [TestCase(AwardType.NQSO, 0.25)]
        [TestCase(AwardType.RSA, 9.99)]
        [TestCase(AwardType.RSU, 10.01)]
        [TestCase(AwardType.PSSM, 99.8)]
        [TestCase(AwardType.CPSUB, 100.01)]
        public void GrantCreateWithFractionalSharesGranted(AwardType awardType, decimal sharesGranted)
        {
            var equityHolderCode = FixtureEntityBin.EquityHolder.BusinessObject.EquityHolderCode;

            var grantManager = new GrantManager(Driver, SecuredPage)
            {
                EquityHolderCode = equityHolderCode,
                Plan = FixtureEntityBin.Plan.PlanName,
                SharesGranted = sharesGranted.ToString(),
                VestingTemplate = TestData.VestingTemplateName.OneMonth,
                PerformanceCycle = FixtureEntityBin.PerformanceCycleOneMonth.CycleScheduleName
            };

            var profile = grantManager.Create(awardType).Open();
            Assert.That(profile.ParticipantId, Is.EqualTo(equityHolderCode));
            Assert.That(profile.SharesGrantedAsDecimal, Is.EqualTo(sharesGranted));
        }

        [TestCase(AwardType.ISO, 1.25)]
        [TestCase(AwardType.NQSO, 0.25)]
        [TestCase(AwardType.SSAR, 9.99)]
        [TestCase(AwardType.CSAR, 10.01)]
        public void GrantStockOptionEditFractionalSharesGranted(AwardType awardType, decimal sharesGranted)
        {
            var equityHolderId = FixtureEntityBin.EquityHolder.BusinessObject.Id;

            var award = AwardFactory.CreateAward(awardType, equityHolderId);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, false);
            var grantDetailsProfile = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage);

            grantDetailsProfile.Load();
            grantDetailsProfile.EnterSharesGranted(sharesGranted);
            grantDetailsProfile.Actions.Save();
            Assert.That(grantDetailsProfile.SharesGrantedAsDecimal, Is.EqualTo(sharesGranted));
            grantDetailsProfile.Reload();
            Assert.That(grantDetailsProfile.SharesGrantedAsDecimal, Is.EqualTo(sharesGranted));
        }

        [TestCase(AwardType.RSA)]
        public void ModifyingFractionalSharesSold(AwardType awardType)
        {
            var sharesGranted = StaticRandom.GetDecimal(20, 100);
            var sharesSold = StaticRandom.GetDecimal(10, sharesGranted);

            var equityHolderId = FixtureEntityBin.EquityHolder.BusinessObject.Id;

            var award = (IRestrictedAward)AwardFactory.CreateAward(awardType, equityHolderId, vestingTemplateId: TestData.VestingTemplateId.Cliff, awardDate: DateTime.Today.AddMonths(-2));
            award.AwardNumber = GetNextName();
            award.SharesGranted = sharesGranted;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            award.SetAwardProcessingDefault(TransactionType.FullRSTax, ElectionMethod.SellToCover, AwardPaymentMethod.SellToCover, ShareElectionMethod.HoldRemaining);
            ApiClient.UpdateAward(award);

            ApiClient.ProcessAllRestrictedAwardEvents(TaxEventType.VestWithRelease, award.AwardNumber);

            var grantDetailsProfile = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage).Load();
            var transactionPage = EquityTransactionsList.Load().OpenTransaction(award.AwardNumber, TransactionType.FullRSTax);
            transactionPage.EnterSharesSold(sharesSold);
            transactionPage.Actions.Save();

            transactionPage.Reload();
            Assert.That(transactionPage.SharesSoldAsDecimal, Is.EqualTo(sharesSold).Within(1e-8), "SharesSold");
        }

        [TestCase(AwardType.RSA, ElectionMethod.SellToCover, AwardPaymentMethod.SellToCover, ShareElectionMethod.HoldRemaining)]
        [TestCase(AwardType.RSU, ElectionMethod.SellAll, AwardPaymentMethod.FromSaleProceeds, ShareElectionMethod.SellAll)]
        [TestCase(AwardType.RSA, ElectionMethod.WithholdToCover, AwardPaymentMethod.WithholdToCover, ShareElectionMethod.HoldRemaining)]
        [TestCase(AwardType.PSUM, ElectionMethod.SellAll, AwardPaymentMethod.FromSaleProceeds, ShareElectionMethod.SellAll)]
        [TestCase(AwardType.PSSB, ElectionMethod.WithholdToCover, AwardPaymentMethod.WithholdToCover, ShareElectionMethod.HoldRemaining)]
        public void ReleasePaymentMethodsFractionalShares(AwardType awardType, ElectionMethod electionMethod, AwardPaymentMethod awardPaymentMethod, ShareElectionMethod shareElectionMethod)
        {
            var awardDate = DateTime.Today.AddMonths(-3);
            var sharesGranted = StaticRandom.GetDecimal(200, 500);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.WithAddress(AddressType.Residential, TestData.Country.UnitedStates, TestData.State.California);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = (IRestrictedAward)AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneMonth, TestData.PerformanceCycleId.OneMonthCycle, awardDate);
            award.AwardNumber = GetNextName();
            award.SharesGranted = sharesGranted;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            award.SetAwardProcessingDefault(TransactionType.FullRSTax, electionMethod, awardPaymentMethod, shareElectionMethod);
            ApiClient.UpdateAward(award);

            if (awardType.IsPerformance())
            {
                if (awardType.IsBankingModel())
                {
                    ProcessPerformanceEvents.Load().PerformanceBanking(award.AwardNumber, 100);
                    ProcessPerformanceEvents.Load().VestWithReleaseBanking(award.AwardNumber);
                }
                else
                {
                    ProcessPerformanceEvents.Load().VestWithReleaseMultiplier(award.AwardNumber, 100);
                }
            }
            else
            {
                ProcessRsEventsPage.Load();
                ProcessRsEventsPage.ViewRecords(award.AwardNumber, RsEventTypes.VestWithRelease);
                ProcessRsEventsPage.ProcessAllRecords();
            }

            EquityTransactionsList.Load();
            EquityTransactionsList.FilterByGrantNumber(award.AwardNumber);
            Assert.That(EquityTransactionsList.Grid.Count, Is.EqualTo(1));
            var equityTransactionRow = EquityTransactionsList.Grid.GetRow(0);
            Assert.That(decimal.Parse(equityTransactionRow[EquityTransactionsList.Column.SharesGranted]), Is.EqualTo(sharesGranted).Within(1e-8));
            Assert.That(decimal.Parse(equityTransactionRow[EquityTransactionsList.Column.EventShares]), Is.EqualTo(sharesGranted).Within(1e-8));

            var transactionPage = EquityTransactionsList.OpenTransactionDetails();
            Assert.That(transactionPage.SharesGrantedAsDecimal, Is.EqualTo(sharesGranted).Within(1e-8));
            Assert.That(transactionPage.VestedReleasedAsDecimal, Is.EqualTo(sharesGranted).Within(1e-8));
            var totalTaxes = transactionPage.TotalTaxesDueAsDecimal;
            Assert.That(totalTaxes, Is.Positive);
            if (awardPaymentMethod == AwardPaymentMethod.WithholdToCover)
            {
                if (awardType.IsPerformance())
                    Assert.That(transactionPage.SharesWithheldAsDecimal, Is.EqualTo(Math.Floor(totalTaxes / transactionPage.FmvOnEventDateAsDecimal)).Within(1e-8));
                else
                    Assert.That(transactionPage.SharesWithheldForTaxesAsDecimal, Is.EqualTo(Math.Floor(totalTaxes / transactionPage.FmvOnEventDateAsDecimal)).Within(1e-8));
            }
        }
    }
}
