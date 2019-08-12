using EM.BusinessLogic.Enums;
using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.ESPP.Enums;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Securities.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Administration.OfferingPeriods;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Exceptions;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;

namespace EM.Tests.UI.Espp
{
    [Category(TestCategory.BamlAndNonBaml)]
    public class AllogeneTests : BaseDiabloTest
    {
        private Security security;
        private ESPPPlan plan;
        private ESPPOfferingPeriod offeringPeriod1;
        private ESPPOfferingPeriod offeringPeriod2;
        private ESPPEnrollmentPeriod[] enrollmentPeriods1 = new ESPPEnrollmentPeriod[4];
        private ESPPEnrollmentPeriod[] enrollmentPeriods2 = new ESPPEnrollmentPeriod[4];
        private List<ESPPPurchasePeriod> purchasePeriods1;
        private List<ESPPPurchasePeriod> purchasePeriods2;

        public AllogeneTests()
            : base(LoginRole.ESPPPlanAdmin, true)
        {
        }

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            security = SecurityFactory.CreateSecurity(CompanyId, SecurityType.CommonStock);
            security.Id = FixtureTemporaryEntities.CreateSecurity(security);
        }

        private void SetUpOfferingPeriods(DateTime startDate)
        {
            plan = EsppFactory.CreateEsppPlan(security.Id, "Allogene_" + StaticRandom.GetString());
            plan.Qualified423Plan = 'Y';
            plan.UseCertentforEligibility = true;
            plan.AllowReset = true;           
            plan.OfferingPeriodDurationMonths = 24;
            plan.OfferingPeriodUnits = "M";
            plan.EnrollmentsRollForward = "Y";
            plan.DiscountRate = 15;
            plan.PurchaseDurationMonths = 6;
            plan.FractionRefund = ESPPPlanPostPurchaseResidualHandling.Refund;
            plan.PurchasesShareLimit = 2000;
            plan.AllowPercentContrib = true;
            plan.PercentContribMin = 1;
            plan.PercentContribMax = 15;
            plan.AllowAmountContrib = false;
            plan.AllowLockoutWithdrawal = true;
            plan.LockoutPriortoPP = 14;
            plan.ShowIncAndDec = "Y";
            plan.MidcycleIncreases = ESPPPlanMidCycleIncrease.NoIncreasesAllowed;
            plan.MidcycleDecreases = ESPPPlanMidCycleDecrease.LimitDecreasesTo;
            plan.MidcycleDecAlllowedTimes = 1;
            plan.AllowWithdrawals = true;
            plan.ParticipantWdContribSuspendOption = ESPPPlanParticpantWdSuspendRefund.Suspend;
            plan.Id = EsppFixtureTemporaryEntities.CreateEsppPlan(plan);

            offeringPeriod1 = EsppFactory.CreateOfferingPeriod(plan, "Allogene-OP1_" + StaticRandom.GetString());
            offeringPeriod1.BeginDate = startDate;
            offeringPeriod1.EndDate = startDate.AddMonths(23);
            offeringPeriod1.Id = EsppFixtureTemporaryEntities.CreateOfferingPeriod(offeringPeriod1);

            offeringPeriod2 = EsppFactory.CreateOfferingPeriod(plan, "Allogene-OP2_" + StaticRandom.GetString());
            offeringPeriod2.BeginDate = startDate.AddMonths(5);
            offeringPeriod2.EndDate = startDate.AddMonths(28);
            offeringPeriod2.Id = EsppFixtureTemporaryEntities.CreateOfferingPeriod(offeringPeriod2);

            purchasePeriods1 = EsppApiClient.GetPurchasePeriodsByOfferingPeriod(offeringPeriod1.Id).OrderBy(pp => pp.BeginDate).ToList();

            enrollmentPeriods1[0] = EsppFactory.CreateEnrollmentPeriod(offeringPeriod1, StaticRandom.GetIntAsString(1000000, 10000000));
            enrollmentPeriods1[0].Description = $"Allogene-OP1-EP1";
            enrollmentPeriods1[0].BeginDate = purchasePeriods1[0].BeginDate.Value;
            enrollmentPeriods1[0].EndDate = purchasePeriods1[0].BeginDate.Value.AddDays(20);
            enrollmentPeriods1[0].Id = EsppFixtureTemporaryEntities.CreateEnrollmentPeriod(offeringPeriod1.Id, enrollmentPeriods1[0]);

            for (int purchasePeriodIndex = 1; purchasePeriodIndex < purchasePeriods1.Count; ++purchasePeriodIndex)
            {
                enrollmentPeriods1[purchasePeriodIndex] = EsppFactory.CreateEnrollmentPeriod(offeringPeriod1, StaticRandom.GetIntAsString(1000000, 10000000));
                enrollmentPeriods1[purchasePeriodIndex].Description = $"Allogene-OP1-EP{purchasePeriodIndex}";
                enrollmentPeriods1[purchasePeriodIndex].BeginDate = purchasePeriods1[purchasePeriodIndex].BeginDate.Value.AddDays(-16);
                enrollmentPeriods1[purchasePeriodIndex].EndDate = purchasePeriods1[purchasePeriodIndex].BeginDate.Value.AddDays(-2);
                enrollmentPeriods1[purchasePeriodIndex].Id = EsppFixtureTemporaryEntities.CreateEnrollmentPeriod(offeringPeriod1.Id, enrollmentPeriods1[purchasePeriodIndex]);
            }

            purchasePeriods2 = EsppApiClient.GetPurchasePeriodsByOfferingPeriod(offeringPeriod2.Id).OrderBy(pp => pp.BeginDate).ToList();

            purchasePeriods2[0].BeginDate = purchasePeriods2[0].BeginDate.Value.AddMonths(2);
            EsppApiClient.SavePurchasePeriod(offeringPeriod2.Id, purchasePeriods2[0]);

            for (int purchasePeriodIndex = 0; purchasePeriodIndex < purchasePeriods2.Count; ++purchasePeriodIndex)
            {
                enrollmentPeriods2[purchasePeriodIndex] = EsppFactory.CreateEnrollmentPeriod(offeringPeriod2, StaticRandom.GetIntAsString(1000000, 10000000));
                enrollmentPeriods2[purchasePeriodIndex].Description = $"Allogene-OP2-EP{purchasePeriodIndex}";
                enrollmentPeriods2[purchasePeriodIndex].BeginDate = purchasePeriods2[purchasePeriodIndex].BeginDate.Value.AddDays(-16);
                enrollmentPeriods2[purchasePeriodIndex].EndDate = purchasePeriods2[purchasePeriodIndex].BeginDate.Value.AddDays(-2);
                enrollmentPeriods2[purchasePeriodIndex].Id = EsppFixtureTemporaryEntities.CreateEnrollmentPeriod(offeringPeriod2.Id, enrollmentPeriods2[purchasePeriodIndex]);
            }

            var upcomingOfferingPeriod = EsppFactory.CreateOfferingPeriod(plan, "Allogene-OP-Upcoming_" + StaticRandom.GetString());
            upcomingOfferingPeriod.BeginDate = startDate.AddYears(5);
            upcomingOfferingPeriod.EndDate = startDate.AddYears(5).AddMonths(23);
            upcomingOfferingPeriod.Id = EsppFixtureTemporaryEntities.CreateOfferingPeriod(upcomingOfferingPeriod);

            var upcomingEnrollmentPeriod = EsppFactory.CreateEnrollmentPeriod(upcomingOfferingPeriod, StaticRandom.GetIntAsString(1000000, 10000000));
            upcomingEnrollmentPeriod.Description = $"Allogene-OP-Upcoming-EP";
            upcomingEnrollmentPeriod.BeginDate = upcomingOfferingPeriod.BeginDate.Value;
            upcomingEnrollmentPeriod.EndDate = upcomingOfferingPeriod.BeginDate.Value.AddDays(20);
            upcomingEnrollmentPeriod.Id = EsppFixtureTemporaryEntities.CreateEnrollmentPeriod(upcomingOfferingPeriod.Id, upcomingEnrollmentPeriod);
        }

