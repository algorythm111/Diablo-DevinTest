using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Helpers;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Reports.Enums;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Flows;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Reports.ReportLaunch;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Extensions;
using EM.Tests.Core.Factory;
using static EM.Tests.UI.Model.Diablo.Administration.Grants.ProcessRsEventsPage;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Grants
{
    public class EditAward : BaseDiabloTest
    {
        private EquityHolder equityHolder;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);
        }

        [Priority(1)]
        [TestCase(AwardType.CPSUB)]
        [TestCase(AwardType.CPSUM)]
        [TestCase(AwardType.CRSU)]
        public void GrantEditTaxPaymentMethod_TC31068(AwardType awardType)
        {
            var transactionType = awardType == AwardType.CRSU ? TransactionType.CRSUPayout : TransactionType.CPSUPayout;

            var taxPaymentMethods = new[]
            {
                TaxPaymentMethod.CashCheck,
                TaxPaymentMethod.Loan,
                TaxPaymentMethod.FromAccount,
                TaxPaymentMethod.PayrollWithholding,
            };

            var securityId = TestData.SecurityId.OptionShares;
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, securityId);
            plan.Id = TestTemporaryEntities.CreatePlan(plan);
            var planDetailsTransactions = new PlanDetailsTransactions(Driver, plan.Id, SecuredPage);

            planDetailsTransactions.Load();
            var taxPaymentConfig = planDetailsTransactions.TaxPaymentConfigs.Single(x => x.Label == awardType.StripPerformanceAwardType().GetDescription());
            taxPaymentConfig.ParticipantCanChooseTaxPayment.Select();
            taxPaymentConfig.CashCheck.Select();
            taxPaymentConfig.Loan.Select();
            taxPaymentConfig.FromAccount.Select();
            taxPaymentConfig.PayrollWithholding.Select();
            PlanDetailsActions.Save();

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award);

            var grantDetailsProfile = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage);
            grantDetailsProfile.Load();

            foreach (var taxPaymentMethod in taxPaymentMethods)
            {
                grantDetailsProfile.GetTaxEvent(transactionType).SelectTaxPaymentMethod(taxPaymentMethod);
                GrantDetailsActions.Save();
                grantDetailsProfile.Reload();
                Assert.That(grantDetailsProfile.GetTaxEvent(transactionType).SelectedTaxPaymentMethodAsEnum, Is.EqualTo(taxPaymentMethod));
            }
        }

        [Priority(3)]
        [TestCase(16443, AwardType.ISO)]
        [TestCase(16463, AwardType.NQSO)]
        [TestCase(16499, AwardType.SSAR)]
        [TestCase(16481, AwardType.CSAR)]
        [TestCase(16647, AwardType.PNQ)]
        [TestCase(16553, AwardType.RSU)]
        [TestCase(16517, AwardType.RSA)]
        [TestCase(16535, AwardType.RSP)]
        [TestCase(16571, AwardType.CRSU)]
        [TestCase(16629, AwardType.CPSUM)]
        [TestCase(16629, AwardType.CPSUB)]
        [TestCase(16589, AwardType.PSSM)]
        [TestCase(16589, AwardType.PSSB)]
        [TestCase(16609, AwardType.PSUM)]
        [TestCase(16609, AwardType.PSUB)]
        public void GrantEditDetails(int tc, AwardType awardType)
        {
            // Original values of the award profile fields.
            string oldAwardNumber = GetNextName();
            DateTime oldGrantDate = DateTime.Today;
            DateTime oldVestingStartDate = DateTime.Today;
            DateTime oldAccountingCreateDate = DateTime.Today;
            DateTime oldRetirementEligibilityDate = DateTime.Today;
            EmployeeAwardAccountingMethod oldEmployeeAwardAccountingMethod = EmployeeAwardAccountingMethod.Fixed;
            ExpenseStartType oldExpenseStartType = ExpenseStartType.GrantDate;
            AwardSuspensionType oldAwardSuspensionType = AwardSuspensionType.Other;
            DateTime oldSuspenseEffectiveDate = DateTime.Today.AddYears(1);
            DateTime oldSuspenseReleaseDate = DateTime.Today.AddYears(1);
            string oldAwardComment = StaticRandom.GetString();
            List<string> oldAwardLabels = new List<string> { TestData.GrantLabel.HceLabel };
            int oldGrantPrice = StaticRandom.GetInt(10, 100);
            int oldMarketPriceAtAward = StaticRandom.GetInt(10, 100);
            PerformanceTreatmentType oldPerformanceTreatmentType = PerformanceTreatmentType.Market;
            string oldPerformanceSchedule = TestData.PerformanceCycleName.PerformanceVest2;

            string vestingSchedule = TestData.VestingTemplateName.Cliff5Years;
            int vestingScheduleId = ApiClient.GetVestingTemplates().First(v => v.ScheduleName == vestingSchedule).Id;

            // New values of the award profile fields.
            string newAwardNumber = StaticRandom.GetString();
            DateTime newGrantDate = oldGrantDate.AddDays(-7);
            DateTime newVestingStartDate = oldVestingStartDate.AddDays(-7);
            DateTime newAccountingCreateDate = oldAccountingCreateDate.AddDays(-7);
            DateTime newRetirementEligibilityDate = oldRetirementEligibilityDate.AddDays(-7);
            string newEmployeeAwardAccountingMethod = EmployeeAwardAccountingMethod.Variable.GetDescription();
            string newExpenseStartType = ExpenseStartType.VestingStartDate.GetDescription();
            string newAwardSuspensionType = AwardSuspensionType.Termination.GetDescription();
            DateTime newSuspenseEffectiveDate = oldSuspenseEffectiveDate.AddDays(-7);
            DateTime newSuspenseReleaseDate = oldSuspenseReleaseDate.AddDays(-7);
            string newAwardComment = StaticRandom.GetString();
            List<string> newAwardLabels = new List<string> { TestData.GrantLabel.RankAndFileLabel };
            int newGrantPrice = oldGrantPrice + 25;
            decimal newMarketPriceAtAward = oldMarketPriceAtAward + 25;
            string newPerformanceTreatmentType = PerformanceTreatmentType.Performance.GetDescription();
            string newPerformanceSchedule = TestData.PerformanceCycleName.Quarterly;

            // Create the award.
            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, TestData.PlanId.OptionPlan, vestingScheduleId);
            award.AwardNumber = oldAwardNumber;
            award.GrantDate = oldGrantDate;
            award.VestingStartDate = oldVestingStartDate;
            award.AccountingCreateDate = oldAccountingCreateDate;
            award.RetirementEligibilityDate = oldRetirementEligibilityDate;
            award.EmployeeAwardAccountingMethod = oldEmployeeAwardAccountingMethod;
            award.ExpenseStartType = oldExpenseStartType;
            award.AwardSuspensionType = oldAwardSuspensionType;
            award.SuspenseEffectiveDate = oldSuspenseEffectiveDate;
            award.SuspenseReleaseDate = oldSuspenseReleaseDate;
            award.AwardComment = oldAwardComment;
            award.AwardLabels = oldAwardLabels;
            if (award is IStockOption)
            {
                ((IStockOption)award).GrantPrice = oldGrantPrice;
            }
            else if (award is IRestrictedAward)
            {
                ((IRestrictedAward)award).MarketPriceAtAward = oldMarketPriceAtAward;
            }
            if (award is IPerformanceAward)
            {
                ((IPerformanceAward)award).PerformanceTreatmentType = oldPerformanceTreatmentType;
                if (awardType.IsBankingModel())
                {
                    ((IPerformanceAward)award).PerformanceScheduleId = ApiClient.GetPerformanceCycleParameters()
                        .First(p => p.CycleScheduleName == oldPerformanceSchedule).Id;
                    ((IPerformanceAward)award).PerformanceSchedule = oldPerformanceSchedule;
                }
            }
            award = TestTemporaryEntities.CreateAndGetAward(award);

            // Verify the values before modification.
            var page = new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage).Load();
            Assert.That(page.GrantNumber, Is.EqualTo(award.AwardNumber));
            Assert.That(page.GrantDateAsDateTime, Is.EqualTo(award.GrantDate));
            //Assert.AreEqual(vestingSchedule, page.VestingTemplate);
            Assert.That(page.VestingStartDateAsDateTime, Is.EqualTo(award.VestingStartDate));
            Assert.That(DiabloHelper.ParseDate(page.AccountingCreateDate), Is.EqualTo(award.AccountingCreateDate));
            Assert.That(DiabloHelper.ParseDate(page.RetirementEligibilityDate), Is.EqualTo(award.RetirementEligibilityDate));
            Assert.That(page.AccountingMethod, Is.EqualTo(award.EmployeeAwardAccountingMethod.GetDescription()));
            Assert.That(page.AmortizeExpenseFrom, Is.EqualTo(award.ExpenseStartType.GetDescription()));
            if (!awardType.IsOptionGrant())
            {
                Assert.That(page.SuspendVestProcessing, Is.EqualTo(award.AwardSuspensionType.GetDescription()));
                Assert.That(DiabloHelper.ParseDate(page.SuspenseEffectiveDate), Is.EqualTo(award.SuspenseEffectiveDate));
                Assert.That(DiabloHelper.ParseDate(page.SuspenseReleaseDate), Is.EqualTo(award.SuspenseReleaseDate));
            }
            Assert.That(page.GrantComment, Is.EqualTo(award.AwardComment));
            Assert.That(page.AwardLabels, Is.EqualTo(award.AwardLabels));
            if (award is IStockOption)
            {
                Assert.That(page.GrantPriceAsDecimal, Is.EqualTo(((IStockOption)award).GrantPrice));
            }
            else if (award is IRestrictedAward)
            {
                Assert.That(page.MarketPriceAtGrantAsDecimal, Is.EqualTo(((IRestrictedAward)award).MarketPriceAtAward));
            }
            if (award is IPerformanceAward)
            {
                Assert.That(page.PerformanceType, Is.EqualTo(((IPerformanceAward)award).PerformanceTreatmentType.GetDescription()));
                if (awardType.IsBankingModel())
                {
                    Assert.That(page.PerformanceCycle, Is.EqualTo(((IPerformanceAward)award).PerformanceSchedule));
                }
            }

            // Modify the fields on the page.
            page.EnterGrantNumber(newAwardNumber);
            page.EnterGrantDate(newGrantDate);
            //page.SelectVestingTemplate(newVestingSchedule);
            page.EnterVestingStartDate(newVestingStartDate);
            page.EnterAccountingCreateDate(newAccountingCreateDate);
            page.EnterRetirementEligibilityDate(DiabloHelper.Date(newRetirementEligibilityDate));
            page.SelectAccountingMethod(newEmployeeAwardAccountingMethod);
            page.SelectAmortizeExpenseFrom(newExpenseStartType);
            if (!awardType.IsOptionGrant())
            {
                page.SelectSuspendVestProcessing(newAwardSuspensionType);
                page.EnterSuspenseEffectiveDate(DiabloHelper.Date(newSuspenseEffectiveDate));
                page.EnterSuspenseReleaseDate(DiabloHelper.Date(newSuspenseReleaseDate));
            }
            page.EnterGrantComment(newAwardComment);
            page.SetAwardLabels(newAwardLabels.ToArray());
            if (award is IStockOption)
            {
                page.EnterGrantPrice(newGrantPrice.ToString());
            }
            else if (award is IRestrictedAward)
            {
                page.EnterMarketPrice(newMarketPriceAtAward);
            }
            if (award is IPerformanceAward)
            {
                page.SelectPerformanceType(newPerformanceTreatmentType);
                if (awardType.IsBankingModel())
                {
                    page.SelectPerformanceCycle(newPerformanceSchedule);
                }
            }

            page.Actions.Save();
            page.Reload();

            // Verify the values after modification.
            Assert.That(page.GrantNumber, Is.EqualTo(newAwardNumber));
            Assert.That(page.GrantDateAsDateTime, Is.EqualTo(newGrantDate));
            //Assert.AreEqual(newVestingSchedule, page.VestingTemplate);
            Assert.That(page.VestingStartDateAsDateTime, Is.EqualTo(newVestingStartDate));
            Assert.That(DiabloHelper.ParseDate(page.AccountingCreateDate), Is.EqualTo(newAccountingCreateDate));
            Assert.That(DiabloHelper.ParseDate(page.RetirementEligibilityDate), Is.EqualTo(newRetirementEligibilityDate));
            Assert.That(page.AccountingMethod, Is.EqualTo(newEmployeeAwardAccountingMethod));
            Assert.That(page.AmortizeExpenseFrom, Is.EqualTo(newExpenseStartType));
            if (!awardType.IsOptionGrant())
            {
                Assert.That(page.SuspendVestProcessing, Is.EqualTo(newAwardSuspensionType));
                Assert.That(DiabloHelper.ParseDate(page.SuspenseEffectiveDate), Is.EqualTo(newSuspenseEffectiveDate));
                Assert.That(DiabloHelper.ParseDate(page.SuspenseReleaseDate), Is.EqualTo(newSuspenseReleaseDate));
            }
            Assert.That(page.GrantComment, Is.EqualTo(newAwardComment));
            Assert.That(page.AwardLabels, Is.EqualTo(newAwardLabels));
            if (award is IStockOption)
            {
                page.EnterGrantPrice(newGrantPrice.ToString());
            }
            else if (award is IRestrictedAward)
            {
                Assert.That(page.MarketPriceAtGrantAsDecimal, Is.EqualTo(newMarketPriceAtAward));
            }
            if (award is IPerformanceAward)
            {
                Assert.That(page.PerformanceType, Is.EqualTo(newPerformanceTreatmentType));
                if (awardType.IsBankingModel())
                {
                    Assert.That(page.PerformanceCycle, Is.EqualTo(newPerformanceSchedule));
                }
            }
        }

        [Test]
        [Priority(2)]
        public void CantChangeVestingTemplateAfterRelease_TC22970()
        {
            // Create the award
            var award = AwardFactory.CreateRSA(equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.FourYear25, DateTime.Today.AddMonths(-18));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Release some shares
            ProcessRsEventsPage.Reload();
            ProcessRsEventsPage.ViewRecords(award.AwardNumber, RsEventTypes.VestWithRelease);
            ProcessRsEventsPage.Grid.SelectRow(0);
            ProcessRsEventsPage.Actions.ProcessSelectedAndConfirm();

            // Open the award profile and check that the Vesting Template field is disabled
            var grantDetailsProfile = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage).Reload();
            Assert.That(grantDetailsProfile.VestingTemplateEnabled, Is.False);
        }

        [Test]
        [Priority(2)]
        public void SavingGrantDoesntChangeMarketPriceAtGrant_TC30314()
        {
            var awardDate = new DateTime(2017, 12, 1);
            var marketPriceAtGrant = 68;

            // Create a security with a price at the grant date
            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.AddMarketPrices(awardDate.AddDays(15), 30, marketPriceAtGrant);
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.PlanName = GetNextName();
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create a grant and activate it
            var grantManager = new GrantManager(Driver, SecuredPage)
            {
                EquityHolderCode = equityHolder.EquityHolderCode,
                Plan = plan.PlanName,
                VestingTemplate = TestData.VestingTemplateName.Cliff,
                GrantDate = DiabloHelper.Date(awardDate)
            }.CreateNqso();
            grantManager.Activate();

            // Check the market price in the Fair Value report
            var report = ReportsManager.Load(ReportsEnum.OptionGrantsFairValuebyAwardType);
            report.SelectReportType(ReportResponseFormat.Csv);
            report.SelectPeriod(PeriodType.ExactDates);
            report.SelectPlan(plan.PlanName);
            using (var reportData = DiabloHelper.CsvToDataTable(report.Actions.RunStandardExpectingDownload()))
            {
                var row = reportData.AsEnumerable().Single();
                var marketPriceInReport = decimal.Parse((string)row["MARKETPRICE"]);
                Assert.That(marketPriceInReport, Is.EqualTo(marketPriceAtGrant));
            }

            // Open the grant details page and save it
            var detailsPage = grantManager.Open();
            Assert.That(detailsPage.MarketPriceAtGrantAsDecimal, Is.EqualTo(marketPriceAtGrant));
            detailsPage.EnterGrantNumber(GetNextName());
            detailsPage.Actions.SaveAndExit();

            // Check that the market price in the Fair Value report hasn't changed
            report = ReportsManager.Load(ReportsEnum.OptionGrantsFairValuebyAwardType);
            report.SelectReportType(ReportResponseFormat.Csv);
            report.SelectPeriod(PeriodType.ExactDates);
            report.SelectPlan(plan.PlanName);
            using (var reportData = DiabloHelper.CsvToDataTable(report.Actions.RunStandardExpectingDownload()))
            {
                var row = reportData.AsEnumerable().Single();
                var marketPriceInReport = decimal.Parse((string)row["MARKETPRICE"]);
                Assert.That(marketPriceInReport, Is.EqualTo(marketPriceAtGrant));
            }
        }

        [TestCase(AwardType.PSSM)]
        [TestCase(AwardType.PSSB)]
        [TestCase(AwardType.PSUM)]
        [TestCase(AwardType.PSUB)]
        public void UpdatingMinMaxPerformanceFactors_TC31071(AwardType awardType)
        {
            var minPerformanceFactor = 10;
            var maxPerformanceFactor = 200;

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.OneMonth, TestData.PerformanceCycleId.OneMonthCycle, DateTime.Today);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            var performancePage = new GrantDetailsPerformance(Driver, award.AwardType, award.Id, SecuredPage);

            performancePage.Load();
            Assert.That(performancePage.MinPerfFactor, Is.Empty);
            Assert.That(performancePage.MaxPerfFactor, Is.Empty);

            performancePage.EnterMinPerfFactor(minPerformanceFactor);
            performancePage.EnterMaxPerfFactor(maxPerformanceFactor);
            GrantDetailsActions.Save();
            performancePage.Reload();

            Assert.That(performancePage.MetricSegments.GetColumn("Min. Perf. Factor"), Is.EquivalentTo(new[] { minPerformanceFactor.ToString() }));
            Assert.That(performancePage.MetricSegments.GetColumn("Max. Perf. Factor"), Is.EquivalentTo(new[] { maxPerformanceFactor.ToString() }));
        }

        [Test]
        [Priority(2)]
        public void ChangingVestingScheduleDoesntConvertPSUMToPSUB_TC34354()
        {
            var awardNumber = GetNextName();

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.AsOfDate = new DateTime(2015, 12, 1);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award and activate it
            var grantManager = new GrantManager(Driver, SecuredPage)
            {
                EquityHolderCode = equityHolder.EquityHolderCode,
                GrantDate = DiabloHelper.Date(new DateTime(2016, 8, 1)),
                SharesGranted = "1000",
                VestingTemplate = TestData.VestingTemplateName.FourYear25
            }.CreatePsum();
            grantManager.ActivateAndOpen().EnterGrantNumber(awardNumber).Actions.Save();

            // Check the award type on the list page
            var listPage = grantManager.FilterGrant();
            var row = listPage.Grid.GetData().Rows[0];
            Assert.That(row.StringField(GrantsList.Column.GrantNumber), Is.EqualTo(awardNumber));
            Assert.That(row.EnumField<AwardType>(GrantsList.Column.GrantType), Is.EqualTo(AwardType.PSUM));

            // Modify vesting schedule
            var vestingSchedulePage = listPage.Open(0).TabBar.OpenVestingSchedule();
            var vestingScheduleModal = vestingSchedulePage.MaintenanceActions.ModifyVestingSchedule();
            vestingScheduleModal.Segments[0].EnterShares(50);
            vestingScheduleModal.Segments[0].EnterVestDate(new DateTime(2017, 7, 1));
            vestingScheduleModal.Segments[1].EnterShares(30);
            vestingScheduleModal.Segments[1].EnterVestDate(new DateTime(2018, 8, 15));
            vestingScheduleModal.Segments[2].EnterShares(320);
            vestingScheduleModal.Segments[2].EnterVestDate(new DateTime(2019, 8, 1));
            vestingScheduleModal.Segments[3].EnterVestDate(new DateTime(2020, 8, 31));
            vestingScheduleModal.Save();

            // Open profile and check the award type
            var profilePage = GrantDetailsTabBar.OpenProfile();
            Assert.That(profilePage.AwardType, Is.EqualTo(AwardType.PSUM));

            // Change vesting start date and check the award type again
            profilePage.EnterVestingStartDate(new DateTime(2016, 10, 10));
            profilePage.Actions.Save();
            profilePage.Reload();
            Assert.That(profilePage.AwardType, Is.EqualTo(AwardType.PSUM));
        }

        [TestCase(15794, AwardType.ISO, false)]
        [TestCase(15794, AwardType.PSSM, false)]
        [TestCase(15794, AwardType.RSU, false)]
        [TestCase(15795, AwardType.ISO, true)]
        [TestCase(15795, AwardType.PSSM, true)]
        [TestCase(15795, AwardType.RSU, true)]
        [Priority(2)]
        public void ChangingVestingStartDateShouldOnlyUpdateNamedVestingSchedule(int tc, AwardType awardType, bool isCustomSchedule)
        {
            var awardNumber = GetNextName();
            var awardDate = new DateTime(2015, 8, 12);
            var vestingStartDate = new DateTime(2015, 9, 7);
            var newVestingStartDate = new DateTime(2017, 2, 3);

            var grantManager = new GrantManager(Driver, SecuredPage)
            {
                EquityHolderCode = equityHolder.EquityHolderCode,
                GrantDate = DiabloHelper.Date(awardDate),
                VestingStartDate = DiabloHelper.Date(vestingStartDate),
                VestingTemplate = TestData.VestingTemplateName.FourYear25
            }.Create(awardType);
            grantManager.ActivateAndOpen().EnterGrantNumber(awardNumber).Actions.Save();

            var vestingSchedulePage = GrantDetailsTabBar.OpenVestingSchedule();
            var vestingScheduleModal = vestingSchedulePage.MaintenanceActions.ModifyVestingSchedule();
            var vestingDates = vestingScheduleModal.Segments.Select(s => s.VestDateAsDateTime).ToArray();
            Assert.That(vestingDates, Is.EqualTo(new[] { vestingStartDate.AddYears(1), vestingStartDate.AddYears(2), vestingStartDate.AddYears(3), vestingStartDate.AddYears(4) }));
            if (isCustomSchedule)
            {
                vestingDates[3] = vestingDates[3].AddMonths(2);
                vestingScheduleModal.Segments[3].EnterVestDate(vestingDates[3]);
                vestingScheduleModal.Save();
            }
            else
            {
                vestingScheduleModal.Exit();
            }

            var awardProfile = GrantDetailsTabBar.OpenProfile();
            awardProfile.EnterVestingStartDate(newVestingStartDate);
            awardProfile.Actions.Save();

            vestingSchedulePage = GrantDetailsTabBar.OpenVestingSchedule();
            vestingScheduleModal = vestingSchedulePage.MaintenanceActions.ModifyVestingSchedule();
            var newVestingDates = vestingScheduleModal.Segments.Select(s => s.VestDateAsDateTime);
            if (isCustomSchedule)
            {
                Assert.That(newVestingDates, Is.EqualTo(vestingDates));
            }
            else
            {
                Assert.That(newVestingDates, Is.EqualTo(new[] { newVestingStartDate.AddYears(1), newVestingStartDate.AddYears(2), newVestingStartDate.AddYears(3), newVestingStartDate.AddYears(4) }));
            }
            vestingScheduleModal.Exit();
        }

        [TestCase(AwardType.NQSO)]
        [TestCase(AwardType.SSAR)]
        [Priority(2)]
        public void ChangingVestingStartDateShouldChangeExpense_TC15795(AwardType awardType)
        {
            var awardNumber = GetNextName();
            var awardDate = new DateTime(2015, 8, 12);
            var vestingStartDate = new DateTime(2015, 9, 7);
            var newVestingStartDate = new DateTime(2015, 10, 3);
            var expenseReportDate = newVestingStartDate.AddDays(-1);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.PlanName = GetNextName();
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var award = (IStockOption)AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.FourYear25, null, awardDate);
            award.AwardNumber = awardNumber;
            award.GrantPrice = 2;
            award.VestingStartDate = vestingStartDate;
            award.ExpenseStartType = ExpenseStartType.VestingStartDate;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var vestingSchedulePage = new GrantDetailsVestingSchedule(Driver, awardType, award.Id, SecuredPage).Load();
            var vestingScheduleModal = vestingSchedulePage.MaintenanceActions.ModifyVestingSchedule();
            var vestingDates = vestingScheduleModal.Segments.Select(s => s.VestDateAsDateTime).ToArray();
            Assert.That(vestingDates, Is.EqualTo(new[] { vestingStartDate.AddYears(1), vestingStartDate.AddYears(2), vestingStartDate.AddYears(3), vestingStartDate.AddYears(4) }));
            vestingDates[3] = vestingDates[3].AddMonths(2);
            vestingScheduleModal.Segments[3].EnterVestDate(vestingDates[3]);
            vestingScheduleModal.Save();

            var reportLaunchPage = ReportsManager.Load(ReportsEnum.OptionAwardsExpenseAccrualbyPlan);
            reportLaunchPage.SelectPeriod(PeriodType.ExactDates);
            reportLaunchPage.EnterReportToDate(expenseReportDate);
            reportLaunchPage.SelectPlan(plan.PlanName);
            reportLaunchPage.SelectReportType(ReportResponseFormat.Csv);
            var report = DiabloHelper.CsvToDataTable(reportLaunchPage.Actions.RunStandardExpectingDownload());
            var rows = report.AsEnumerable().Where(r => (string)r["GRANTNUMBER"] == awardNumber).ToList();
            Assert.That(rows, Has.Exactly(1).Items);
            Assert.That(rows.Single().DecimalField("CURRENTEXPENSE"), Is.Positive);

            var awardProfile = new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage).Load();
            awardProfile.EnterVestingStartDate(newVestingStartDate);
            awardProfile.Actions.Save();

            reportLaunchPage = ReportsManager.Load(ReportsEnum.OptionAwardsExpenseAccrualbyPlan);
            reportLaunchPage.SelectPeriod(PeriodType.ExactDates);
            reportLaunchPage.EnterReportToDate(expenseReportDate);
            reportLaunchPage.SelectPlan(plan.PlanName);
            reportLaunchPage.SelectReportType(ReportResponseFormat.Csv);
            report = DiabloHelper.CsvToDataTable(reportLaunchPage.Actions.RunStandardExpectingDownload());
            rows = report.AsEnumerable().Where(r => (string)r["GRANTNUMBER"] == awardNumber).ToList();
            Assert.That(rows, Has.Exactly(1).Items);
            Assert.That(rows.Single().DecimalField("CURRENTEXPENSE"), Is.Zero);
        }

        [Test]
        [Priority(2)]
        public void ExpenseAccrualWithCustomVestingSchedule_TC44335()
        {
            var awardNumber = GetNextName();
            var awardDate = DateTime.Today.AddYears(-4);
            var expenseReportDate = awardDate.AddYears(2);
            var sharesVestedInFirstThreeTranches = 26.087m;
            var expectedVestedPercent = sharesVestedInFirstThreeTranches * 2;

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.PlanName = GetNextName();
            plan.SharePrecision = 4;
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var award = AwardFactory.CreateRSA(equityHolder.Id, plan.Id, TestData.VestingTemplateId.FourYear25, awardDate);
            award.AwardNumber = awardNumber;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var vestingSchedulePage = new GrantDetailsVestingSchedule(Driver, award.AwardType, award.Id, SecuredPage).Load();
            var vestingScheduleModal = vestingSchedulePage.MaintenanceActions.ModifyVestingSchedule();
            vestingScheduleModal.Segments[0].EnterShares(sharesVestedInFirstThreeTranches);
            vestingScheduleModal.Segments[1].EnterShares(26.087m);
            vestingScheduleModal.Segments[2].EnterShares(26.087m);
            vestingScheduleModal.Save();

            var reportLaunchPage = ReportsManager.Load(ReportsEnum.RestrictedStockExpenseAccrualbyPlan);
            reportLaunchPage.SelectPeriod(PeriodType.ExactDates);
            reportLaunchPage.EnterReportToDate(expenseReportDate);
            reportLaunchPage.SelectPlan(plan.PlanName);
            reportLaunchPage.SelectReportType(ReportResponseFormat.Csv);
            var report = DiabloHelper.CsvToDataTable(reportLaunchPage.Actions.RunStandardExpectingDownload());
            var rows = report.AsEnumerable().Where(r => (string)r["AWARDNUMBER"] == awardNumber).ToList();
            Assert.That(rows, Has.Exactly(1).Items);
            Assert.That(rows.Single().DecimalField("PERCENTVESTED"), Is.EqualTo(expectedVestedPercent));
            Assert.That(rows.Single().DecimalField("CURRENTEXPENSE") / rows.Single().DecimalField("TOTALEXPENSE"), Is.EqualTo(expectedVestedPercent * 0.01m).Within(0.003m));
        }

        [Test]
        [Priority(2)]
        public void CancellationDateShouldAffectExpense_TC15816()
        {
            var awardType = AwardType.NQSO;
            var sharesGranted = 150;
            var grantDate = DateTime.Today.AddMonths(-2);
            var cancellationDate1 = DateTime.Today;
            var cancellationDate2 = DateTime.Today.AddMonths(5);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.PlanName = GetNextName();
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var award1 = (IStockOption)AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneYear, null, grantDate);
            award1.AwardNumber = GetNextName();
            award1.GrantPrice = 3;
            award1.SetSharesGranted(sharesGranted);
            award1 = TestTemporaryEntities.CreateAndGetAward(award1, true);

            var award2 = (IStockOption)AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneYear, null, grantDate);
            award2.AwardNumber = GetNextName();
            award2.GrantPrice = 3;
            award2.SetSharesGranted(sharesGranted);
            award2 = TestTemporaryEntities.CreateAndGetAward(award2, true);

            var grantDetailsPage = new GrantDetailsProfile(Driver, awardType, award1.Id, SecuredPage).Load();
            var cancellationPage = GrantDetailsTabBar.OpenCancellations().NewCancellation();
            cancellationPage.ApplyPercentage(cancellationDate1, cancellationDate1, 100);
            Assert.That(cancellationPage.Items.Select(x => x.ContinueToVest), Is.All.EqualTo(0));
            Assert.That(cancellationPage.Items.Sum(x => x.Cancel), Is.EqualTo(sharesGranted));
            cancellationPage.CancellationActions.ProcessCancellations();

            grantDetailsPage = new GrantDetailsProfile(Driver, awardType, award2.Id, SecuredPage).Load();
            cancellationPage = GrantDetailsTabBar.OpenCancellations().NewCancellation();
            cancellationPage.ApplyPercentage(cancellationDate2, cancellationDate2, 100);
            Assert.That(cancellationPage.Items.Select(x => x.ContinueToVest), Is.All.EqualTo(0));
            Assert.That(cancellationPage.Items.Sum(x => x.Cancel), Is.EqualTo(sharesGranted));
            cancellationPage.CancellationActions.ProcessCancellations();

            var reportLaunchPage = ReportsManager.Load(ReportsEnum.OptionAwardsExpenseAccrualbyPlan);
            reportLaunchPage.SelectPeriod(PeriodType.ExactDates);
            reportLaunchPage.SelectPlan(plan.PlanName);
            reportLaunchPage.EnterReportToDate(DateTime.Today.AddYears(50));
            reportLaunchPage.SelectReportType(ReportResponseFormat.Csv);
            var report = DiabloHelper.CsvToDataTable(reportLaunchPage.Actions.RunStandardExpectingDownload());
            var row1 = report.AsEnumerable().Single(r => r.StringField("GRANTNUMBER") == award1.AwardNumber);
            var row2 = report.AsEnumerable().Single(r => r.StringField("GRANTNUMBER") == award2.AwardNumber);
            Assert.That(row1.DecimalField("CURRENTEXPENSE"), Is.LessThan(row2.DecimalField("CURRENTEXPENSE")));
        }

        [TestCase(AwardType.NQSO)]
        [TestCase(AwardType.RSU)]
        [Priority(2)]
        public void GrantLevelUserDefinedFields_TC37737(AwardType awardType)
        {
            var values = Enumerable.Range(0, 10).Select(x => GetNextName()).ToArray();

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var grantDetailsPage = new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage).Load();
            grantDetailsPage.EnterUserDefinedFields(values);
            grantDetailsPage.Actions.Save();

            grantDetailsPage.Reload();
            Assert.Multiple(() =>
            {
                for (int index = 0; index < values.Length; index++)
                    Assert.That(grantDetailsPage.UserDefinedField(index), Is.EqualTo(values[index]));
            });
        }
    }
}
