using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.ESPP.Enums;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Securities.Enums;
using EM.Tests.UI.Factory;
using EM.Tests.UI.Model.Diablo.Administration.OfferingPeriods;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Diagnostics;
using System.Linq;

namespace EM.Tests.UI.Espp
{
    [Category(TestCategory.BamlAndNonBaml)]
    public class EsppPurchases : BaseDiabloTest
    {
        private Security security;
        private ESPPPlan plan;

        public EsppPurchases()
            : base(LoginRole.ESPPPlanAdmin, true)
        { }

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            security = SecurityFactory.CreateSecurity(CompanyId, SecurityType.CommonStock);
            security.Id = FixtureTemporaryEntities.CreateSecurity(security);

            plan = EsppFactory.CreateEsppPlan(security.Id);
            plan.Id = EsppFixtureTemporaryEntities.CreateEsppPlan(plan);
        }

        [Test]
        [Priority(2)]
        public void EsppContributionAddExistingParticipant_TC34831()
        {
            var offeringPeriod = EsppFactory.CreateOfferingPeriod(plan, GetNextName());
            offeringPeriod.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod);

            var enrollmentPeriod = EsppFactory.CreateEnrollmentPeriod(offeringPeriod, GetNextName());
            enrollmentPeriod.Id = EsppTestTemporaryEntities.CreateEnrollmentPeriod(offeringPeriod.Id, enrollmentPeriod);

            var enrollment = EsppFactory.CreateEnrollment(offeringPeriod, enrollmentPeriod.Id, FixtureEntityBin.EquityHolder.BusinessObject);
            enrollment.Id = EsppTestTemporaryEntities.CreateEnrollment(offeringPeriod.Id, enrollment);

            var purchasePeriod = EsppApiClient.GetPurchasePeriodsByOfferingPeriod(offeringPeriod.Id).Single();

            var contributionDate1 = purchasePeriod.BeginDate.Value.AddDays(1);
            var contributionDate2 = purchasePeriod.BeginDate.Value.AddDays(2);
            var contributionType1 = ESPPContributionType.Payroll;
            var contributionType2 = ESPPContributionType.LumpSum;
            var amount1 = 10;
            var amount2 = 5;

            var contributions = new OfferingPeriodsPurchasePeriodContributions(Driver, offeringPeriod.Id, purchasePeriod.Id, SecuredPage);
            contributions.Load();

            contributions.Actions
                .NewContribution()
                .Save(FixtureEntityBin.EquityHolder.BusinessObject.EquityHolderCode, contributionDate1, contributionType1, amount1);

            contributions.Actions
                .NewContribution()
                .Save(FixtureEntityBin.EquityHolder.BusinessObject.EquityHolderCode, contributionDate2, contributionType2, amount2);

            EsppTestTemporaryEntities.QueueDisposal(c =>
                c.GetPurchasePeriodContributions(offeringPeriod.Id, purchasePeriod.Id)
                .ForEach(x => c.DeleteContribution(offeringPeriod.Id, purchasePeriod.Id, x.Id)));