        [TestCase(ElectionContributionMethod.Dollar, 100, 50)]
        [TestCase(ElectionContributionMethod.Dollar, 100, 200)]
        [TestCase(ElectionContributionMethod.Percentage, 5, 4)]
        [TestCase(ElectionContributionMethod.Percentage, 5, 10)]
        public void MidCycleElection(ElectionContributionMethod contributionMethod, decimal initialElection, decimal newElection)
        {
            SetUpOfferingPeriods(DateTime.Today.AddMonths(-5));
            Assert.That(DateTime.Today, Is.InRange(enrollmentPeriods1[0].EndDate, purchasePeriods1[0].EndDate));

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var eligibility = EsppFactory.CreateEligibility(equityHolder, offeringPeriod1.Id, enrollmentPeriods1[0].Id, enrollmentPeriods1[0].EnrollmentNumber);
            eligibility.Id = EsppApiClient.CreateEligibility(eligibility).CheckSuccess().CreatedIds.Single();

            var enrollment = EsppFactory.CreateEnrollment(offeringPeriod1, enrollmentPeriods1[0].Id, equityHolder, enrollmentPeriods1[0].BeginDate);
            enrollment.ElectionAmount = initialElection;
            enrollment.ElectionType = contributionMethod;
            enrollment.Id = EsppTestTemporaryEntities.CreateEnrollment(offeringPeriod1.Id, enrollment);

            var enrollmentPage = new EnrollmentProfile(Driver, offeringPeriod1.Id, enrollment.Id, SecuredPage).Load();

            var newMidCycleElectionDialog = enrollmentPage.MidCycleElectionActions.NewMidCycleElection();
            newMidCycleElectionDialog.SelectAppliesToPurchasePeriodById(purchasePeriods1[0].Id);
            newMidCycleElectionDialog.EnterElectionDate(DateTime.Today);
            newMidCycleElectionDialog.SelectEnrollmentChange(ESPPElectionStatus.None);
            newMidCycleElectionDialog.SelectAmountType(contributionMethod);
            newMidCycleElectionDialog.EnterElectionAmount(newElection);
            newMidCycleElectionDialog.Save();

            var expectedPayrollDeduction = contributionMethod == ElectionContributionMethod.Percentage ? $"{newElection}%" : $"${newElection}";
            var row = enrollmentPage.Grid.GetData().AsEnumerable().Single(r => r.DateField("ELECTION DATE") == DateTime.Today);
            Assert.That(row.StringField("PAYROLL DEDUCTION"), Is.EqualTo(expectedPayrollDeduction));

            //var account = TestTemporaryEntities.CreatePortalUser(equityHolder);
            //var portal = new PortalTest(Driver, account);
            //portal.Dashboard.Reload();
        }

