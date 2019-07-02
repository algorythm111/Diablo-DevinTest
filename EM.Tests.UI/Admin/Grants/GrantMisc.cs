using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions;
using EM.BusinessLogic.Transactions.Enums;
using EM.Entities.Enums;
using EM.Tests.UI.Flows;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Administration.Transactions;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Grants
{
    public class GrantMisc : BaseDiabloTest
    {
        private EquityHolder equityHolder;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);
        }

        [Test]
        [Priority(2)]
        public void GrantPNQChangeOptionExpirationTryExercise_TC16603()
        {
            var awardDate = DateTime.Today.AddMonths(-6);
            var optionExpirationDate = DateTime.Today.AddDays(-1);
            var optionExpirationDate2 = DateTime.Today.AddMonths(6);
            var exerciseStatus = ExerciseStatus.Transacted;
            var awardPaymentMethod = AwardPaymentMethod.FromAccount;
            var taxPaymentMethod = TaxPaymentMethod.FromAccount;
            var exerciseDate = DateTime.Today;

            var award = AwardFactory.CreatePNQ(equityHolder.Id, awardDate: awardDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var model = ApiClient.GetPerformanceAwards(new ProcessPerfAwardFilters()
            {
                PerformanceFactor = 100,
                PerformanceModel = PerformanceAwardType.Banking,
                PerformanceEventType = PerformanceEventType.PerformanceBanking,
                VestBeginDate = DateTime.Today.AddYears(-50),
                VestEndDate = DateTime.Today.AddYears(50),
                GrantTypes = new List<AwardType>() { award.AwardType }
            });
            model.Awards = model.Awards.Where(x => x.AwardNumber == award.AwardNumber).ToList();
            ApiClient.ProcessPerformanceEvents(model, PerformanceAwardType.Banking, PerformanceEventType.PerformanceBanking, 100).CheckSuccess();

            var nqVestingModel = ApiClient.GetPerformanceAwards(new ProcessPerfAwardFilters()
            {
                PerformanceModel = PerformanceAwardType.Banking,
                PerformanceEventType = PerformanceEventType.PerformanceNqVesting,
                VestBeginDate = DateTime.Today.AddYears(-50),
                VestEndDate = DateTime.Today.AddYears(50),
            });
            nqVestingModel.Awards = nqVestingModel.Awards.Where(x => x.AwardNumber == award.AwardNumber).ToList();
            ApiClient.ProcessPerformanceEvents(model, PerformanceAwardType.Banking, PerformanceEventType.PerformanceNqVesting, 0).CheckSuccess();

            var grantDetailsProfile = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage);
            grantDetailsProfile.Load();
            grantDetailsProfile.EnterOptionExpirationDate(optionExpirationDate);
            GrantDetailsActions.Save();
            var exercisePage = GrantDetailsActions.NewOptionExercise();
            exercisePage.EnterExerciseDate(exerciseDate);
            exercisePage.EnterSharesToExercise(award.SharesGranted);
            exercisePage.SelectExerciseMode(exerciseStatus);
            exercisePage.SelectGrantPricePaymentMethod(awardPaymentMethod);
            exercisePage.SelectTaxesDuePaymentMethod(taxPaymentMethod);
            var alert = exercisePage.SaveExerciseExpectingError();
            Assert.That(alert.MessageText, Is.EqualTo("Exercise is not allowed because this grant expired prior to the Exercise Date."));

            grantDetailsProfile.Load();
            grantDetailsProfile.EnterOptionExpirationDate(optionExpirationDate2);
            GrantDetailsActions.Save();
            exercisePage = GrantDetailsActions.NewOptionExercise();
            exercisePage.SaveExercise(exerciseDate, award.SharesGranted, exerciseStatus, awardPaymentMethod, taxPaymentMethod);
        }

        [Priority(4)]
        [TestCase(AwardType.CPSUM)]
        public void GrantListDeleteAward_TC18141(AwardType awardType)
        {
            var award = AwardFactory.CreateAward(awardType, equityHolder.Id);
            award.AwardNumber = GetNextName();
            award = ApiClient.CreateAndGetAward(award, true);

            var filter = new Dictionary<string, string[]>()
            {
                { GrantsList.Column.GrantNumber, new [] { award.AwardNumber } },
                { GrantsList.Column.ParticipantId, new [] { equityHolder.EquityHolderCode } },
            };

            GrantsList.Load();
            GrantsList.Grid.FilterReset(filter);
            var selected = GrantsList.Grid.SelectAllWhereEquals(GrantsList.Column.GrantNumber, award.AwardNumber);
            Assert.That(selected, Is.EqualTo(1));
            GrantsListActions.DeleteSelectedAndConfirm();

            GrantsList.Reload();
            GrantsList.Grid.FilterReset(filter);
            Assert.That(GrantsList.Grid, Has.Count.Zero);
        }

        [Priority(2)]
        [TestCase(22942, AwardType.RSA, "SHARES AWARDED")]
        [TestCase(22942, AwardType.RSP, "SHARES AWARDED")]
        [TestCase(22943, AwardType.RSU, "UNITS AWARDED")]
        [TestCase(22943, AwardType.CRSU, "UNITS AWARDED")]
        public void GrantDetailsCheckSharesGrantedLabel_TC22942(int TC, AwardType awardType, string expectedLabel)
        {
            var award = AwardFactory.CreateAward(awardType, equityHolder.Id);
            award = TestTemporaryEntities.CreateAndGetAward(award);
            var grantDetailsProfile = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage);

            grantDetailsProfile.Load();
            Assume.That(grantDetailsProfile.SharesGrantedLabel, Is.EqualTo(expectedLabel),
                "Bug 22985:UX - Shares Granted in Award Detail needs to be gramatically Correct");
        }

        [Test]
        [Priority(2)]
        public void VestingScheduleUpdatesWhenChangingNumberOfSHareonPendingOption_TC30848()
        {
            var originalSharesGranted = 1000;
            var newSharedGranted = 1100;

            var award = AwardFactory.CreateNQSO(equityHolder.Id);
            award.VestingTemplateId = TestData.VestingTemplateId.FourYear25;
            award.SharesGranted = originalSharesGranted;
            award = TestTemporaryEntities.CreateAndGetAward(award, false);

            var vestingSchedule = new GrantDetailsVestingSchedule(Driver, award.AwardType.GetDescription(), award.Id.ToString(), SecuredPage);
            vestingSchedule.Load();
            var segments = vestingSchedule.GetSegments();
            Assert.That(segments, Has.Exactly(4).Items);
            Assert.That(segments.Select(x => x.SharesAsDecimal), Is.All.EqualTo(originalSharesGranted / 4));

            var profile = GrantDetailsTabBar.OpenProfile();
            Assert.That(profile.GrantStatusAsEnum, Is.EqualTo(GrantStatus.Pending));
            profile.EnterSharesGranted(newSharedGranted);
            GrantDetailsActions.Save();
            var reopenedVestingSchedule = GrantDetailsTabBar.OpenVestingSchedule();
            var reopenedSegments = reopenedVestingSchedule.GetSegments();
            Assert.That(reopenedSegments, Has.Exactly(4).Items);
            Assert.That(reopenedSegments.Select(x => x.SharesAsDecimal), Is.All.EqualTo(newSharedGranted / 4));
        }

        [TestCase(AwardType.RSA)]
        [TestCase(AwardType.RSU)]
        [TestCase(AwardType.ISO)]
        [TestCase(AwardType.NQSO)]
        [Priority(1)]
        public void OutstandingFieldOnAwardDetailPage_TC31853(AwardType awardType)
        {
            var award = TestTemporaryEntities.CreateAndGetAward(AwardFactory.CreateAward(awardType, equityHolder.Id), true);
            var page = new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage);
            page.Load();
            Assert.That(page.OutstandingSharesAsDecimal, Is.EqualTo(award.ShareBalance));
        }

        [Test]
        [Priority(1)]
        public void AddFairValueOverride_TC31871()
        {
            var date = DateTime.Today;
            var trancheDate = date.AddDays(-5);
            var rate = "2";

            var award = TestTemporaryEntities.CreateAndGetAward(AwardFactory.CreateNQSO(equityHolder.Id), true);
            var page = new GrantDetailsOverrides(Driver, award.AwardType, award.Id, SecuredPage);
            page.Load();
            page.EnterFairValueAsOfDate(date);
            page.EnterRiskFreeRate(rate);
            page.EnterTrancheDate(trancheDate);
            page.AddFairValue();
            GrantDetailsActions.SaveAndExit();

            page.Load();
            var grid = page.FairValuesGrid;
            Assert.That(grid.Count, Is.EqualTo(1));
            var row = grid.GetRow(0);
            Assert.That(DiabloHelper.ParseDate(row["As of Date"]), Is.EqualTo(date));
            Assert.That(DiabloHelper.ParseDate(row["Tranche Date"]), Is.EqualTo(trancheDate));
            Assert.That(row["Risk Free Rate"], Is.EqualTo(rate));
        }

        [Test]
        [Priority(1)]
        public void FairValueOverrideTrancheDateShouldNotBeRequired_TC36575()
        {
            var date = DateTime.Today;
            var trancheDate = date.AddDays(-5);
            var rate = StaticRandom.GetInt(100, 1000) / 100m;

            var award = TestTemporaryEntities.CreateAndGetAward(AwardFactory.CreateNQSO(equityHolder.Id), true);
            var page = new GrantDetailsOverrides(Driver, award.AwardType, award.Id, SecuredPage);
            page.Load();
            page.EnterFairValueAsOfDate(date);
            page.EnterRiskFreeRate(rate);
            page.AddFairValue();
            GrantDetailsActions.SaveAndExit();

            page.Load();
            Assert.That(page.FairValuesGrid.Count, Is.EqualTo(1));
            var row = page.FairValuesGrid.GetData().Rows[0];
            Assert.That(row.DateField("As of Date"), Is.EqualTo(date));
            Assert.That(row.DecimalField("Risk Free Rate"), Is.EqualTo(rate));
        }

        [Test]
        [Priority(1)]
        public void MultipleFairValueOverridesOnSameDate_TC37259()
        {
            var date = new DateTime(2017, 8, 15);
            var trancheDate1 = new DateTime(2018, 8, 15);
            var trancheDate2 = new DateTime(2019, 8, 15);
            var fairValue1 = 25;
            var fairValue2 = 32.75m;
            var rate = StaticRandom.GetInt(100, 1000) / 100m;

            var award = AwardFactory.CreateNQSO(equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.FourYear25, date);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var grantOverridesPage = new GrantDetailsOverrides(Driver, award.AwardType, award.Id, SecuredPage).Load();
            grantOverridesPage.AddOptionFairValue(date, trancheDate1, 2, fairValue1);
            grantOverridesPage.AddOptionFairValue(date, trancheDate2, 3, fairValue2);
            GrantDetailsActions.SaveAndExit();

            grantOverridesPage.Load();
            Assert.That(grantOverridesPage.FairValuesGrid.Count, Is.EqualTo(2));
            var gridRows = grantOverridesPage.FairValuesGrid.GetData().AsEnumerable();
            Assert.That(gridRows.Select(r => r.DateField("As of Date")), Is.EquivalentTo(new[] { date, date }));
            Assert.That(gridRows.Select(r => r.DateField("Tranche Date")), Is.EquivalentTo(new[] { trancheDate1, trancheDate2 }));
            Assert.That(gridRows.Select(r => r.DecimalField("Fair Value")), Is.EquivalentTo(new[] { fairValue1, fairValue2 }));
        }

        [Test]
        [Priority(1)]
        public void CalculateVolatilityDynamically_TC32076()
        {
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            //plan.CalculateVolatilityDynamically = true;
            //plan.VolatilityLookbackYears = 5;
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var planAccounting = new PlanDetailsAccounting(Driver, plan.Id, SecuredPage).Load();
            planAccounting.CalculateVolatilityDynamically.Select();
            planAccounting.EnterDynamicVolatilityLookbackYears(5);
            PlanDetailsActions.Save();

            var grant = new GrantManager(Driver, SecuredPage)
            {
                EquityHolderCode = equityHolder.EquityHolderCode,
                Plan = plan.PlanName,
            }.CreateNqso();
            var profile = grant.Open();
            var awardId = profile.Id;
            var awardType = profile.AwardType;
            TestTemporaryEntities.QueueDisposal(c => c.DeleteAward(awardType, awardId).CheckSuccess());
            var overrides = GrantDetailsTabBar.OpenOverrides();
            Assert.That(overrides.FairValuesGrid.Count, Is.EqualTo(1));
        }

        [Test]
        [Priority(1)]
        public void CanUpdateGrantWithNoVestingSchedule_TC32392()
        {
            var award = AwardFactory.CreateNQSO(equityHolder.Id);
            award = TestTemporaryEntities.CreateAndGetAward(award);
            award.VestingScheduleId = 0;
            award.VestingTemplateId = 0;
            award.VestingSchedules = new List<VestingSchedule>();
            ApiClient.UpdateAward(award);

            var profile = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage);
            var vestingTemplateName = TestData.VestingTemplateName.OneYear;

            profile.Load();
            Assert.That(profile.GrantNumber, Is.EqualTo(award.AwardNumber));
            Assume.That(profile.VestingTemplate, Is.EqualTo("-- Custom --"),
                "Bug 32015:UX - Vesting schedule name not updating to show 'custom' sometimes");
            profile.SelectVestingTemplate(vestingTemplateName);
            GrantDetailsActions.Save();
            Assert.That(profile.Load().VestingTemplate, Is.EqualTo(vestingTemplateName));
        }

        [Test]
        [Priority(2)]
        public void TestLinkToExerciseDetails_TC31130()
        {
            var grant = AwardFactory.CreateNQSO(
                equityHolder.Id, TestData.PlanId.OptionPlan,
                TestData.VestingTemplateId.OneMonth, DateTime.Today.AddMonths(-2));
            grant.AwardNumber = GetNextName();
            grant = TestTemporaryEntities.CreateAndGetAward(grant, true);

            var exerciseSubmission = TransactionFactory.CreateExerciseSubmission(grant);
            exerciseSubmission.Id = TestTemporaryEntities.CreateExercise(exerciseSubmission);

            new GrantDetailsProfile(Driver, grant.AwardType, grant.Id, SecuredPage).Reload();
            var grantTransactionsPage = new GrantDetailsTabBar(Driver).OpenTransactions();
            grantTransactionsPage.ExercisesGrid.ClickRow(0);
            var transactionDetailsPage = new TransactionDetails(Driver).Load();

            Assert.That(transactionDetailsPage.ParticipantId, Is.EqualTo(grant.EquityHolder.EquityHolderCode));
            Assert.That(transactionDetailsPage.GrantNumber, Is.EqualTo(grant.AwardNumber));
            Assert.That(transactionDetailsPage.ExerciseDateAsDateTime, Is.EqualTo(exerciseSubmission.ExerciseDate));
        }

        [TestCase(false)]
        [TestCase(true)]
        [Priority(2)]
        public void EarlyExercisableInGrantList_TC31286(bool allowEarlyExercise)
        {
            var grant = AwardFactory.CreateNQSO(equityHolder.Id);
            grant.AwardNumber = GetNextName();
            grant = TestTemporaryEntities.CreateAndGetAward(grant);

            var grantProfilePage = new GrantDetailsProfile(Driver, grant.AwardType, grant.Id, SecuredPage).Reload();
            grantProfilePage.AllowEarlyExercise.SetSelect(allowEarlyExercise);
            var grantListPage = grantProfilePage.Actions.SaveAndExit();

            grantListPage.Grid.CustomizeColumns().MakeColumnsSelected(GrantsList.Column.AllowEarlyExercise).Ok();
            grantListPage.FilterReset().FilterByGrantNumber(grant.AwardNumber);
            Assert.That(grantListPage.Grid.Count, Is.EqualTo(1));
            grantListPage.Grid.ScrollToColumn(GrantsList.Column.AllowEarlyExercise);
            var allowEarlyExerciseInGrid = grantListPage.Grid.GetData().AsEnumerable().Single().BooleanField(GrantsList.Column.AllowEarlyExercise);
            Assert.That(allowEarlyExerciseInGrid, Is.EqualTo(allowEarlyExercise));

            grantListPage.SelectFirst();
            var exportedRows = grantListPage.Actions.ExportSelected();
            var allowEarlyExerciseInCsv = exportedRows.AsEnumerable().Single().BooleanField(GrantsList.Column.AllowEarlyExercise);
            Assert.That(allowEarlyExerciseInCsv, Is.EqualTo(allowEarlyExercise));
        }

        [TestCase(false)]
        [TestCase(true)]
        [Priority(2)]
        public void RequiresApprovalInGrantList_TC31286(bool requiresApproval)
        {
            var grant = AwardFactory.CreateNQSO(equityHolder.Id);
            grant.AwardNumber = GetNextName();
            grant = TestTemporaryEntities.CreateAndGetAward(grant);

            var grantProfilePage = new GrantDetailsProfile(Driver, grant.AwardType, grant.Id, SecuredPage).Reload();
            grantProfilePage.RequireExerciseApproval.SetSelect(requiresApproval);
            var grantListPage = grantProfilePage.Actions.SaveAndExit();

            grantListPage.Grid.CustomizeColumns().MakeColumnsSelected(GrantsList.Column.RequireExerciseApproval).Ok();
            grantListPage.FilterReset().FilterByGrantNumber(grant.AwardNumber);
            Assert.That(grantListPage.Grid.Count, Is.EqualTo(1));
            grantListPage.Grid.ScrollToColumn(GrantsList.Column.RequireExerciseApproval);
            var requiresApprovalInGrid = grantListPage.Grid.GetData().AsEnumerable().Single().BooleanField(GrantsList.Column.RequireExerciseApproval);
            Assert.That(requiresApprovalInGrid, Is.EqualTo(requiresApproval));

            grantListPage.SelectFirst();
            var exportedRows = grantListPage.Actions.ExportSelected();
            var requiresApprovalInCsv = exportedRows.AsEnumerable().Single().BooleanField(GrantsList.Column.RequireExerciseApproval);
            Assert.That(requiresApprovalInCsv, Is.EqualTo(requiresApproval));
        }

        [Test]
        [Priority(1)]
        [Category(TestCategory.NonTdaPortal)]
        public void ChangingVestingScheduleAfterAcceptanceShouldNotChangeAcceptanceDocument_TC27567()
        {
            const string fileName = "Test Acceptance Document.htm";
            const string contentType = "text/html";
            var grantPackageCode = GetNextName();
            var awardDate = DateTime.Today.AddMonths(-5);
            var portalPassword = "Password11";

            var lookupId = TestTemporaryEntities.CreateLookup(LookupCategory.GrantPackageCode, grantPackageCode, grantPackageCode);

            var document = DocumentFactory.CreateGrantPackageDocument(GetNextName(), (int)DocumentCategory.Miscellaneous, lookupId);
            document.MergeTypeDocument = true;
            var filePath = EnvironmentManager.Instance.GetInputFile(fileName);
            document.Id = TestTemporaryEntities.CreateDocument(document, filePath, contentType);

            var grant = AwardFactory.CreateNQSO(equityHolder.Id, vestingTemplateId: TestData.VestingTemplateId.OneMonth, awardDate: awardDate);
            grant.AwardNumber = GetNextName();
            grant.GrantPackageCode = grantPackageCode;
            grant.GrantActionSetup = GrantActionSetup.AcceptanceRequested;
            grant = TestTemporaryEntities.CreateAndGetAward(grant, true);
            ApiClient.UpdateGrantActionStatusForOption(grant.Id, GrantActionStatus.Accepted, SpecialInstructions.None);

            var grantProfilePage = new GrantDetailsProfile(Driver, grant.AwardType, grant.Id, SecuredPage).Reload();
            var grantPackageModal = grantProfilePage.Actions.ViewGrantPackage();
            Assert.That(grantPackageModal.GrantNumber, Is.EqualTo(grant.AwardNumber));
            Assert.That(grantPackageModal.DocumentName, Is.EqualTo(document.DocumentName));
            Assert.That(grantPackageModal.GrantActionStatusAsEnum, Is.EqualTo(GrantActionStatus.Accepted));
            grantPackageModal.Exit();

            var account = ApiClient.GetUserAccountDetails(equityHolder.EquityHolderCode);
            ApiClient.ChangeUserPassword(account.LoginId, account.Password, portalPassword).CheckSuccess();
            var portal = new PortalTest(Driver2, account.LoginId, portalPassword, account.EquityHolderCode);
            var grantDetails = portal.Portfolio.Load().GetGrant(grant.AwardNumber).OpenDetails();
            string vestingDate1;
            using (var documentPage = grantDetails.OpenDocument(0))
            {
                vestingDate1 = documentPage.GetElementText("ALLVESTSEGS");
            }

            var vestingSchedulePage = grantProfilePage.TabBar.OpenVestingSchedule();
            var modifyVestingScheduleModal = vestingSchedulePage.MaintenanceActions.ModifyVestingSchedule();
            modifyVestingScheduleModal.Segments.Single().EnterVestDate(awardDate.AddDays(5));
            modifyVestingScheduleModal.Save();

            grantDetails.Reload();
            string vestingDate2;
            using (var documentPage = grantDetails.OpenDocument(0))
            {
                vestingDate2 = documentPage.GetElementText("ALLVESTSEGS");
            }

            Assume.That(vestingDate2, Is.EqualTo(vestingDate1), "Bug 26063: UX - IS3839 Online Grant agreement merge tags changing after document has been accepted");
        }

        [Test]
        [Priority(2)]
        public void ChangingGrantDateAfterAcceptanceShouldNotChangeAcceptanceDocument_TC29277()
        {
            const string fileName = "Test Acceptance Document.htm";
            const string contentType = "text/html";
            var grantPackageCode = GetNextName();
            var awardDate = DateTime.Today.AddMonths(-5);

            var lookupId = TestTemporaryEntities.CreateLookup(LookupCategory.GrantPackageCode, grantPackageCode, grantPackageCode);

            var document = DocumentFactory.CreateGrantPackageDocument(GetNextName(), (int)DocumentCategory.Miscellaneous, lookupId);
            document.MergeTypeDocument = true;
            var filePath = EnvironmentManager.Instance.GetInputFile(fileName);
            document.Id = TestTemporaryEntities.CreateDocument(document, filePath, contentType);

            var grant = AwardFactory.CreateNQSO(equityHolder.Id, vestingTemplateId: TestData.VestingTemplateId.OneMonth, awardDate: awardDate);
            grant.AwardNumber = GetNextName();
            grant.GrantPackageCode = grantPackageCode;
            grant.GrantActionSetup = GrantActionSetup.AcceptanceRequested;
            grant = TestTemporaryEntities.CreateAndGetAward(grant, true);

            var grantProfilePage = new GrantDetailsProfile(Driver, grant.AwardType, grant.Id, SecuredPage).Reload();
            var grantPackageModal = grantProfilePage.Actions.ViewGrantPackage();
            grantPackageModal.AcceptForParticipant();
            grantPackageModal.Exit();

            grantProfilePage.EnterGrantDate(awardDate.AddDays(15));
            grantProfilePage.Actions.Save();

            var downloadedDocument = ApiClient.GetOgcDocument(document.Id, grant.AwardType, grant.Id, true);
            var downloadedDocumentText = Encoding.UTF8.GetString(downloadedDocument);

            var dateInDocument = DiabloHelper.ParseDate(new Regex(@"<span id='GRANTDATE'> *(\d+/\d+/\d+) *</span>").Match(downloadedDocumentText).Groups[1].Value);
            Assume.That(dateInDocument, Is.EqualTo(awardDate), "Bug 26063: UX - IS3839 Online Grant agreement merge tags changing after document has been accepted");
        }
    }
}