            Assert.That(contributions.Grid.Count, Is.EqualTo(2));
        }

        [Test]
        [Priority(2)]
        public void EsppContributionUnableDeleteUsedInPurchase_TC34831()
        {
            var offeringPeriod = EsppFactory.CreateOfferingPeriod(plan, GetNextName());
            offeringPeriod.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod);

            var enrollmentPeriod = EsppFactory.CreateEnrollmentPeriod(offeringPeriod, GetNextName());
            enrollmentPeriod.Id = EsppTestTemporaryEntities.CreateEnrollmentPeriod(offeringPeriod.Id, enrollmentPeriod);

            var offeringPeriod2 = EsppFactory.CreateOfferingPeriod(plan, GetNextName());
            offeringPeriod2.BeginDate = offeringPeriod.EndDate;
            offeringPeriod2.EndDate = offeringPeriod2.BeginDate.Value.AddMonths(1);
            offeringPeriod2.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod2);

            var enrollmentPeriod2 = EsppFactory.CreateEnrollmentPeriod(offeringPeriod2, GetNextName());
            enrollmentPeriod2.Id = EsppTestTemporaryEntities.CreateEnrollmentPeriod(offeringPeriod2.Id, enrollmentPeriod2);

            var enrollment = EsppFactory.CreateEnrollment(offeringPeriod, enrollmentPeriod.Id, FixtureEntityBin.EquityHolder.BusinessObject);
            enrollment.Id = EsppTestTemporaryEntities.CreateEnrollment(offeringPeriod.Id, enrollment);

            var purchasePeriod = EsppApiClient.GetPurchasePeriodsByOfferingPeriod(offeringPeriod.Id).Single();

            var contribution = EsppFactory.CreateContribution(purchasePeriod.Id, FixtureEntityBin.EquityHolder.BusinessObject, purchasePeriod.BeginDate.Value.AddDays(1));
            contribution.Id = EsppTestTemporaryEntities.CreateContribution(offeringPeriod.Id, purchasePeriod.Id, contribution);

            var purchaseId = EsppTestTemporaryEntities.CreatePurchase(plan.Id, offeringPeriod.Id, purchasePeriod.Id, purchasePeriod.BeginDate.Value.AddDays(1), 10, false);

            var contributions = new OfferingPeriodsPurchasePeriodContributions(Driver, offeringPeriod.Id, purchasePeriod.Id, SecuredPage);
            contributions.Load();
            Assert.That(contributions.Grid.Count, Is.AtLeast(1));
            var alert = contributions.Actions.DeleteAllExpectingError();
            Assert.That(alert.MessageText,
                Is.EqualTo("Cannot delete contributions that has already been used in a purchase. Delete the purchase and then delete the contributions."));
        }

        [Test]
        [Priority(1)]
        public void EsppPurchaseUnableToCompleteInFuture_TC34832()
        {
            var offeringPeriodBeginDate = DateTime.Today.AddMonths(1);
            var offeringPeriodEndDate = DateTime.Today.AddMonths(4);

            var offeringPeriod = EsppFactory.CreateOfferingPeriod(plan, GetNextName());
            offeringPeriod.BeginDate = offeringPeriodBeginDate;
            offeringPeriod.EndDate = offeringPeriodEndDate;
            offeringPeriod.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod);

            var enrollmentPeriod = EsppFactory.CreateEnrollmentPeriod(offeringPeriod, GetNextName());
            enrollmentPeriod.Id = EsppTestTemporaryEntities.CreateEnrollmentPeriod(offeringPeriod.Id, enrollmentPeriod);

            var offeringPeriod2 = EsppFactory.CreateOfferingPeriod(plan, GetNextName());
            offeringPeriod2.BeginDate = offeringPeriod.EndDate;
            offeringPeriod2.EndDate = offeringPeriod2.BeginDate.Value.AddMonths(1);
            offeringPeriod2.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod2);

            var enrollmentPeriod2 = EsppFactory.CreateEnrollmentPeriod(offeringPeriod2, GetNextName());
            enrollmentPeriod2.Id = EsppTestTemporaryEntities.CreateEnrollmentPeriod(offeringPeriod2.Id, enrollmentPeriod2);

            var enrollment = EsppFactory.CreateEnrollment(offeringPeriod, enrollmentPeriod.Id, FixtureEntityBin.EquityHolder.BusinessObject);
            enrollment.Id = EsppTestTemporaryEntities.CreateEnrollment(offeringPeriod.Id, enrollment);

            var purchasePeriodId = EsppApiClient.GetPurchasePeriodsByOfferingPeriod(offeringPeriod.Id).Single().Id;

            var contribution = EsppFactory.CreateContribution(purchasePeriodId, FixtureEntityBin.EquityHolder.BusinessObject, offeringPeriodBeginDate);
            contribution.Id = EsppTestTemporaryEntities.CreateContribution(offeringPeriod.Id, purchasePeriodId, contribution);

            var purchasePeriodPurchases = new OfferingPeriodsPurchasePeriodPurchases(Driver, offeringPeriod.Id, purchasePeriodId, SecuredPage);
            purchasePeriodPurchases.Load();
            var modal = purchasePeriodPurchases.Actions.PreviewPurchase();
            modal.EnterPurchasePrice(100);
            modal.Preview();
            Assert.That(new Alert(Driver).MessageText,
                Is.EqualTo("Preview of the purchase has been completed successfully. Purchase date is in the future, cannot approve/process purchase."));
            purchasePeriodPurchases.Grid.SelectAll();
            Assert.That(purchasePeriodPurchases.Actions.Load().ApproveProcessPurchaseEnabled, Is.False);
        }

        [Test]
        [Priority(1)]
        public void EsppPurchasePreviewToShowTotalShares_TC33314()
        {
            var equityHolder = FixtureEntityBin.EquityHolder.BusinessObject;

            var plan = EsppFactory.CreateEsppPlan(security.Id, GetNextName());
            plan.EffectiveDate = DateTime.Today.AddYears(-10);
            plan.ExpirationDate = DateTime.Today.AddYears(10);
            plan.OfferingPeriodDurationMonths = 24;
            plan.OfferingPeriodUnits = "M";
            plan.PurchaseDurationMonths = 6;
            plan.FractionRefund = ESPPPlanPostPurchaseResidualHandling.CarryForward;
            plan.OverlimitRefund = ESPPPlanPostPurchaseResidualHandling.CarryForward;
            plan.Id = EsppTestTemporaryEntities.CreateEsppPlan(plan);

            var offeringPeriod = EsppFactory.CreateOfferingPeriod(plan, GetNextName());
            offeringPeriod.BeginDate = DateTime.Today.AddYears(-5);
            offeringPeriod.EndDate = DateTime.Today.AddYears(-3);
            offeringPeriod.PurchasePeriodDuration = 6;
            offeringPeriod.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod);

            var enrollmentPeriod = EsppFactory.CreateEnrollmentPeriod(offeringPeriod, GetNextName());
            enrollmentPeriod.Id = EsppTestTemporaryEntities.CreateEnrollmentPeriod(offeringPeriod.Id, enrollmentPeriod);

            var enrollment = EsppFactory.CreateEnrollment(offeringPeriod, enrollmentPeriod.Id, equityHolder);
            enrollment.Id = EsppTestTemporaryEntities.CreateEnrollment(offeringPeriod.Id, enrollment);

            var purchasePeriods = EsppApiClient.GetPurchasePeriodsByOfferingPeriod(offeringPeriod.Id);

            const decimal amount = 100;
            const decimal purchasePrice = 19;
            decimal recediual = amount % purchasePrice;

            foreach (var purchasePeriod in purchasePeriods)
            {
                var contributionDate = purchasePeriod.BeginDate.Value.AddDays(1);
                var contribution = EsppFactory.CreateContribution(purchasePeriod.Id, equityHolder, contributionDate, amount);
                contribution.Id = EsppTestTemporaryEntities.CreateContribution(offeringPeriod.Id, purchasePeriod.Id, contribution);
            }

            EsppTestTemporaryEntities.CreatePurchase(plan.Id, offeringPeriod.Id, purchasePeriods[0].Id, purchasePeriods[0].EndDate.Value, purchasePrice, false);

            var purchases = new OfferingPeriodsPurchasePeriodPurchases(Driver, offeringPeriod.Id, purchasePeriods[1].Id, SecuredPage);
            purchases.Load();
            purchases.Actions.PreviewPurchase().EnterPurchasePrice(purchasePrice).Preview();

            Assert.That(purchases.Grid.Count, Is.EqualTo(2));
            var row0 = purchases.Grid.GetRow(0);
            Assert.That(row0[OfferingPeriodsPurchasePeriodPurchases.Column.Approved], Is.EqualTo("Total"));
            Assert.That(decimal.Parse(row0[OfferingPeriodsPurchasePeriodPurchases.Column.TotalContributions]), Is.EqualTo(amount + recediual));
            //var row1 = purchases.Grid.GetRow(1);
            //Assert.That(row1[OfferingPeriodsPurchasePeriodPurchases.Column.Approved], Is.EqualTo("No"));
            //Assert.That(decimal.Parse(row1[OfferingPeriodsPurchasePeriodPurchases.Column.TotalContributions]), Is.EqualTo(amount + recediual));

            purchases.Actions.ApproveProcessPurchase();
            EsppTestTemporaryEntities.QueueDisposal(c => c.DeleteEntirePurchase(purchasePeriods[1].Id));
            Assert.That(purchases.Grid.Count, Is.EqualTo(1));
            row0 = purchases.Grid.GetRow(0);
            Assert.That(row0[OfferingPeriodsPurchasePeriodPurchases.Column.Approved], Is.EqualTo("Yes"));
            Assert.That(decimal.Parse(row0[OfferingPeriodsPurchasePeriodPurchases.Column.TotalContributions]), Is.EqualTo(amount + recediual));
        }

        [Test]
        [Priority(2)]
        public void EsppPurchaseSettlementDate_TC34673()
        {
            var offeringPeriodBeginDate = DateTime.Today.AddMonths(-5);
            var offeringPeriodEndDate = DateTime.Today.AddMonths(-2);

            var offeringPeriod = EsppFactory.CreateOfferingPeriod(plan, GetNextName());
            offeringPeriod.BeginDate = offeringPeriodBeginDate;
            offeringPeriod.EndDate = offeringPeriodEndDate;
            offeringPeriod.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod);

            var enrollmentPeriod = EsppFactory.CreateEnrollmentPeriod(offeringPeriod, GetNextName());
            enrollmentPeriod.Id = EsppTestTemporaryEntities.CreateEnrollmentPeriod(offeringPeriod.Id, enrollmentPeriod);

            var offeringPeriod2 = EsppFactory.CreateOfferingPeriod(plan, GetNextName());
            offeringPeriod2.BeginDate = offeringPeriod.EndDate;
            offeringPeriod2.EndDate = offeringPeriod2.BeginDate.Value.AddMonths(1);
            offeringPeriod2.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod2);

            var enrollmentPeriod2 = EsppFactory.CreateEnrollmentPeriod(offeringPeriod2, GetNextName());
            enrollmentPeriod2.Id = EsppTestTemporaryEntities.CreateEnrollmentPeriod(offeringPeriod2.Id, enrollmentPeriod2);

            var enrollment = EsppFactory.CreateEnrollment(offeringPeriod, enrollmentPeriod.Id, FixtureEntityBin.EquityHolder.BusinessObject);
            enrollment.Id = EsppTestTemporaryEntities.CreateEnrollment(offeringPeriod.Id, enrollment);

            var purchasePeriod = EsppApiClient.GetPurchasePeriodsByOfferingPeriod(offeringPeriod.Id).Single();

            var contribution = EsppFactory.CreateContribution(purchasePeriod.Id, FixtureEntityBin.EquityHolder.BusinessObject, offeringPeriodBeginDate);
            contribution.Id = EsppTestTemporaryEntities.CreateContribution(offeringPeriod.Id, purchasePeriod.Id, contribution);

            var purchasePeriodPurchases = new OfferingPeriodsPurchasePeriodPurchases(Driver, offeringPeriod.Id, purchasePeriod.Id, SecuredPage);
            purchasePeriodPurchases.Load();

            var modal = purchasePeriodPurchases.Actions.PreviewPurchase();
            modal.EnterPurchaseDate(purchasePeriod.PurchaseDate.Value);
            modal.EnterPurchasePrice(100);
            modal.Preview();

            purchasePeriodPurchases.Grid.ScrollToColumn(OfferingPeriodsPurchasePeriodPurchases.Column.SettlementDate);
            var settlementDateInGrid = purchasePeriodPurchases.Grid.GetColumnOfDates(OfferingPeriodsPurchasePeriodPurchases.Column.SettlementDate).Last();
            Assert.That(settlementDateInGrid, Is.Null);

            modal = purchasePeriodPurchases.Actions.PreviewPurchase();
            modal.EnterPurchaseDate(purchasePeriod.PurchaseDate.Value);
            modal.EnterSettlementDate(purchasePeriod.PurchaseDate.Value.AddDays(-1));
            var errorAlert = new Alert(Driver).ExpectingError().Load();
            Assert.That(errorAlert.MessageText, Is.EqualTo("Settlement Date should be greater than or equal to purchase date."));

            modal.EnterSettlementDate(purchasePeriod.PurchaseDate.Value);
            Assert.That(Alert.GetAlerts(Driver), Is.Empty);

            modal.EnterPurchasePrice(100);
            modal.Preview();

            purchasePeriodPurchases.Grid.ScrollToColumn(OfferingPeriodsPurchasePeriodPurchases.Column.SettlementDate);
            settlementDateInGrid = purchasePeriodPurchases.Grid.GetColumnOfDates(OfferingPeriodsPurchasePeriodPurchases.Column.SettlementDate).Last();
            Assert.That(settlementDateInGrid, Is.EqualTo(purchasePeriod.PurchaseDate.Value));

            var newSettlementDate = purchasePeriod.PurchaseDate.Value.AddDays(50);
            modal = purchasePeriodPurchases.Actions.PreviewPurchase();
            modal.EnterPurchaseDate(purchasePeriod.PurchaseDate.Value);
            modal.EnterSettlementDate(newSettlementDate);
            modal.EnterPurchasePrice(100);
            modal.Preview();

            purchasePeriodPurchases.Grid.ScrollToColumn(OfferingPeriodsPurchasePeriodPurchases.Column.SettlementDate);
            settlementDateInGrid = purchasePeriodPurchases.Grid.GetColumnOfDates(OfferingPeriodsPurchasePeriodPurchases.Column.SettlementDate).Last();
            Assert.That(settlementDateInGrid, Is.EqualTo(newSettlementDate));

            // TODO: Should an unapproved purchase remain in the list after the user navigates to another page?
            //DashboardPage.Load();
            //purchasePeriodPurchases.Load();
            //purchasePeriodPurchases.Grid.ScrollToColumn(OfferingPeriodsPurchasePeriodPurchases.Column.SettlementDate);
            //settlementDateInGrid = purchasePeriodPurchases.Grid.GetColumnOfDates(OfferingPeriodsPurchasePeriodPurchases.Column.SettlementDate).Last();
            //Assert.That(settlementDateInGrid, Is.EqualTo(newSettlementDate));
        }

        /*
        [Category(TestCategory.Unstable)] // email thread: Work Item 37094 for Entering Contributions
        [Test]
        [Priority(1)]
        public void Espp_TC100000()
        {
            var equityHolder = FixtureEntityBin.EquityHolder.BusinessObject;

            var plan = EsppFactory.CreateEsppPlan(security.Id, GetNextName());
            plan.OfferingPeriodDurationMonths = 12;
            plan.OfferingPeriodUnits = "M";
            plan.PurchaseDurationMonths = 6;
            plan.Id = EsppTestTemporaryEntities.CreateEsppPlan(plan);

            var offeringPeriod = EsppFactory.CreateOfferingPeriod(plan, GetNextName());
            offeringPeriod.BeginDate = DateTime.Today.AddYears(-1);
            offeringPeriod.EndDate = DateTime.Today.AddYears(1);
            offeringPeriod.PurchasePeriodDuration = 6;
            offeringPeriod.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod);
            var enrollmentPage = new OfferingPeriodsDetailsEnrollment(Driver, offeringPeriod.Id, SecuredPage);

            var purchasePeriods = EsppApiClient.GetPurchasePeriodsByOfferingPeriod(offeringPeriod.Id);
            Assert.That(purchasePeriods, Has.Exactly(plan.OfferingPeriodDurationMonths.Value / plan.PurchaseDurationMonths.Value).Items);
            var contributionPages = purchasePeriods
                .Select(p => new OfferingPeriodsPurchasePeriodContributions(Driver, offeringPeriod.Id, p.Id, SecuredPage)).ToArray();

            var enrollmentPeriods = purchasePeriods
                .Select(p => EsppFactory.CreateEnrollmentPeriod(offeringPeriod, GetNextName(), p.Id)).ToList();
            enrollmentPeriods.ForEach(e => e.Id = EsppTestTemporaryEntities.CreateEnrollmentPeriod(offeringPeriod.Id, e));

            var enrollment0 = EsppFactory.CreateEnrollment(offeringPeriod, enrollmentPeriods[0].Id, equityHolder);
            enrollment0.Id = EsppTestTemporaryEntities.CreateEnrollment(offeringPeriod.Id, enrollment0);

            var contribution0 = EsppFactory.CreateContribution(purchasePeriods[0].Id, equityHolder, purchasePeriods[0].BeginDate.Value);
            contribution0.Id = EsppTestTemporaryEntities.CreateContribution(offeringPeriod.Id, purchasePeriods[0].Id, contribution0);

            contributionPages[0].Load();
            Assert.That(contributionPages[0].Grid, Has.Count.EqualTo(1));
            Assert.That(contributionPages[0].Grid.GetRow(0)[OfferingPeriodsPurchasePeriodContributions.Column.ParticipantId], Is.EqualTo(equityHolder.EquityHolderCode));

            contributionPages[1].Load();
            var newContributionModal = contributionPages[1].Actions.NewContribution();
            var matches = newContributionModal.Participants.EnterText(equityHolder.EquityHolderCode);
            Assert.That(matches, Has.Exactly(0).Items);
            newContributionModal.Cancel();

            enrollmentPage.Load();
            var newEnrollmentModal = enrollmentPage.Actions.NewEnrollment();
            newEnrollmentModal.Save(enrollmentPeriods[1].Id, equityHolder.EquityHolderCode, ElectionContributionMethod.Dollar, 1); // missing ppt

            contributionPages[1].Load();
            Assert.That(contributionPages[1].Grid, Has.Count.EqualTo(0));
            contributionPages[1].Actions.NewContribution()
                .Save(equityHolder.EquityHolderCode, purchasePeriods[1].BeginDate.Value, ESPPContributionType.Payroll, 100);
            Assert.That(contributionPages[1].Grid, Has.Count.EqualTo(1));
            Assert.That(contributionPages[1].Grid.GetRow(0)[OfferingPeriodsPurchasePeriodContributions.Column.ParticipantId], Is.EqualTo(equityHolder.EquityHolderCode));
        }*/
    }
}