        [TestCase(ElectionContributionMethod.Percentage, 10)]
        [TestCase(ElectionContributionMethod.Dollar, 150)]
        public void EnrollmentInFuturePurchasePeriod(ElectionContributionMethod contributionMethod, decimal amount)
        {
            SetUpOfferingPeriods(DateTime.Today.AddMonths(-6).AddDays(7));
            Assert.That(DateTime.Today, Is.InRange(enrollmentPeriods1[1].BeginDate, enrollmentPeriods1[1].EndDate));
            Assert.That(DateTime.Today, Is.LessThan(purchasePeriods1[1].BeginDate));

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var eligibility = EsppFactory.CreateEligibility(equityHolder, offeringPeriod1.Id, enrollmentPeriods1[1].Id, enrollmentPeriods1[1].EnrollmentNumber);
            eligibility.Id = EsppApiClient.CreateEligibility(eligibility).CheckSuccess().CreatedIds.Single();

            var enrollmentsPage = new OfferingPeriodsDetailsEnrollment(Driver, offeringPeriod1.Id, SecuredPage).Load();
            var newEnrollmentDialog = enrollmentsPage.Actions.NewEnrollment();
            newEnrollmentDialog.SelectEnrollmentPeriodById(enrollmentPeriods1[1].Id);
            newEnrollmentDialog.EnterParticipant(equityHolder.EquityHolderCode);
            //newEnrollmentDialog.EnterEnrollmentDate(DateTime.Today);
            newEnrollmentDialog.EnterElectionDate(DateTime.Today);
            newEnrollmentDialog.SelectAmountType(contributionMethod);
            newEnrollmentDialog.EnterAmount(amount);
            newEnrollmentDialog.Save();
        }

        [Test]
        public void EnrollmentRollOver()
        {
            SetUpOfferingPeriods(DateTime.Today.AddMonths(-6).AddDays(-7));
            Assert.That(DateTime.Today, Is.GreaterThan(purchasePeriods1[1].BeginDate));

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var eligibility = EsppFactory.CreateEligibility(equityHolder, offeringPeriod1.Id, enrollmentPeriods1[0].Id, enrollmentPeriods1[0].EnrollmentNumber);
            eligibility.Id = EsppApiClient.CreateEligibility(eligibility).CheckSuccess().CreatedIds.Single();

            var enrollment = EsppFactory.CreateEnrollment(offeringPeriod1, enrollmentPeriods1[0].Id, equityHolder, enrollmentPeriods1[0].BeginDate);
            enrollment.ElectionAmount = 150;
            enrollment.ElectionType = ElectionContributionMethod.Dollar;
            enrollment.Id = EsppTestTemporaryEntities.CreateEnrollment(offeringPeriod1.Id, enrollment);

            var contribution = EsppFactory.CreateContribution(purchasePeriods1[0].Id, equityHolder, enrollmentPeriods1[0].BeginDate.AddDays(1), 100);
            contribution.Id = EsppApiClient.CreateContribution(offeringPeriod1.Id, purchasePeriods1[0].Id, contribution).CreatedId();

            var contributionsPage1 = new OfferingPeriodsPurchasePeriodContributions(Driver, offeringPeriod1.Id, purchasePeriods1[0].Id, SecuredPage).Load();
            contributionsPage1.Actions.NewContribution().Save(equityHolder.EquityHolderCode, purchasePeriods1[0].EndDate.Value.AddDays(-3), ESPPContributionType.LumpSum, 250);

            var contributionsPage2 = new OfferingPeriodsPurchasePeriodContributions(Driver, offeringPeriod1.Id, purchasePeriods1[1].Id, SecuredPage).Load();
            contributionsPage1.Actions.NewContribution().Save(equityHolder.EquityHolderCode, purchasePeriods1[1].BeginDate.Value, ESPPContributionType.LumpSum, 333);
        }

