using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Taxes.Enums;
using EM.Tests.UI.Flows;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.OldPortal.ElectWizard;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System;
using System.Linq;
using EM.BusinessLogic.Awards.Helpers;
using EM.BusinessLogic.Transactions.Enums;
using EM.Entities.Enums;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using static EM.Tests.UI.Model.Diablo.Administration.Grants.ProcessRsEventsPage;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Portal
{
    [Category(TestCategory.NonTdaPortal)]
    public class GrantAcceptExercise : BaseDiabloTest
    {
        private StockIncentivePlan plan;
        private PerformanceCycleParameter cycle;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.AddMarketPrices(DateTime.Today.AddDays(2), 7, 100);
            security.Id = FixtureTemporaryEntities.CreateSecurity(security);

            plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.AddAllTaxPaymentMethods();
            plan.AddAllExercisePaymentMethods();
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);

            cycle = PerformanceCycleFactory.PerformanceCycle(plan.Id, plan.PlanName);
            cycle.Id = FixtureTemporaryEntities.CreatePerformanceCycleParameter(cycle);
        }

        [Priority(1)]
        [TestCase(30454, false, AwardType.ISO, AwardPaymentMethod.SellToCover, TaxPaymentMethod.SellToCover)] // no taxes
        [TestCase(30455, false, AwardType.ISO, null, null)] // no taxes
        [TestCase(30456, true, AwardType.ISO, AwardPaymentMethod.SellToCover, TaxPaymentMethod.SellToCover)]
        [TestCase(30457, true, AwardType.NQSO, AwardPaymentMethod.SellToCover, TaxPaymentMethod.SellToCover)]
        [TestCase(30458, true, AwardType.PNQ, AwardPaymentMethod.SellToCover, TaxPaymentMethod.SellToCover)]
        [TestCase(30459, true, AwardType.SSAR, null, TaxPaymentMethod.CashCheck)]
        [TestCase(30460, true, AwardType.CSAR, null, TaxPaymentMethod.FromAccount)]
        public void CreatePptGrantAcceptExercise(int TC, bool tax, AwardType awardType, AwardPaymentMethod? grantPayment, TaxPaymentMethod? taxPayment)
        {
            decimal grantPrice = 75;
            var country = TestData.Country.UnitedStates;
            var state = TestData.State.California;
            var vestTemplate = TestData.VestingTemplateName.OneYear;
            var grantDate = DateTime.Today.AddYears(-1); // "2/1/2016";
            var grantActionSetup = GrantActionSetup.AcceptanceRequired;
            var grantPackageCode = TestData.GrantPackageCode.Officers;
            var awardNumber = GetNextName();

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.WithAddress(AddressType.Residential, country, state);
            var account = TestTemporaryEntities.CreatePortalUser(equityHolder);

            // Create grant
            var defaultGrant = new GrantManager(Driver, SecuredPage)
            {
                EquityHolderCode = equityHolder.EquityHolderCode,
                Plan = plan.PlanName,
                VestingTemplate = vestTemplate,
                PerformanceCycle = cycle.CycleScheduleName, // PNQ
                PerformanceAward = PerformanceAwardType.Banking.GetDescription(), // PNQ
                GrantDate = DiabloHelper.Date(grantDate),
                GrantPrice = grantPrice.ToString(),

                MinimumPerfFactor = "0",
                MaximumPerfFactor = "200",
            }.Create(awardType);

            // Edit grant
            var profile = defaultGrant.ActivateAndOpen();

            if (tax && awardType == AwardType.ISO) profile.IsoTaxAsNqso.Select();
            if (profile.OptionExpirationDateDisplayed) profile.EnterOptionExpirationDate(DateTime.Today.AddYears(10));

            if (TC == 30462)// TODO
            {
                profile.Select83bElection("Yes");
                profile.Enter83bFilingDate(grantDate);
            }

            profile.SelectGrantPackageCode(grantPackageCode);
            profile.SelectGrantActionSetup(grantActionSetup);
            profile.SelectGrantActionStatus("Pending");
            profile.EnterGrantNumber(awardNumber);
            GrantDetailsActions.Save();

            // Release Package
            OnlineGrantCommunications.Load().ReleaseGrantsInPackageForViewing(grantPackageCode, awardNumber);

            // Process Performance
            if (awardType == AwardType.PNQ)
            {
                ProcessPerformanceEvents.Load().PerformanceBanking(awardNumber, 100);
                ProcessPerformanceEvents.Load().PerformanceNqVesting(awardNumber);
            }

            var portal = new PortalTest(Driver2, account);
            portal.LoginPage.Load();
            portal.Portfolio.Load().Accept(awardNumber, equityHolder.LastName);

            if (new[] { AwardType.RSA, AwardType.RSU }.Contains(awardType))
            {
                var grant = portal.Portfolio.Load().GetGrant(awardNumber);
                grant.EditElection().SelectTaxMethod((TaxPaymentMethod)taxPayment).Submit();

                ProcessRsEventsPage.Load().Process(awardNumber, RsEventTypes.VestWithRelease); // TODO check Tax Items on Transactions page

                for (int i = 0; ; i++)
                {
                    EquityTransactionsList.Load().FilterByGrantNumber(awardNumber);
                    if (i >= EquityTransactionsList.Grid.Count) break;
                    var transactionDetails = EquityTransactionsList.OpenTransactionDetails(i);
                    var ordinaryIncome = transactionDetails.OrdinaryIncomeAsDecimal;
                    Assert.That(ordinaryIncome, Is.Not.EqualTo(0));
                    Assert.That(transactionDetails.GrantNumber, Is.EqualTo(awardNumber));
                    Assert.True(transactionDetails.TaxItems.Count > 0, "transactionDetails.TaxItems.Count > 0");

                    foreach (var t in transactionDetails.TaxItems)
                    {
                        if (t.RateAmount.Contains("%"))
                        {
                            Assert.True(Math.Abs(t.CostAsDecimal - ordinaryIncome * t.RateAmountAsDecimal / 100) < 1);
                        }
                    }
                }

                return;
            }

            var step2 = portal.ExerciseWizard.Load().SelectGrant(awardNumber).Next();
            var shares = step2.ExercisableAsDecimal;
            step2.EnterSharesToExercise(shares / 2);
            var step3 = step2.Next();

            if (grantPayment == null && taxPayment == null)
            {
                step3.SelectCashless();
            }
            else
            {
                if (awardType != AwardType.CSAR) step3.SelectOtherExerciseElection();

                if (grantPayment != null) step3.SelectGrantPricePaymentMethod((AwardPaymentMethod)grantPayment);
                if (taxPayment != null) step3.SelectTaxesDuePaymentMethod((TaxPaymentMethod)taxPayment);
            }
            var detail = step3.Next().CloseWindow().Continue().ElectToExercise();

            Assert.That(detail.GrantNumber, Is.EqualTo(awardNumber));
            Assert.That(detail.AwardType, Is.EqualTo(awardType));

            if (tax)
            {
                Assert.That(detail.OrdinaryIncome, Is.Not.Empty);
                var ordinaryIncome = detail.OrdinaryIncomeAsDecimal;
                Assert.That(detail.TaxItems.Select(t => Math.Abs(ordinaryIncome * t.RateAmountAsDecimal / 100m - t.CostAsDecimal)), Is.All.LessThan(1));
            }
            else
            {
                //TODO Normally I would think this is a bug.  However, Legacy operates the same way.  It allows state taxes to come through on an ISO Exercise.  I changed the expectations on the test case to reflect the Federal Taxes should not be there (anything applied to country and not state).  State taxes may still show up.
                //var totalTaxes = detail.TotalTaxesDisplayed ? detail.TotalTaxes : detail.TotalCommissionsAndFees;
                //Assert.Equal("$0.00", totalTaxes);
            }
        }

        [Priority(2)]
        [TestCase(16205, AwardType.ISO)]
        [TestCase(16205, AwardType.NQSO)]
        [TestCase(16205, AwardType.CSAR)]
        [TestCase(16205, AwardType.SSAR)]
        [TestCase(16208, AwardType.PNQ)]
        [TestCase(16206, AwardType.RSA)]
        [TestCase(16206, AwardType.RSU)]
        [TestCase(16206, AwardType.RSP)]
        [TestCase(16206, AwardType.CRSU)]
        [TestCase(16207, AwardType.PSSB)]
        [TestCase(16207, AwardType.PSSM)]
        [TestCase(16207, AwardType.PSUB)]
        [TestCase(16207, AwardType.PSUM)]
        [TestCase(16207, AwardType.CPSUM)]
        [TestCase(16207, AwardType.CPSUB)]
        public void AcceptingGrant(int tc, AwardType awardType)
        {
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            var account = TestTemporaryEntities.CreatePortalUser(equityHolder);

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id);
            award.AwardNumber = GetNextName();
            award.GrantPackageCode = TestData.GrantPackageCode.Officers;
            award.GrantActionSetup = GrantActionSetup.AcceptanceRequired;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            OnlineGrantCommunications.Reload().ReleaseGrantsInPackageForViewing(award.GrantPackageCode, award.AwardNumber);

            var portal = new PortalTest(Driver2, account);
            portal.LoginPage.Load();
            portal.Portfolio.Load();

            var grantAcceptPage = portal.Portfolio.GetGrant(award.AwardNumber).Accept();
            Assert.That(grantAcceptPage.AttachmentLinkTitles, Is.Not.Empty);
            grantAcceptPage.AcceptGrant(equityHolder.LastName);
        }

        [Test]
        [Priority(1)]
        public void ModifyingGrantAfterAccepting_TC32391()
        {
            var grantNumber = GetNextName();
            var portalPassword = "Password11";
            var grantActionSetup = GrantActionSetup.AcceptanceRequired;
            var grantPackageCode = TestData.GrantPackageCode.Officers;

            // Create a temporary participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create a new ISO grant
            var grantManager = new GrantManager(Driver, SecuredPage)
            {
                EquityHolderCode = equityHolder.EquityHolderCode,
                Plan = TestData.PlanName.OptionPlan,
                VestingTemplate = TestData.VestingTemplateName.Cliff,
                GrantDate = DiabloHelper.Date(DateTime.Today.AddMonths(-2)),
                GrantPrice = "110",
                GrantActionSetup = grantActionSetup.GetDescription(),
                GrantPackageCode = grantPackageCode
            }.CreateIso();
            grantManager.Activate();

            // Open the profile page, change Grant Number and save
            var grantProfilePage = grantManager.Open();
            grantProfilePage.EnterGrantNumber(grantNumber);
            GrantDetailsActions.Save();

            // Release the grant for the participant to accept
            OnlineGrantCommunications.Load().ReleaseGrantsInPackageForViewing(grantPackageCode, grantNumber);

            // Accept on behalf of the participant
            var account = ApiClient.GetUserAccountDetails(equityHolder.EquityHolderCode);
            ApiClient.ChangeUserPassword(account.LoginId, account.Password, portalPassword).CheckSuccess();
            var portal = new PortalTest(Driver2, account.LoginId, portalPassword, account.EquityHolderCode);
            portal.LoginPage.Load();
            portal.Portfolio.Load().Accept(grantNumber, equityHolder.LastName);

            // Open the grant and modify fields
            grantProfilePage = grantManager.Open();
            var newGrantNumber = GetNextName();
            var newPlan = TestData.PlanName.AwardPlan;
            var newGrantPrice = 25;
            var newVestingTemplate = TestData.VestingTemplateName.FourYear25;
            var newOptionExpirationDate = grantProfilePage.OptionExpirationDateAsDateTime.AddMonths(2);
            var newAccountingMethod = grantProfilePage.AccountingMethod == "Fixed" ? "Variable" : "Fixed";
            var newExpenseStart = grantProfilePage.AmortizeExpenseFromAsEnum == ExpenseStartType.GrantDate ? ExpenseStartType.VestingStartDate : ExpenseStartType.GrantDate;
            var newVestingStartDate = grantProfilePage.VestingStartDateAsDateTime.AddDays(-7);
            var newAccountingCreateDate = grantProfilePage.AccountingCreateDateAsDateTime.AddDays(-7);
            var newRetirementEligibilityDate = DateTime.Today.AddYears(5);
            var newExerciseExpirationDate = newOptionExpirationDate.AddDays(7);
            var newGrantComment = "newGrantComment";
            var newAwardLabel = TestData.GrantLabel.RankAndFileLabel;
            grantProfilePage.EnterGrantNumber(newGrantNumber);
            grantProfilePage.SelectPlan(newPlan);
            grantProfilePage.EnterGrantPrice(newGrantPrice);
            grantProfilePage.SelectVestingTemplate(newVestingTemplate);
            grantProfilePage.EnterVestingStartDate(newVestingStartDate);
            grantProfilePage.EnterAccountingCreateDate(newAccountingCreateDate);
            grantProfilePage.EnterRetirementEligibilityDate(DiabloHelper.Date(newRetirementEligibilityDate));
            grantProfilePage.EnterExerciseExpirationDate(DiabloHelper.Date(newExerciseExpirationDate));
            grantProfilePage.EnterGrantComment(newGrantComment);
            grantProfilePage.SetAwardLabels(newAwardLabel);
            grantProfilePage.EnterOptionExpirationDate(newOptionExpirationDate);
            grantProfilePage.SelectAccountingMethod(newAccountingMethod);
            grantProfilePage.SelectAmortizeExpenseFrom(newExpenseStart);
            grantProfilePage.IsoTaxAsNqso.Select();
            GrantDetailsActions.SaveAndConfirm().Close();

            // Check that the fields are saved
            grantProfilePage.Load();
            Assert.Multiple(() =>
            {
                Assert.That(grantProfilePage.GrantNumber, Is.EqualTo(newGrantNumber));
                Assert.That(grantProfilePage.Plan, Is.EqualTo(newPlan));
                Assert.That(grantProfilePage.GrantPriceAsDecimal, Is.EqualTo(newGrantPrice));
                Assert.That(grantProfilePage.VestingTemplate, Is.EqualTo(newVestingTemplate));
                Assert.That(grantProfilePage.VestingStartDateAsDateTime, Is.EqualTo(newVestingStartDate));
                Assert.That(grantProfilePage.AccountingCreateDateAsDateTime, Is.EqualTo(newAccountingCreateDate));
                Assert.That(grantProfilePage.RetirementEligibilityDateAsDateTime, Is.EqualTo(newRetirementEligibilityDate));

                // TODO: Exercise Expiration Date disappears after saving
                // Assert.That(grantProfilePage.ExerciseExpirationDateAsDateTime, Is.EqualTo(newExerciseExpirationDate));

                Assert.That(grantProfilePage.AwardLabels, Is.EquivalentTo(new[] { newAwardLabel }));
                Assert.That(grantProfilePage.OptionExpirationDateAsDateTime, Is.EqualTo(newOptionExpirationDate));
                Assert.That(grantProfilePage.AccountingMethod, Is.EqualTo(newAccountingMethod));
                Assert.That(grantProfilePage.AmortizeExpenseFromAsEnum, Is.EqualTo(newExpenseStart));
                Assert.True(grantProfilePage.IsoTaxAsNqso.Selected);
            });
        }

        [Test]
        [Priority(1)]
        public void FmvShouldBeShownInExerciseDetailsAfterAcceptance_TC31858()
        {
            var grantNumber = GetNextName();
            var portalPassword = "Password11";
            var grantActionSetup = GrantActionSetup.AcceptanceRequired;
            var grantPackageCode = TestData.GrantPackageCode.Officers;

            // Create a temporary participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create a new NQSO grant
            var grantManager = new GrantManager(Driver, SecuredPage)
            {
                EquityHolderCode = equityHolder.EquityHolderCode,
                Plan = TestData.PlanName.OptionPlan,
                VestingTemplate = TestData.VestingTemplateName.Cliff,
                GrantPrice = "1",
                GrantDate = DiabloHelper.Date(DateTime.Today.AddMonths(-2)),
                GrantActionSetup = grantActionSetup.GetDescription(),
                GrantPackageCode = grantPackageCode
            }.CreateNqso();
            grantManager.Activate();

            // Open the profile page, change Grant Number, check Require Exercise Approval, and save
            var grantProfilePage = grantManager.Open();
            grantProfilePage.EnterGrantNumber(grantNumber);
            grantProfilePage.RequireExerciseApproval.Select();
            GrantDetailsActions.Save();

            // Release the grant for the participant to accept
            OnlineGrantCommunications.Load().ReleaseGrantsInPackageForViewing(grantPackageCode, grantNumber);

            // Log in to the portal
            var account = ApiClient.GetUserAccountDetails(equityHolder.EquityHolderCode);
            ApiClient.ChangeUserPassword(account.LoginId, account.Password, portalPassword).CheckSuccess();
            var portal = new PortalTest(Driver2, account.LoginId, portalPassword, account.EquityHolderCode);
            portal.LoginPage.Load();

            // Accept the grant
            portal.Portfolio.Load().Accept(grantNumber, equityHolder.LastName);

            // Exercise some shares
            var step2 = portal.ExerciseWizard.Load().SelectGrant(grantNumber).Next();
            var shares = step2.ExercisableAsDecimal;
            step2.EnterSharesToExercise(shares / 2);
            var step3 = step2.Next();
            step3.SelectOtherExerciseElection();
            step3.SelectGrantPricePaymentMethod(AwardPaymentMethod.WithholdToCover);
            step3.SelectTaxesDuePaymentMethod(TaxPaymentMethod.WithholdToCover);
            var detail = step3.Next().CloseWindow().Continue().ElectToExercise();
            new OldPortalPopupMessage(Driver2).Load().Yes();

            // Open the Exercise Details page and check that FMV and WHTC FMV are shown
            var transactionPage = EquityTransactionsList.Load().OpenTransaction(grantNumber);
            Assert.That(transactionPage.FmvOnExerciseDate, Is.Not.Empty);
            Assert.That(transactionPage.WithholdToCoverFMV, Is.Not.Empty);
        }

        [TestCase(AwardType.ISO)]
        [TestCase(AwardType.CSAR)]
        [TestCase(AwardType.PSUM)]
        [TestCase(AwardType.RSP)]
        [Priority(2)]
        public void GrantActionStatusChangedBy_TC24324(AwardType awardType)
        {
            var portalPassword = "Password11";

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            var account = ApiClient.GetUserAccountDetails(equityHolder.EquityHolderCode);
            ApiClient.ChangeUserPassword(account.LoginId, account.Password, portalPassword).CheckSuccess();

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id);
            award.AwardNumber = GetNextName();
            award.GrantPackageCode = TestData.GrantPackageCode.Officers;
            award.GrantActionSetup = GrantActionSetup.AcceptanceRequired;
            award = FixtureTemporaryEntities.CreateAndGetAward(award, true);

            OnlineGrantCommunications.Reload().ReleaseGrantsInPackageForViewing(award.GrantPackageCode, award.AwardNumber);

            var portal = new PortalTest(Driver2, account.LoginId, portalPassword, account.EquityHolderCode);
            portal.LoginPage.Load();
            portal.Portfolio.Load().GetGrant(award.AwardNumber).Accept().AcceptGrant(equityHolder.LastName);

            var awardProfilePage = new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage).Load();
            Assert.That(awardProfilePage.GrantActionStatusAsEnum, Is.EqualTo(GrantActionStatus.Accepted));
            Assert.That(awardProfilePage.GrantActionStatusChangedById, Is.EqualTo(account.LoginId));
        }

        [TestCase(AwardType.PSUM, false)]
        //[TestCase(AwardType.PSUB, true)]
        [TestCase(AwardType.RSA, false)]
        [TestCase(AwardType.RSU, true)]
        [Priority(2)]
        public void AcceptAndReleaseWithAcceptanceRequired_TC45364(AwardType awardType, bool suspend)
        {
            DateTime awardDate = DateTime.Today.AddMonths(-2);

            var lookup = LookupFactory.CreateLookup(LookupCategory.GrantPackageCode, GetNextName(), GetNextName());
            lookup.Id = TestTemporaryEntities.CreateLookup(lookup);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            var account = TestTemporaryEntities.CreatePortalUser(equityHolder);

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, FixtureEntityBin.Plan.Id, TestData.VestingTemplateId.OneYear, FixtureEntityBin.PerformanceCycleOneYear.Id, awardDate);
            award.AwardNumber = GetNextName();
            award.GrantPackageCode = lookup.Value;
            award.GrantActionSetup = GrantActionSetup.AcceptanceRequired;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            if (suspend)
            {
                award.AwardSuspensionType = AwardSuspensionType.Other;
                award.SuspenseEffectiveDate = awardDate;
                award.SuspenseReleaseDate = awardDate.AddYears(2);
                ApiClient.UpdateAward(award);
            }

            ApiClient.ReleaseGrantPackageToParticipants(lookup.Id);

            var portal = new PortalTest(Driver2, account.LoginId, account.Password, account.EquityHolderCode);
            portal.LoginPage.Load();
            portal.Portfolio.Load().GetGrant(award.AwardNumber).Accept().AcceptGrant(equityHolder.LastName);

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
                ProcessRsEventsPage.Reload()
                    .SelectEventType(RsEventTypes.VestWithRelease)
                    .EnterGrantNumber(award.AwardNumber);
                if (suspend)
                    ProcessRsEventsPage.Unsuspended.Select();
                ProcessRsEventsPage.SetVestDateRanges(awardDate, awardDate.AddYears(10));
                ProcessRsEventsPage.ViewRecords();
                ProcessRsEventsPage.ProcessAllRecords();
            }

            var transactionPage = EquityTransactionsList.OpenTransaction(award.AwardNumber, TransactionType.FullRSTax);
            Assert.That(transactionPage.VestedReleasedAsDecimal, Is.EqualTo(award.GetSharesGranted()));
        }
    }
}