        [Test]
        public void WithdrawFromOfferingPeriod()
        {
            SetUpOfferingPeriods(DateTime.Today.AddMonths(-5));
            Assert.That(DateTime.Today, Is.LessThan(purchasePeriods1[0].EndDate));

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var eligibility = EsppFactory.CreateEligibility(equityHolder, offeringPeriod1.Id, enrollmentPeriods1[0].Id, enrollmentPeriods1[0].EnrollmentNumber);
            eligibility.Id = EsppApiClient.CreateEligibility(eligibility).CheckSuccess().CreatedIds.Single();

            var enrollment = EsppFactory.CreateEnrollment(offeringPeriod1, enrollmentPeriods1[0].Id, equityHolder, enrollmentPeriods1[0].BeginDate);
            enrollment.ElectionAmount = 150;
            enrollment.ElectionType = ElectionContributionMethod.Dollar;
            enrollment.Id = EsppTestTemporaryEntities.CreateEnrollment(offeringPeriod1.Id, enrollment);

            var enrollmentPage = new EnrollmentProfile(Driver, offeringPeriod1.Id, enrollment.Id, SecuredPage).Load();
            var newMidCycleElectionDialog = enrollmentPage.MidCycleElectionActions.NewMidCycleElection();
            newMidCycleElectionDialog.SelectAppliesToPurchasePeriodById(purchasePeriods1[0].Id);
            newMidCycleElectionDialog.EnterElectionDate(DateTime.Today.AddDays(-3));
            newMidCycleElectionDialog.SelectEnrollmentChange(ESPPElectionStatus.WithdrawFromOfferingPeriod);
            newMidCycleElectionDialog.Save();

            Assert.That(enrollmentPage.EnrollmentStatus, Is.EqualTo("Withdraw"));
        }

        [Test]
        public void SuspendContributions()
        {
            SetUpOfferingPeriods(DateTime.Today.AddMonths(-5));
            Assert.That(DateTime.Today, Is.LessThan(purchasePeriods1[0].EndDate));

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var eligibility = EsppFactory.CreateEligibility(equityHolder, offeringPeriod1.Id, enrollmentPeriods1[0].Id, enrollmentPeriods1[0].EnrollmentNumber);
            eligibility.Id = EsppApiClient.CreateEligibility(eligibility).CheckSuccess().CreatedIds.Single();

            var enrollment = EsppFactory.CreateEnrollment(offeringPeriod1, enrollmentPeriods1[0].Id, equityHolder, enrollmentPeriods1[0].BeginDate);
            enrollment.ElectionAmount = 150;
            enrollment.ElectionType = ElectionContributionMethod.Dollar;
            enrollment.Id = EsppTestTemporaryEntities.CreateEnrollment(offeringPeriod1.Id, enrollment);

            var enrollmentPage = new EnrollmentProfile(Driver, offeringPeriod1.Id, enrollment.Id, SecuredPage).Load();
            var newMidCycleElectionDialog = enrollmentPage.MidCycleElectionActions.NewMidCycleElection();
            newMidCycleElectionDialog.SelectAppliesToPurchasePeriodById(purchasePeriods1[0].Id);
            newMidCycleElectionDialog.EnterElectionDate(DateTime.Today.AddDays(-3));
            newMidCycleElectionDialog.SelectEnrollmentChange(ESPPElectionStatus.SuspendPayrollContributions);
            newMidCycleElectionDialog.Save();

            Assert.That(enrollmentPage.EnrollmentStatus, Is.EqualTo("Suspend"));
        }
    }
}
