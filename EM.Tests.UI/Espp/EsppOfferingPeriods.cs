using EM.BusinessLogic.ESPP.Enums;
using EM.BusinessLogic.Securities.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.OfferingPeriods;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Settings.Plans;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Espp
{
    [Category(TestCategory.BamlAndNonBaml)]
    public class EsppOfferingPeriods : BaseDiabloTest
    {
        public EsppOfferingPeriods()
            : base(LoginRole.ESPPPlanAdmin, true)
        {
        }

        [Test]
        [Priority(1)]
        public void EsppOfferingPeriodAddEnrollmentPeriod_TC28774()
        {
            var offeringPeriodNumber = GetNextName();
            var begindDate = new DateTime(2018, 10, 1);
            var endDate = begindDate.AddDays(1);
            var enrollmentPeriodNumber = StaticRandom.GetInt(100000, 1000000);
            var description = GetNextName();

            var security = SecurityFactory.CreateSecurity(CompanyId, SecurityType.CommonStock);
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            var plan = EsppFactory.CreateEsppPlan(security.Id);
            plan.Id = EsppTestTemporaryEntities.CreateEsppPlan(plan);

            var offeringPeriod = EsppFactory.CreateOfferingPeriod(plan);
            offeringPeriod.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod);
            var enrollmentPeriods = new OfferingPeriodsDetailsEnrollmentPeriods(Driver, offeringPeriod.Id, SecuredPage);

            enrollmentPeriods.Load();
            var modal = enrollmentPeriods.Actions.NewEnrollmentPeriod();
            modal.EnterEnrollmentPeriodNumber(enrollmentPeriodNumber);
            modal.EnterOpenDate(begindDate);
            modal.EnterCloseDate(endDate);
            modal.EnterDescription(description);
            var list = modal.Save();

            Assert.That(list.Grid.Count, Is.EqualTo(1));
            var row = list.Grid.GetRow(0);
            Assert.That(row[OfferingPeriodsDetailsEnrollmentPeriods.Column.EnrollmentPeriodNumber], Is.EqualTo(enrollmentPeriodNumber.ToString()));
            Assert.That(row[OfferingPeriodsDetailsEnrollmentPeriods.Column.Description], Is.EqualTo(description));
        }

        [Test]
        [Priority(1)]
        public void EsppOfferingPeriodEnrollmentProfileHasFractionalResidualHandlingOption_TC33941()
        {
            var security = SecurityFactory.CreateSecurity(CompanyId, SecurityType.CommonStock);
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            var plan = EsppFactory.CreateEsppPlan(security.Id);
            plan.Id = EsppTestTemporaryEntities.CreateEsppPlan(plan);

            var offeringPeriod = EsppFactory.CreateOfferingPeriod(plan);
            offeringPeriod.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod);

            var enrollmentPeriod = EsppFactory.CreateEnrollmentPeriod(offeringPeriod, GetNextName());
            enrollmentPeriod.Id = EsppTestTemporaryEntities.CreateEnrollmentPeriod(offeringPeriod.Id, enrollmentPeriod);

            var enrollment = EsppFactory.CreateEnrollment(offeringPeriod, enrollmentPeriod.Id, FixtureEntityBin.EquityHolder.BusinessObject);
            enrollment.Id = EsppTestTemporaryEntities.CreateEnrollment(offeringPeriod.Id, enrollment);
            var enrollmentProfile = new EnrollmentProfile(Driver, offeringPeriod.Id, enrollment.Id, SecuredPage);

            enrollmentProfile.Load();
            Assert.That(enrollmentProfile.LimitResidualHandlingOptions, Does.Contain("Refund").And.Contain("Carry-Forward to next Purchase"));
            Assert.That(enrollmentProfile.FractionalResidualHandlingOptions, Does.Contain("Refund").And.Contain("Carry-Forward to next Purchase"));
        }

        [Test]
        [Priority(2)]
        public void EsppOfferingPeriodsDetailPage_TC29079()
        {
            var security = SecurityFactory.CreateSecurity(CompanyId, SecurityType.CommonStock);
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            var plan = EsppFactory.CreateEsppPlan(security.Id);
            plan.Id = EsppTestTemporaryEntities.CreateEsppPlan(plan);

            var offeringPeriod = EsppFactory.CreateOfferingPeriod(plan);
            offeringPeriod.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod);

            var filter = new Dictionary<string, string[]>()
            {
                { OfferingPeriodsList.Column.OfferingPeriodNumber, new[] { offeringPeriod.OfferingPeriodNumber }},
                { OfferingPeriodsList.Column.PlanName, new[] { offeringPeriod.Plan.PlanName }},
            };

            OfferingPeriodsList.Reload();
            OfferingPeriodsList.Grid.FilterReset(filter);
            OfferingPeriodsList.Grid.ClickRowWhere(OfferingPeriodsList.Column.OfferingPeriodNumber, offeringPeriod.OfferingPeriodNumber);
            var page = new OfferingPeriodsDetailsProfile(Driver).Load();
            Assert.That(page.Plan, Is.EqualTo(offeringPeriod.Plan.PlanName));
        }

        [Priority(2)]
        [Test]
        public void EsppFmvShouldBeZeroForFutureDate_TC33316()
        {
            var beginDate = DateTime.Today.AddDays(1);

            var security = SecurityFactory.CreateSecurity(CompanyId, SecurityType.CommonStock);
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            var plan = EsppFactory.CreateEsppPlan(security.Id);
            plan.Id = EsppTestTemporaryEntities.CreateEsppPlan(plan);

            NewOfferingPeriodProfile.Reload();
            NewOfferingPeriodProfile.SelectPlan(plan.PlanName);
            NewOfferingPeriodProfile.EnterBeginDate(beginDate);
            Assert.That(NewOfferingPeriodProfile.FmvOnBeginDateAsDecimal, Is.Zero);
        }

        [Test]
        [Priority(2)]
        public void EsppPurchasePeriodOnceApprovedBeginEndDateShouldBeGrayedOut_TC33315()
        {
            // Create Security (SOA)
            var security = SecurityFactory.CreateSecurity(CompanyId, SecurityType.CommonStock);
            security.SecurityName = GetNextName();
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            // Create EquityHolder (SOA)
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create ESPPPlan (ESPP Plan Admin)
            var plan = EsppFactory.CreateEsppPlan(security.Id, GetNextName());
            plan.Id = EsppTestTemporaryEntities.CreateEsppPlan(plan);

            // Create OfferingPeriod (ESPP Plan Admin)
            var offeringPeriod = EsppFactory.CreateOfferingPeriod(plan, GetNextName());
            offeringPeriod.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod);
            var purchasePeriod = EsppTestTemporaryEntities.ApiClient.GetPurchasePeriodsByOfferingPeriod(offeringPeriod.Id).First();

            // Create EnrollmentPeriod (ESPP Plan Admin)
            var enrollmentPeriod = EsppFactory.CreateEnrollmentPeriod(offeringPeriod, GetNextName());
            enrollmentPeriod.Id = EsppTestTemporaryEntities.CreateEnrollmentPeriod(offeringPeriod.Id, enrollmentPeriod);

            // Create an upcoming EnrollmentPeriod (ESPP Plan Admin)
            EsppTestTemporaryEntities.CreateUpcomingOfferingPeriodWithEnrollmentPeriod(plan, offeringPeriod);

            // Create Enrollment (ESPP Plan Admin)
            var enrollment = EsppFactory.CreateEnrollment(offeringPeriod, enrollmentPeriod.Id, equityHolder);
            enrollment.Id = EsppTestTemporaryEntities.CreateEnrollment(offeringPeriod.Id, enrollment);

            // Create Contribution (ESPP Plan Admin)
            var contribution = EsppFactory.CreateContribution(purchasePeriod.Id, equityHolder, purchasePeriod.BeginDate.Value);
            contribution.Id = EsppTestTemporaryEntities.CreateContribution(offeringPeriod.Id, purchasePeriod.Id, contribution);

            // The purchase must be deleted before the contributions used in it
            EsppTestTemporaryEntities.QueueDisposal(() => EsppTestTemporaryEntities.ApiClient.DeleteEntirePurchase(purchasePeriod.Id).CheckSuccess());

            // Create Page Objects
            var purchasePeriodProfile = new OfferingPeriodsPurchasePeriodProfile(Driver, offeringPeriod.Id, purchasePeriod.Id, SecuredPage);
            var purchasePeriodPurchases = new OfferingPeriodsPurchasePeriodPurchases(Driver, offeringPeriod.Id, purchasePeriod.Id, SecuredPage);

            // Run test
            purchasePeriodProfile.Load();
            Assert.That(purchasePeriodProfile.BeginDateReadOnly, Is.False);
            Assert.That(purchasePeriodProfile.EndDateReadOnly, Is.False);
            Assert.That(purchasePeriodProfile.PurchaseDateReadOnly, Is.False);
            //Assert.That(purchasePeriodProfile.SettlementDateReadOnly, Is.False);

            var date = offeringPeriod.BeginDate.Value.AddDays((int)offeringPeriod.OfferingPeriodDuration.Value);

            purchasePeriodPurchases.Load();
            purchasePeriodPurchases.Actions.PreviewPurchase().Preview(date, date, 100);
            purchasePeriodPurchases.Actions.ApproveProcessPurchase();

            purchasePeriodProfile.Load();
            Assert.That(purchasePeriodProfile.BeginDateReadOnly, Is.True);
            Assert.That(purchasePeriodProfile.EndDateReadOnly, Is.True);
            Assert.That(purchasePeriodProfile.PurchaseDateReadOnly, Is.True);
            //Assert.That(purchasePeriodProfile.SettlementDateReadOnly, Is.True);
        }

        [Test]
        [Priority(2)]
        public void EsppOfferingPeriodCreateShouldSeeEnrollmentPeriodsEnrollmentPurchasePeriodTabs_TC33317()
        {
            var offeringPeriodNumber = GetNextName();
            var begindDate = new DateTime(2018, 10, 1);

            var security = SecurityFactory.CreateSecurity(CompanyId, SecurityType.CommonStock);
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            var plan = EsppFactory.CreateEsppPlan(security.Id);
            plan.Id = EsppTestTemporaryEntities.CreateEsppPlan(plan);

            NewOfferingPeriodProfile.Reload();
            NewOfferingPeriodProfile.SelectPlan(plan.PlanName);
            NewOfferingPeriodProfile.SelectOfferingPeriodNumber(offeringPeriodNumber);
            NewOfferingPeriodProfile.EnterBeginDate(begindDate);
            var offeringPeriodsDetailsProfile = NewOfferingPeriodProfile.Actions.SaveExpectingProfile();

            Assert.Multiple(() =>
            {
                Assert.That(OfferingPeriodDetailsTabBar.EnrollmentPeriodDisplayed);
                Assert.That(OfferingPeriodDetailsTabBar.EnrollmentDisplayed);
                Assert.That(OfferingPeriodDetailsTabBar.PurchasePeriodDisplayed);
            });
        }

        [Test]
        [Priority(1)]
        public void EsppOfferingPeriodShouldBeGreaterThanPurchaseDuration_TC33909()
        {
            var planName = GetNextName();
            var planNumber = StaticRandom.GetInt(1000, 100000);
            var planEffectiveOn = DateTime.Today;
            var planExpiresOn = DateTime.Today.AddDays(1);
            var discountRate = 1;
            var offeringDuration = 3;
            var purchasePeriodDuration = 6;
            var securityName = FixtureEntityBin.Security.BusinessObject.SecurityName;

            NewEsppPlanProfile.Load();
            NewEsppPlanProfile.EnterPlanName(planName);
            NewEsppPlanProfile.EnterPlanNumber(planNumber);
            NewEsppPlanProfile.SelectSecurity(securityName);
            NewEsppPlanProfile.EnterEffectiveOn(planEffectiveOn);
            NewEsppPlanProfile.EnterExpiresOn(planExpiresOn);
            NewEsppPlanProfile.EnterOfferingDuration(offeringDuration);
            NewEsppPlanProfile.EnterDiscountRate(discountRate);
            NewEsppPlanProfile.EnterPurchasePeriodDuration(purchasePeriodDuration);

            Assert.That(NewEsppPlanProfile.PurchasePeriodDurationFlagged, "PurchasePeriodDurationFlagged");
        }

        [Test]
        [Priority(1)]
        public void EsppOfferingPeriodCreate_TC33913()
        {
            var offeringPeriodNumber = GetNextName();
            var begindDate = new DateTime(2018, 10, 1);

            var security = SecurityFactory.CreateSecurity(CompanyId, SecurityType.CommonStock);
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            var plan = EsppFactory.CreateEsppPlan(security.Id);
            plan.Id = EsppTestTemporaryEntities.CreateEsppPlan(plan);

            NewOfferingPeriodProfile.Reload();
            NewOfferingPeriodProfile.SelectPlan(plan.PlanName);
            NewOfferingPeriodProfile.SelectOfferingPeriodNumber(offeringPeriodNumber);
            NewOfferingPeriodProfile.EnterBeginDate(begindDate);
            var offeringPeriodsDetailsProfile = NewOfferingPeriodProfile.Actions.SaveExpectingProfile();

            Assert.Multiple(() =>
            {
                Assert.That(offeringPeriodsDetailsProfile.Plan, Is.EqualTo(plan.PlanName));
                Assert.That(offeringPeriodsDetailsProfile.OfferingPeriodNumber, Is.EqualTo(offeringPeriodNumber));
                Assert.That(offeringPeriodsDetailsProfile.BeginDateAsDateTime, Is.EqualTo(begindDate));
            });
        }

        [Test]
        [Priority(2)]
        public void EsppOfferingPeriodPurchasePeriodListColumns_TC33319()
        {
            var expected = new[]
            {
                OfferingPeriodsDetailPurchasePeriods.Column.PurchasePeriodNumber,
                OfferingPeriodsDetailPurchasePeriods.Column.BaginDate,
                OfferingPeriodsDetailPurchasePeriods.Column.EndDate,
                OfferingPeriodsDetailPurchasePeriods.Column.PurchaseDate,
                OfferingPeriodsDetailPurchasePeriods.Column.PurchasePrice,
                OfferingPeriodsDetailPurchasePeriods.Column.PurchasesShares,
                OfferingPeriodsDetailPurchasePeriods.Column.PurchaseTotal,
                OfferingPeriodsDetailPurchasePeriods.Column.ResetDate,
                OfferingPeriodsDetailPurchasePeriods.Column.ResetToOPNumber
            };

            var security = SecurityFactory.CreateSecurity(CompanyId, SecurityType.CommonStock);
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            var plan = EsppFactory.CreateEsppPlan(security.Id);
            plan.Id = EsppTestTemporaryEntities.CreateEsppPlan(plan);

            var offeringPeriod = EsppFactory.CreateOfferingPeriod(plan);
            offeringPeriod.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod);

            var purchasePeriods = new OfferingPeriodsDetailPurchasePeriods(Driver, offeringPeriod.Id, SecuredPage);
            purchasePeriods.Load();
            Assert.That(purchasePeriods.Grid.Headers, Is.EquivalentTo(expected));
        }

        [Test]
        [Priority(2)]
        public void EsppOfferingPeriodFMVShouldShowAsCurrency_TC33938()
        {
            var price = 10;
            var beginDate = DateTime.Today.AddMonths(-20);
            var endDate = DateTime.Today.AddMonths(-8);

            var security = SecurityFactory.CreateSecurity(CompanyId, SecurityType.CommonStock);
            //security.AddMarketPrices(DateTime.Today.AddYears(-10).AddMonths(1), 40, price);
            security.AddMarketPrices(beginDate.AddDays(10), 20, price);
            security.AddMarketPrices(endDate.AddDays(10), 20, price);
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            var plan = EsppFactory.CreateEsppPlan(security.Id);
            plan.Id = EsppTestTemporaryEntities.CreateEsppPlan(plan);

            var offeringPeriod = EsppFactory.CreateOfferingPeriod(plan);
            offeringPeriod.BeginDate = beginDate;
            offeringPeriod.EndDate = endDate;
            offeringPeriod.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod);

            var offeringPeriodsDetailsProfile = new OfferingPeriodsDetailsProfile(Driver, offeringPeriod.Id, SecuredPage);
            offeringPeriodsDetailsProfile.Load();
            Assert.That(offeringPeriodsDetailsProfile.FmvOnBeginDate, Is.EqualTo(offeringPeriod.FairMarketValueAtGrant.Value.ToString("N")));

            var purchasePeriods = EsppTestTemporaryEntities.ApiClient.GetPurchasePeriodsByOfferingPeriod(offeringPeriod.Id);
            foreach (var id in purchasePeriods.Select(x => x.Id))
            {
                var purchasePeriodProfile = new OfferingPeriodsPurchasePeriodProfile(Driver, offeringPeriod.Id, id, SecuredPage);
                purchasePeriodProfile.Load();
                Assert.That(purchasePeriodProfile.FmvOnBeginDate, Is.EqualTo(price.ToString("N")));
                Assert.That(purchasePeriodProfile.FmvOnPurchaseDate, Is.EqualTo(price.ToString("N")));
            }
        }

        [Test] // TODO consider joining with TC35775
        [Priority(2)]
        public void EsppOfferingPeriodElectionSettings_TC35457()
        {
            var security = FixtureEntityBin.Security.BusinessObject;

            var plan = EsppFactory.CreateEsppPlan(security.Id);
            plan.Id = EsppTestTemporaryEntities.CreateEsppPlan(plan);

            var offeringPeriod = EsppFactory.CreateOfferingPeriod(plan);
            offeringPeriod.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod);

            var electionSettings = new OfferingPeriodsDetailsElectionSettings(Driver, offeringPeriod.Id, SecuredPage);

            electionSettings.Load();
            electionSettings.SelectParticipantWithdrawalContributionSuspend(ESPPPlanParticpantWdSuspendRefund.withdrawBeforeXDays);
            electionSettings.EnterWithdrawDays(0);
            electionSettings.Actions.SaveExpectingError();

            var alerts = Alert.GetAlerts(Driver);
            Assert.That(alerts, Has.Exactly(2).Items.And.All.Matches<Alert>(a => a.IsError));
            Assert.That(alerts, Has.One.Matches<Alert>(a => a.MessageText == "The numbers of days before which the participant withdraws should be greater than or equal to 1."));
        }

        [Test]
        [Priority(2)]
        public void EsppPlanElectionSettings_TC35775()
        {
            var security = FixtureEntityBin.Security.BusinessObject;

            var plan = EsppFactory.CreateEsppPlan(security.Id);
            plan.Id = EsppTestTemporaryEntities.CreateEsppPlan(plan);

            var offeringPeriod = EsppFactory.CreateOfferingPeriod(plan);
            offeringPeriod.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod);

            var electionSettings = new OfferingPeriodsDetailsElectionSettings(Driver, offeringPeriod.Id, SecuredPage);

            electionSettings.Load();
            electionSettings.SelectParticipantWithdrawalContributionSuspend(ESPPPlanParticpantWdSuspendRefund.Withdraw);
            electionSettings.Actions.Save();
            Assert.That(new Alert(Driver).IsSuccess);
            Assert.That(new Alert(Driver).MessageText, Is.EqualTo("Saved Successfully."));

            electionSettings.SelectParticipantWithdrawalContributionSuspend(ESPPPlanParticpantWdSuspendRefund.withdrawBeforeXDays);
            electionSettings.Actions.SaveExpectingError();

            var alerts = Alert.GetAlerts(Driver);
            Assert.That(alerts, Has.Exactly(2).Items.And.All.Matches<Alert>(a => a.IsError));
            Assert.That(alerts, Has.One.Matches<Alert>(a => a.MessageText == "The numbers of days before which the participant withdraws should be greater than or equal to 1."));

            electionSettings.EnterWithdrawDays(1);
            electionSettings.Actions.Save();
            Assert.That(new Alert(Driver).IsSuccess);
            Assert.That(new Alert(Driver).MessageText, Is.EqualTo("Saved Successfully."));
        }

        [Test]
        [Priority(2)]
        public void EsppWithdrawLongOfferingPeriodName_TC37783_TC37784()
        {
            var security = FixtureEntityBin.Security.BusinessObject;
            var equityHolder = FixtureEntityBin.EquityHolder.BusinessObject;

            var plan = EsppFactory.CreateEsppPlan(security.Id);
            plan.Id = EsppTestTemporaryEntities.CreateEsppPlan(plan);

            var offeringPeriod = EsppFactory.CreateOfferingPeriod(plan);
            offeringPeriod.OfferingPeriodNumber = StaticRandom.GetLowercaseLatinLetters(50);
            offeringPeriod.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod);

            var enrollmentPeriod = EsppFactory.CreateEnrollmentPeriod(offeringPeriod, GetNextName());
            enrollmentPeriod.EndDate = enrollmentPeriod.BeginDate.AddMonths(1);
            enrollmentPeriod.Id = EsppTestTemporaryEntities.CreateEnrollmentPeriod(offeringPeriod.Id, enrollmentPeriod);

            var enrollment = EsppFactory.CreateEnrollment(offeringPeriod, enrollmentPeriod.Id, equityHolder);
            enrollment.Id = EsppTestTemporaryEntities.CreateEnrollment(offeringPeriod.Id, enrollment);

            var electionSettings = new EnrollmentProfile(Driver, offeringPeriod.Id, enrollment.Id, SecuredPage);

            electionSettings.Load();
            var modal = electionSettings.MidCycleElectionActions.NewMidCycleElection();
            modal.SelectAppliesToFirstPurchasePeriod();
            modal.EnterElectionDate(enrollmentPeriod.EndDate.AddDays(3));
            modal.SelectEnrollmentChange("Withdraw from Offering Period");
            modal.RefundContribution.Select();
            modal.Save();
        }

        [Test]
        [Priority(2)]
        public void DontAllowToEndEnrollmentPeriodOnPurchaseDate_TC32125()
        {
            var security = FixtureEntityBin.Security.BusinessObject;

            var plan = EsppFactory.CreateEsppPlan(security.Id);
            plan.Id = EsppTestTemporaryEntities.CreateEsppPlan(plan);

            var offeringPeriod = EsppFactory.CreateOfferingPeriod(plan);
            offeringPeriod.OfferingPeriodNumber = GetNextName();
            offeringPeriod.OfferingPeriodUnits = "D";
            offeringPeriod.OfferingPeriodDuration = 90;
            offeringPeriod.PurchasePeriodDuration = 90;
            offeringPeriod.BeginDate = DateTime.SpecifyKind(DateTime.Today, DateTimeKind.Unspecified);
            offeringPeriod.EndDate = offeringPeriod.BeginDate.Value.AddDays(120);
            offeringPeriod.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod);

            var purchasePeriod = EsppApiClient.GetPurchasePeriodsByOfferingPeriod(offeringPeriod.Id).Single();

            var enrollmentPeriodsPage = new OfferingPeriodsDetailsEnrollmentPeriods(Driver, offeringPeriod.Id, SecuredPage).Load();
            var newEnrollmentPeriodDialog = enrollmentPeriodsPage.Actions.NewEnrollmentPeriod();
            newEnrollmentPeriodDialog.EnterEnrollmentPeriodNumber(StaticRandom.GetDigits(8));
            newEnrollmentPeriodDialog.EnterOpenDate(offeringPeriod.BeginDate.Value);
            newEnrollmentPeriodDialog.EnterCloseDate(purchasePeriod.EndDate.Value);
            newEnrollmentPeriodDialog.EnterDescription(StaticRandom.GetString());
            var alert = newEnrollmentPeriodDialog.SaveExpectingAlert();
            Assert.That(alert.MessageText, Is.EqualTo("Close Date cannot be Purchase Period End Date."));
        }

        [Test]
        [Priority(2)]
        public void DontAllowEnrollmentOnPurchaseDate_TC32125()
        {
            var enrollmentPeriodNumber = StaticRandom.GetDigits(8);
            var offeringPeriodBeginDate = DateTime.SpecifyKind(DateTime.Today, DateTimeKind.Unspecified);

            var security = FixtureEntityBin.Security.BusinessObject;
            var equityHolder = FixtureEntityBin.EquityHolder.BusinessObject;

            var plan = EsppFactory.CreateEsppPlan(security.Id);
            plan.Id = EsppTestTemporaryEntities.CreateEsppPlan(plan);

            var offeringPeriod = EsppFactory.CreateOfferingPeriod(plan);
            offeringPeriod.OfferingPeriodNumber = GetNextName();
            offeringPeriod.OfferingPeriodUnits = "M";
            offeringPeriod.OfferingPeriodDuration = 3;
            offeringPeriod.PurchasePeriodDuration = 3;
            offeringPeriod.BeginDate = offeringPeriodBeginDate;
            offeringPeriod.EndDate = offeringPeriodBeginDate.AddMonths(8);
            offeringPeriod.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod);

            var purchasePeriod = EsppApiClient.GetPurchasePeriodsByOfferingPeriod(offeringPeriod.Id).Single();

            var enrollmentPeriodsPage = new OfferingPeriodsDetailsEnrollmentPeriods(Driver, offeringPeriod.Id, SecuredPage).Load();
            var newEnrollmentPeriodDialog = enrollmentPeriodsPage.Actions.NewEnrollmentPeriod();
            newEnrollmentPeriodDialog.EnterEnrollmentPeriodNumber(enrollmentPeriodNumber);
            newEnrollmentPeriodDialog.EnterOpenDate(offeringPeriod.BeginDate.Value);
            newEnrollmentPeriodDialog.EnterCloseDate(purchasePeriod.PurchaseDate.Value.AddMonths(1));
            newEnrollmentPeriodDialog.EnterDescription(StaticRandom.GetString());
            newEnrollmentPeriodDialog.Save();

            var enrollmentsPage = new OfferingPeriodsDetailsEnrollment(Driver, offeringPeriod.Id, SecuredPage).Load();
            var newEnrollmentDialog = enrollmentsPage.Actions.NewEnrollment();
            newEnrollmentDialog.SelectEnrollmentPeriodByNumber(enrollmentPeriodNumber);
            newEnrollmentDialog.EnterParticipant(equityHolder.EquityHolderCode);
            //newEnrollmentDialog.EnterEnrollmentDate(purchasePeriod.PurchaseDate.Value);
            newEnrollmentDialog.EnterElectionDate(purchasePeriod.PurchaseDate.Value);
            newEnrollmentDialog.SelectAmountType(ElectionContributionMethod.Percentage);
            newEnrollmentDialog.EnterAmount(3);
            var alert = newEnrollmentDialog.SaveExpectingAlert();
            Assume.That(alert.IsError, "The alert must contain an error message. Bug 30777: IS4392 ESPP- Unexpected Error when attempting to activate OP");
        }

        [Test]
        [Priority(2)]
        public void DontAllowMidcycleElectionOnPurchaseDate_TC32125()
        {
            var enrollmentPeriodNumber = StaticRandom.GetDigits(8);
            var offeringPeriodBeginDate = DateTime.SpecifyKind(DateTime.Today, DateTimeKind.Unspecified);
            var enrollmentDate = offeringPeriodBeginDate.AddDays(15);

            var security = FixtureEntityBin.Security.BusinessObject;
            var equityHolder = FixtureEntityBin.EquityHolder.BusinessObject;

            var plan = EsppFactory.CreateEsppPlan(security.Id);
            plan.Id = EsppTestTemporaryEntities.CreateEsppPlan(plan);

            var offeringPeriod = EsppFactory.CreateOfferingPeriod(plan);
            offeringPeriod.OfferingPeriodNumber = GetNextName();
            offeringPeriod.OfferingPeriodUnits = "M";
            offeringPeriod.OfferingPeriodDuration = 6;
            offeringPeriod.PurchasePeriodDuration = 6;
            offeringPeriod.BeginDate = offeringPeriodBeginDate;
            offeringPeriod.EndDate = offeringPeriodBeginDate.AddMonths(8);
            offeringPeriod.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod);

            var purchasePeriod = EsppApiClient.GetPurchasePeriodsByOfferingPeriod(offeringPeriod.Id).Single();

            var enrollmentPeriodsPage = new OfferingPeriodsDetailsEnrollmentPeriods(Driver, offeringPeriod.Id, SecuredPage).Load();
            var newEnrollmentPeriodDialog = enrollmentPeriodsPage.Actions.NewEnrollmentPeriod();
            newEnrollmentPeriodDialog.EnterEnrollmentPeriodNumber(enrollmentPeriodNumber);
            newEnrollmentPeriodDialog.EnterOpenDate(offeringPeriod.BeginDate.Value);
            newEnrollmentPeriodDialog.EnterCloseDate(offeringPeriod.BeginDate.Value.AddMonths(1));
            newEnrollmentPeriodDialog.EnterDescription(StaticRandom.GetString());
            newEnrollmentPeriodDialog.Save();

            var enrollmentsPage = new OfferingPeriodsDetailsEnrollment(Driver, offeringPeriod.Id, SecuredPage).Load();
            var newEnrollmentDialog = enrollmentsPage.Actions.NewEnrollment();
            newEnrollmentDialog.SelectEnrollmentPeriodByNumber(enrollmentPeriodNumber);
            newEnrollmentDialog.EnterParticipant(equityHolder.EquityHolderCode);
            //newEnrollmentDialog.EnterEnrollmentDate(enrollmentDate);
            newEnrollmentDialog.EnterElectionDate(enrollmentDate);
            newEnrollmentDialog.SelectAmountType(ElectionContributionMethod.Dollar);
            newEnrollmentDialog.EnterAmount(10);
            var enrollmentPage = newEnrollmentDialog.Save().Open(0);

            var newMidCycleElectionDialog = enrollmentPage.MidCycleElectionActions.NewMidCycleElection();
            newMidCycleElectionDialog.SelectAppliesToPurchasePeriodById(purchasePeriod.Id);
            newMidCycleElectionDialog.EnterElectionDate(offeringPeriod.EndDate.Value);
            newMidCycleElectionDialog.SelectEnrollmentChange("Election Changes");
            newMidCycleElectionDialog.SelectAmountType(ElectionContributionMethod.Percentage);
            newMidCycleElectionDialog.EnterElectionAmount(10);
            var alert = newMidCycleElectionDialog.SaveExpectingAlert();
            Assume.That(alert.IsError, "The alert must contain an error message. Bug 30777: IS4392 ESPP- Unexpected Error when attempting to activate OP");
        }

        [Test]
        [Priority(2)]
        public void MidcycleElectionDateValidation()
        {
            var security = FixtureEntityBin.Security.BusinessObject;
            var equityHolder = FixtureEntityBin.EquityHolder.BusinessObject;

            var plan = EsppFactory.CreateEsppPlan(security.Id);
            plan.Id = EsppTestTemporaryEntities.CreateEsppPlan(plan);

            var offeringPeriod = EsppFactory.CreateOfferingPeriod(plan);
            offeringPeriod.OfferingPeriodNumber = GetNextName();
            offeringPeriod.OfferingPeriodUnits = "M";
            offeringPeriod.OfferingPeriodDuration = 6;
            offeringPeriod.PurchasePeriodDuration = 6;
            offeringPeriod.BeginDate = DateTime.SpecifyKind(DateTime.Today, DateTimeKind.Unspecified);
            offeringPeriod.EndDate = offeringPeriod.BeginDate.Value.AddMonths(8);
            offeringPeriod.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod);

            var purchasePeriod = EsppApiClient.GetPurchasePeriodsByOfferingPeriod(offeringPeriod.Id).Single();

            var enrollmentPeriod = EsppFactory.CreateEnrollmentPeriod(offeringPeriod, GetNextName());
            enrollmentPeriod.BeginDate = offeringPeriod.BeginDate.Value;
            enrollmentPeriod.EndDate = offeringPeriod.BeginDate.Value.AddMonths(1);
            enrollmentPeriod.Id = EsppTestTemporaryEntities.CreateEnrollmentPeriod(offeringPeriod.Id, enrollmentPeriod);

            var enrollment = EsppFactory.CreateEnrollment(offeringPeriod, enrollmentPeriod.Id, equityHolder);
            enrollment.AsOfDate = enrollmentPeriod.BeginDate;
            enrollment.Id = EsppTestTemporaryEntities.CreateEnrollment(offeringPeriod.Id, enrollment);

            var enrollmentPage = new EnrollmentProfile(Driver, offeringPeriod.Id, enrollment.Id, SecuredPage).Load();

            // See Bug 39033: ESPP UX - Midcycle election date validation not working correctly

            var newMidCycleElectionDialog = enrollmentPage.MidCycleElectionActions.NewMidCycleElection();
            newMidCycleElectionDialog.SelectAppliesToFirstPurchasePeriod();
            newMidCycleElectionDialog.EnterElectionDate(enrollmentPeriod.EndDate);
            newMidCycleElectionDialog.SelectEnrollmentChange("Election Changes");
            newMidCycleElectionDialog.SelectAmountType(ElectionContributionMethod.Percentage);
            newMidCycleElectionDialog.EnterElectionAmount(1);
            var alert = newMidCycleElectionDialog.SaveExpectingAlert();
            Assert.That(alert.IsError, "Mid-cycle election shouldn't be allowed until after the enrollment period");

            newMidCycleElectionDialog.EnterElectionDate(enrollmentPeriod.EndDate.AddDays(1));
            newMidCycleElectionDialog.Save();

            enrollmentPage.Reload();
            newMidCycleElectionDialog = enrollmentPage.MidCycleElectionActions.NewMidCycleElection();
            newMidCycleElectionDialog.SelectAppliesToFirstPurchasePeriod();
            newMidCycleElectionDialog.EnterElectionDate(purchasePeriod.EndDate.Value.AddDays(1));
            newMidCycleElectionDialog.SelectEnrollmentChange("Election Changes");
            newMidCycleElectionDialog.SelectAmountType(ElectionContributionMethod.Percentage);
            newMidCycleElectionDialog.EnterElectionAmount(1);
            alert = newMidCycleElectionDialog.SaveExpectingAlert();
            Assert.That(alert.IsError, "Mid-cycle election shouldn't be allowed after the purchase period");

            newMidCycleElectionDialog.EnterElectionDate(purchasePeriod.EndDate.Value);
            newMidCycleElectionDialog.Save();
        }

        [Test]
        [Priority(2)]
        public void NewEnrollmentDateValidation_TC33676()
        {
            var enrollmentPeriodNumber = StaticRandom.GetDigits(8);
            var offeringPeriodBeginDate = DateTime.SpecifyKind(DateTime.Today, DateTimeKind.Unspecified);
            var offeringPeriodEndDate = offeringPeriodBeginDate.AddMonths(6);
            var enrollmentPeriodBeginDate = offeringPeriodBeginDate.AddMonths(-4);
            var enrollmentPeriodEndDate = offeringPeriodBeginDate.AddMonths(-2);

            var security = FixtureEntityBin.Security.BusinessObject;
            var equityHolder = FixtureEntityBin.EquityHolder.BusinessObject;

            var plan = EsppFactory.CreateEsppPlan(security.Id);
            plan.Id = EsppTestTemporaryEntities.CreateEsppPlan(plan);

            var offeringPeriod = EsppFactory.CreateOfferingPeriod(plan);
            offeringPeriod.OfferingPeriodNumber = GetNextName();
            offeringPeriod.OfferingPeriodUnits = "M";
            offeringPeriod.OfferingPeriodDuration = 3;
            offeringPeriod.PurchasePeriodDuration = 3;
            offeringPeriod.BeginDate = offeringPeriodBeginDate;
            offeringPeriod.EndDate = offeringPeriodEndDate;
            offeringPeriod.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod);

            var enrollmentPeriodsPage = new OfferingPeriodsDetailsEnrollmentPeriods(Driver, offeringPeriod.Id, SecuredPage).Load();
            var newEnrollmentPeriodDialog = enrollmentPeriodsPage.Actions.NewEnrollmentPeriod();
            newEnrollmentPeriodDialog.EnterEnrollmentPeriodNumber(enrollmentPeriodNumber);
            newEnrollmentPeriodDialog.EnterOpenDate(enrollmentPeriodBeginDate);
            newEnrollmentPeriodDialog.EnterCloseDate(enrollmentPeriodEndDate);
            newEnrollmentPeriodDialog.EnterDescription(StaticRandom.GetString());
            newEnrollmentPeriodDialog.Save();

            var enrollmentsPage = new OfferingPeriodsDetailsEnrollment(Driver, offeringPeriod.Id, SecuredPage).Load();
            var newEnrollmentDialog = enrollmentsPage.Actions.NewEnrollment();
            newEnrollmentDialog.SelectEnrollmentPeriodByNumber(enrollmentPeriodNumber);
            newEnrollmentDialog.EnterParticipant(equityHolder.EquityHolderCode);
            newEnrollmentDialog.SelectAmountType(ElectionContributionMethod.Percentage);
            newEnrollmentDialog.EnterAmount(1);

            /*newEnrollmentDialog.EnterEnrollmentDate(offeringPeriodBeginDate.AddDays(-1));
            newEnrollmentDialog.EnterElectionDate(enrollmentPeriodBeginDate);
            var alert = newEnrollmentDialog.SaveExpectingAlert();
            Assert.That(alert.MessageText, Does.StartWith("The Enrollment Date should be between "));
            alert.Close();

            newEnrollmentDialog.EnterEnrollmentDate(offeringPeriodEndDate.AddDays(1));
            alert = newEnrollmentDialog.SaveExpectingAlert();
            Assert.That(alert.MessageText, Does.StartWith("The Enrollment Date should be between "));
            alert.Close();

            newEnrollmentDialog.EnterEnrollmentDate(offeringPeriodBeginDate);*/
            newEnrollmentDialog.EnterElectionDate(enrollmentPeriodBeginDate.AddDays(-1));
            var alert = newEnrollmentDialog.SaveExpectingAlert();
            Assert.That(alert.MessageText, Does.StartWith("The election date should be between "));
            alert.Close();

            newEnrollmentDialog.EnterElectionDate(enrollmentPeriodEndDate.AddDays(1));
            alert = newEnrollmentDialog.SaveExpectingAlert();
            Assert.That(alert.MessageText, Does.StartWith("The election date should be between "));
            alert.Close();

            newEnrollmentDialog.EnterElectionDate(enrollmentPeriodBeginDate);
            newEnrollmentDialog.Save();
        }

        [Test]
        [Priority(2)]
        public void NewEnrollmentDateBasedOnPurchasePeriodBeginDate()
        {
            var offeringPeriodBeginDate = DateTime.SpecifyKind(DateTime.Today, DateTimeKind.Unspecified);
            var offeringPeriodEndDate = offeringPeriodBeginDate.AddMonths(8);
            var enrollmentPeriodNumber1 = StaticRandom.GetDigits(8);
            var enrollmentPeriodBeginDate1 = offeringPeriodBeginDate.AddMonths(-4);
            var enrollmentPeriodEndDate1 = offeringPeriodBeginDate.AddMonths(-2);
            var enrollmentPeriodNumber2 = StaticRandom.GetDigits(8);
            var enrollmentPeriodBeginDate2 = offeringPeriodBeginDate.AddMonths(2);
            var enrollmentPeriodEndDate2 = offeringPeriodBeginDate.AddMonths(4);

            var plan = EsppFactory.CreateEsppPlan(FixtureEntityBin.Security.Id);
            plan.Id = EsppTestTemporaryEntities.CreateEsppPlan(plan);

            var equityHolder = FixtureEntityBin.EquityHolder.BusinessObject;

            // Create an offering period with two purchase periods
            var offeringPeriod = EsppFactory.CreateOfferingPeriod(plan);
            offeringPeriod.OfferingPeriodNumber = GetNextName();
            offeringPeriod.OfferingPeriodUnits = "M";
            offeringPeriod.OfferingPeriodDuration = 6;
            offeringPeriod.PurchasePeriodDuration = 3;
            offeringPeriod.BeginDate = offeringPeriodBeginDate;
            offeringPeriod.EndDate = offeringPeriodEndDate;
            offeringPeriod.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod);

            var purchasePeriods = EsppApiClient.GetPurchasePeriodsByOfferingPeriod(offeringPeriod.Id).ToList();
            Assert.That(purchasePeriods, Has.Exactly(2).Items, "purchasePeriods");

            // Create two enrollment periods: one per each purchase period
            var enrollmentPeriodsPage = new OfferingPeriodsDetailsEnrollmentPeriods(Driver, offeringPeriod.Id, SecuredPage).Load();
            var newEnrollmentPeriodDialog = enrollmentPeriodsPage.Actions.NewEnrollmentPeriod();
            newEnrollmentPeriodDialog.SelectAppliesTo(purchasePeriods[0].Id);
            newEnrollmentPeriodDialog.EnterEnrollmentPeriodNumber(enrollmentPeriodNumber1);
            newEnrollmentPeriodDialog.EnterOpenDate(enrollmentPeriodBeginDate1);
            newEnrollmentPeriodDialog.EnterCloseDate(enrollmentPeriodEndDate1);
            newEnrollmentPeriodDialog.EnterDescription(StaticRandom.GetString());
            newEnrollmentPeriodDialog.Save();

            newEnrollmentPeriodDialog = enrollmentPeriodsPage.Actions.NewEnrollmentPeriod();
            newEnrollmentPeriodDialog.SelectAppliesTo(purchasePeriods[1].Id);
            newEnrollmentPeriodDialog.EnterEnrollmentPeriodNumber(enrollmentPeriodNumber2);
            newEnrollmentPeriodDialog.EnterOpenDate(enrollmentPeriodBeginDate2);
            newEnrollmentPeriodDialog.EnterCloseDate(enrollmentPeriodEndDate2);
            newEnrollmentPeriodDialog.EnterDescription(StaticRandom.GetString());
            newEnrollmentPeriodDialog.Save();

            // Start creating an enrollment
            var enrollmentsPage = new OfferingPeriodsDetailsEnrollment(Driver, offeringPeriod.Id, SecuredPage).Load();
            var newEnrollmentDialog = enrollmentsPage.Actions.NewEnrollment();

            // Select the first enrollment period and check that the date is based on the first purchase period
            newEnrollmentDialog.SelectEnrollmentPeriodByNumber(enrollmentPeriodNumber1);
            Assert.That(newEnrollmentDialog.EnrollmentDate, Is.EqualTo(purchasePeriods[0].BeginDate));

            // Select the second enrollment period and check that the date is based on the second purchase period
            newEnrollmentDialog.SelectEnrollmentPeriodByNumber(enrollmentPeriodNumber2);
            Assert.That(newEnrollmentDialog.EnrollmentDate, Is.EqualTo(purchasePeriods[1].BeginDate));

            // Complete creating an enrollment and check the date in the grid
            newEnrollmentDialog.EnterParticipant(equityHolder.EquityHolderCode);
            newEnrollmentDialog.SelectAmountType(ElectionContributionMethod.Percentage);
            newEnrollmentDialog.EnterAmount(1);
            newEnrollmentDialog.Save();
            Assert.That(enrollmentsPage.Grid.GetColumnOfDates(OfferingPeriodsDetailsEnrollment.Column.EnrollmentDate).Single(),
                Is.EqualTo(purchasePeriods[1].BeginDate));
        }

        [Test]
        [Priority(2)]
        public void NewEnrollmentDateBasedOnOfferingPeriodBeginDate()
        {
            var offeringPeriodBeginDate = DateTime.SpecifyKind(DateTime.Today, DateTimeKind.Unspecified);
            var offeringPeriodEndDate = offeringPeriodBeginDate.AddMonths(8);
            var enrollmentPeriodNumber = StaticRandom.GetDigits(8);
            var enrollmentPeriodBeginDate = offeringPeriodBeginDate.AddMonths(-4);
            var enrollmentPeriodEndDate = offeringPeriodBeginDate.AddMonths(-2);

            var equityHolderCode = FixtureEntityBin.EquityHolder.EquityHolderCode;

            // Create an offering period
            var offeringPeriod = EsppFactory.CreateOfferingPeriod(FixtureEntityBin.EsppPlan.BusinessObject, GetNextName());
            offeringPeriod.BeginDate = offeringPeriodBeginDate;
            offeringPeriod.EndDate = offeringPeriodEndDate;
            offeringPeriod.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod);

            // Create an enrollment periods for the entire offering period
            var enrollmentPeriodsPage = new OfferingPeriodsDetailsEnrollmentPeriods(Driver, offeringPeriod.Id, SecuredPage).Load();
            var newEnrollmentPeriodDialog = enrollmentPeriodsPage.Actions.NewEnrollmentPeriod();
            newEnrollmentPeriodDialog.EnterEnrollmentPeriodNumber(enrollmentPeriodNumber);
            newEnrollmentPeriodDialog.EnterOpenDate(enrollmentPeriodBeginDate);
            newEnrollmentPeriodDialog.EnterCloseDate(enrollmentPeriodEndDate);
            newEnrollmentPeriodDialog.EnterDescription(StaticRandom.GetString());
            newEnrollmentPeriodDialog.Save();

            // Start creating an enrollment
            var enrollmentsPage = new OfferingPeriodsDetailsEnrollment(Driver, offeringPeriod.Id, SecuredPage).Load();
            var newEnrollmentDialog = enrollmentsPage.Actions.NewEnrollment();

            // Select the enrollment period and check that the date is based on the offering period begin date
            newEnrollmentDialog.SelectEnrollmentPeriodByNumber(enrollmentPeriodNumber);
            Assert.That(newEnrollmentDialog.EnrollmentDate, Is.EqualTo(offeringPeriod.BeginDate));

            // Complete creating an enrollment and check the date in the grid
            newEnrollmentDialog.EnterParticipant(equityHolderCode);
            newEnrollmentDialog.SelectAmountType(ElectionContributionMethod.Percentage);
            newEnrollmentDialog.EnterAmount(1);
            newEnrollmentDialog.Save();
            Assert.That(enrollmentsPage.Grid.GetColumnOfDates(OfferingPeriodsDetailsEnrollment.Column.EnrollmentDate).Single(),
                Is.EqualTo(offeringPeriod.BeginDate));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void EnrollmentRollForward_TC38994(bool enableRollForward)
        {
            var plan = EsppFactory.CreateEsppPlan(FixtureEntityBin.Security.BusinessObject.Id);
            plan.Id = EsppTestTemporaryEntities.CreateEsppPlan(plan);

            var offeringPeriod1 = EsppFactory.CreateOfferingPeriod(plan, GetNextName());
            offeringPeriod1.BeginDate = DateTime.Today.AddMonths(-10);
            offeringPeriod1.EndDate = offeringPeriod1.BeginDate.Value.AddMonths(5);
            offeringPeriod1.RollForwardEnrollments = enableRollForward ? "Y" : "N";
            offeringPeriod1.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod1);

            var enrollmentPeriod1 = EsppFactory.CreateEnrollmentPeriod(offeringPeriod1, GetNextName());
            enrollmentPeriod1.Id = EsppTestTemporaryEntities.CreateEnrollmentPeriod(offeringPeriod1.Id, enrollmentPeriod1);

            var offeringPeriod2 = EsppFactory.CreateOfferingPeriod(plan, GetNextName());
            offeringPeriod2.BeginDate = offeringPeriod1.BeginDate.Value.AddMonths(7);
            offeringPeriod2.EndDate = offeringPeriod2.BeginDate.Value.AddMonths(5);
            offeringPeriod2.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod2);

            var enrollmentPeriod2 = EsppFactory.CreateEnrollmentPeriod(offeringPeriod2, GetNextName());
            enrollmentPeriod2.Id = EsppTestTemporaryEntities.CreateEnrollmentPeriod(offeringPeriod2.Id, enrollmentPeriod2);

            var enrollment = EsppFactory.CreateEnrollment(offeringPeriod1, enrollmentPeriod1.Id, FixtureEntityBin.EquityHolder.BusinessObject);
            enrollment.Id = EsppTestTemporaryEntities.CreateEnrollment(offeringPeriod1.Id, enrollment);

            var purchasePeriod = EsppTestTemporaryEntities.ApiClient.GetPurchasePeriodsByOfferingPeriod(offeringPeriod1.Id).First();

            var contribution = EsppFactory.CreateContribution(purchasePeriod.Id, FixtureEntityBin.EquityHolder.BusinessObject, purchasePeriod.BeginDate.Value);
            contribution.Id = EsppTestTemporaryEntities.CreateContribution(offeringPeriod1.Id, purchasePeriod.Id, contribution);

            var purchasePeriodPurchases = new OfferingPeriodsPurchasePeriodPurchases(Driver, offeringPeriod1.Id, purchasePeriod.Id, SecuredPage);
            purchasePeriodPurchases.Load();
            purchasePeriodPurchases.Actions.PreviewPurchase().Preview(purchasePeriod.EndDate.Value, purchasePeriod.EndDate.Value, 100);
            purchasePeriodPurchases.Actions.ApproveProcessPurchase();

            // The purchase must be deleted before the contributions used in it
            EsppTestTemporaryEntities.QueueDisposal(() => EsppTestTemporaryEntities.ApiClient.DeleteEntirePurchase(purchasePeriod.Id).CheckSuccess());

            var enrollments1 = new OfferingPeriodsDetailsEnrollment(Driver, offeringPeriod1.Id, SecuredPage).Load();
            Assert.That(enrollments1.Grid.Count, Is.EqualTo(1));
            var enrollmentPage1 = enrollments1.Open(0);
            Assert.That(enrollmentPage1.RolledFrom, Is.Empty);
            if (enableRollForward)
            {
                Assert.That(enrollmentPage1.RolledTo, Does.StartWith(offeringPeriod2.OfferingPeriodNumber));
            }
            else
            {
                Assert.That(enrollmentPage1.RolledTo, Is.Empty);
            }

            var enrollments2 = new OfferingPeriodsDetailsEnrollment(Driver, offeringPeriod2.Id, SecuredPage).Load();
            if (enableRollForward)
            {
                Assert.That(enrollments2.Grid.Count, Is.EqualTo(1));
                var enrollmentPage2 = enrollments2.Open(0);
                Assert.That(enrollmentPage2.RolledFrom, Does.StartWith(offeringPeriod1.OfferingPeriodNumber));
                Assert.That(enrollmentPage2.RolledTo, Is.Empty);
            }
            else
            {
                Assert.That(enrollments2.Grid.Count, Is.Zero);
            }
        }

        [Test]
        public void DeletingPurchaseShouldOnlyRemoveRolledEnrollments_TC38993()
        {
            // This participant will be manually enrolled into the first offering period, 
            // and then automatically enrolled into the second one upon processing the purchase
            var equityHolder1 = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder1.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder1);

            // This participant will only be manually enrolled into the second offering period
            var equityHolder2 = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder2.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder2);

            var plan = EsppFactory.CreateEsppPlan(FixtureEntityBin.Security.BusinessObject.Id);
            plan.Id = EsppTestTemporaryEntities.CreateEsppPlan(plan);

            // Create an offering peroid with roll-forward enabled
            var offeringPeriod1 = EsppFactory.CreateOfferingPeriod(plan, GetNextName());
            offeringPeriod1.BeginDate = DateTime.Today.AddMonths(-10);
            offeringPeriod1.EndDate = offeringPeriod1.BeginDate.Value.AddMonths(5);
            offeringPeriod1.RollForwardEnrollments = "Y";
            offeringPeriod1.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod1);

            var enrollmentPeriod1 = EsppFactory.CreateEnrollmentPeriod(offeringPeriod1, GetNextName());
            enrollmentPeriod1.Id = EsppTestTemporaryEntities.CreateEnrollmentPeriod(offeringPeriod1.Id, enrollmentPeriod1);

            // Enroll the first participant into the first offering period
            var enrollment1 = EsppFactory.CreateEnrollment(offeringPeriod1, enrollmentPeriod1.Id, equityHolder1);
            enrollment1.Id = EsppTestTemporaryEntities.CreateEnrollment(offeringPeriod1.Id, enrollment1);

            // Create a second offering period following the first one. 
            // Once a purchase is completed in the first offering period, all its enrollments will be rolled into this one.
            var offeringPeriod2 = EsppFactory.CreateOfferingPeriod(plan, GetNextName());
            offeringPeriod2.BeginDate = offeringPeriod1.BeginDate.Value.AddMonths(7);
            offeringPeriod2.EndDate = offeringPeriod2.BeginDate.Value.AddMonths(5);
            offeringPeriod2.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod2);

            var enrollmentPeriod2 = EsppFactory.CreateEnrollmentPeriod(offeringPeriod2, GetNextName());
            enrollmentPeriod2.Id = EsppTestTemporaryEntities.CreateEnrollmentPeriod(offeringPeriod2.Id, enrollmentPeriod2);

            // Enroll the second participant into the second offering period
            var enrollment2 = EsppFactory.CreateEnrollment(offeringPeriod2, enrollmentPeriod2.Id, equityHolder2);
            enrollment2.Id = EsppTestTemporaryEntities.CreateEnrollment(offeringPeriod2.Id, enrollment2);

            var purchasePeriod = EsppTestTemporaryEntities.ApiClient.GetPurchasePeriodsByOfferingPeriod(offeringPeriod1.Id).First();

            // Create a contribution in order to be able to complete a purchase
            var contribution = EsppFactory.CreateContribution(purchasePeriod.Id, equityHolder1, purchasePeriod.BeginDate.Value);
            contribution.Id = EsppTestTemporaryEntities.CreateContribution(offeringPeriod1.Id, purchasePeriod.Id, contribution);

            // Complete a purchase
            var purchasePeriodPurchases = new OfferingPeriodsPurchasePeriodPurchases(Driver, offeringPeriod1.Id, purchasePeriod.Id, SecuredPage);
            purchasePeriodPurchases.Load();
            purchasePeriodPurchases.Actions.PreviewPurchase().Preview(purchasePeriod.EndDate.Value, purchasePeriod.EndDate.Value, 100);
            purchasePeriodPurchases.Actions.ApproveProcessPurchase();

            // Now the second offering period must have two enrolled participants: 
            // the first one rolled from the first offering period and the second one added manually
            var enrollments2 = new OfferingPeriodsDetailsEnrollment(Driver, offeringPeriod2.Id, SecuredPage).Load();
            Assert.That(enrollments2.Grid.GetColumn(OfferingPeriodsDetailsEnrollment.Column.ParticipantId),
                Is.EquivalentTo(new[] { equityHolder1.EquityHolderCode, equityHolder2.EquityHolderCode }));

            // Delete the purchase
            purchasePeriodPurchases.Reload();
            purchasePeriodPurchases.Actions.DeleteEntirePurchase();

            // The first enrollment should have been deleted along with the purchase,
            // but the second one (the one added manually) should remain
            enrollments2.Reload();
            Assert.That(enrollments2.Grid.GetColumn(OfferingPeriodsDetailsEnrollment.Column.ParticipantId),
                Is.EquivalentTo(new[] { equityHolder2.EquityHolderCode }));
        }

        [TestCase(66, 66, ESPPPurchasePriceBasis.BeginningOfOfferingPeriodFMV)]
        [TestCase(55, 66, ESPPPurchasePriceBasis.PurchaseDateFMV)]
        [TestCase(55, 66, ESPPPurchasePriceBasis.LowerOfGrantDateFMVorPurchaseDateFMV)]
        [TestCase(66, 55, ESPPPurchasePriceBasis.LowerOfGrantDateFMVorPurchaseDateFMV)]
        public void PurchasePriceInPreview_TC33681(decimal priceAtBeginDate, decimal priceAtPurchaseDate, ESPPPurchasePriceBasis priceBasis)
        {
            var purchasePeriodDuration = 4;
            var beginDate = DateTime.SpecifyKind(DateTime.Today.AddMonths(-10), DateTimeKind.Unspecified);
            var purchaseDate = beginDate.AddMonths(purchasePeriodDuration);
            var discountRate = 8;

            decimal purchaseBasisPrice;
            if (priceBasis == ESPPPurchasePriceBasis.BeginningOfOfferingPeriodFMV)
                purchaseBasisPrice = priceAtBeginDate;
            else if (priceBasis == ESPPPurchasePriceBasis.PurchaseDateFMV)
                purchaseBasisPrice = priceAtPurchaseDate;
            else
                purchaseBasisPrice = Math.Min(priceAtBeginDate, priceAtPurchaseDate);
            var expectedPurchasePrice = (1 - discountRate / 100m) * purchaseBasisPrice;

            var security = SecurityFactory.CreateSecurity(CompanyId, SecurityType.CommonStock, GetNextName());
            security.AddMarketPrices(beginDate.AddDays(10), 20, priceAtBeginDate);
            security.AddMarketPrices(purchaseDate.AddDays(10), 20, priceAtPurchaseDate);
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            var plan = EsppFactory.CreateEsppPlan(security.Id, GetNextName());
            plan.Id = EsppTestTemporaryEntities.CreateEsppPlan(plan);

            var planProfile = new EsppPlanDetailProfile(Driver, plan.Id, SecuredPage).Load();
            planProfile.SelectPriceBasisList(priceBasis);
            planProfile.Actions.Save();

            var offeringPeriod = EsppFactory.CreateOfferingPeriod(plan, GetNextName());
            offeringPeriod.BeginDate = beginDate;
            offeringPeriod.EndDate = offeringPeriod.BeginDate.Value.AddMonths(6);
            offeringPeriod.PurchasePeriodDuration = purchasePeriodDuration;
            offeringPeriod.PurchasesAndContributions.DiscountRate = discountRate;
            offeringPeriod.FairMarketValueAtGrant = priceAtBeginDate;
            offeringPeriod.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod);

            var enrollmentPeriod = EsppFactory.CreateEnrollmentPeriod(offeringPeriod, GetNextName());
            enrollmentPeriod.Id = EsppTestTemporaryEntities.CreateEnrollmentPeriod(offeringPeriod.Id, enrollmentPeriod);

            var enrollment = EsppFactory.CreateEnrollment(offeringPeriod, enrollmentPeriod.Id, FixtureEntityBin.EquityHolder.BusinessObject);
            enrollment.Id = EsppTestTemporaryEntities.CreateEnrollment(offeringPeriod.Id, enrollment);

            var purchasePeriod = EsppTestTemporaryEntities.ApiClient.GetPurchasePeriodsByOfferingPeriod(offeringPeriod.Id).First();

            var contribution = EsppFactory.CreateContribution(purchasePeriod.Id, FixtureEntityBin.EquityHolder.BusinessObject, purchasePeriod.BeginDate.Value);
            contribution.Id = EsppTestTemporaryEntities.CreateContribution(offeringPeriod.Id, purchasePeriod.Id, contribution);

            var purchasePeriodPurchases = new OfferingPeriodsPurchasePeriodPurchases(Driver, offeringPeriod.Id, purchasePeriod.Id, SecuredPage);
            purchasePeriodPurchases.Load();
            var preview = purchasePeriodPurchases.Actions.PreviewPurchase();
            Assert.That(preview.PurchasePriceAsDecimal, Is.EqualTo(expectedPurchasePrice));

            var purchasePage = preview.Preview();
            Assert.That(purchasePage.Grid.GetColumnOfDecimals(OfferingPeriodsPurchasePeriodPurchases.Column.PurchasePrice).Last(), Is.EqualTo(expectedPurchasePrice));
        }

        [TestCase(ESPPElectionStatus.None)]
        [TestCase(ESPPElectionStatus.SuspendPayrollContributions)]
        [TestCase(ESPPElectionStatus.WithdrawFromOfferingPeriod)]
        public void MidCycleElectionOnOfferingPeriodEndDate_TC35458(ESPPElectionStatus electionStatus)
        {
            var beginDate = DateTime.SpecifyKind(DateTime.Today.AddMonths(-10), DateTimeKind.Unspecified);
            var endDate = beginDate.AddMonths(6);

            var plan = EsppFactory.CreateEsppPlan(FixtureEntityBin.Security.BusinessObject.Id, GetNextName());
            plan.Id = EsppTestTemporaryEntities.CreateEsppPlan(plan);

            var offeringPeriod = EsppFactory.CreateOfferingPeriod(plan, GetNextName());
            offeringPeriod.BeginDate = beginDate;
            offeringPeriod.EndDate = endDate;
            offeringPeriod.PurchasePeriodDuration = 8;
            offeringPeriod.OfferingPeriodDuration = 8;
            offeringPeriod.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod);

            var enrollmentPeriod = EsppFactory.CreateEnrollmentPeriod(offeringPeriod, GetNextName());
            enrollmentPeriod.BeginDate = beginDate;
            enrollmentPeriod.EndDate = beginDate.AddMonths(2);
            enrollmentPeriod.Id = EsppTestTemporaryEntities.CreateEnrollmentPeriod(offeringPeriod.Id, enrollmentPeriod);

            var enrollment = EsppFactory.CreateEnrollment(offeringPeriod, enrollmentPeriod.Id, FixtureEntityBin.EquityHolder.BusinessObject);
            enrollment.AsOfDate = beginDate;
            enrollment.Id = EsppTestTemporaryEntities.CreateEnrollment(offeringPeriod.Id, enrollment);

            var enrollmentPage = new EnrollmentProfile(Driver, offeringPeriod.Id, enrollment.Id, SecuredPage).Load();

            var newMidCycleElectionDialog = enrollmentPage.MidCycleElectionActions.NewMidCycleElection();
            newMidCycleElectionDialog.SelectAppliesToFirstPurchasePeriod();
            newMidCycleElectionDialog.EnterElectionDate(endDate);
            newMidCycleElectionDialog.SelectEnrollmentChange(electionStatus);
            if (electionStatus == ESPPElectionStatus.None)
            {
                newMidCycleElectionDialog.SelectAmountType(ElectionContributionMethod.Percentage);
                newMidCycleElectionDialog.EnterElectionAmount(2);
            }
            newMidCycleElectionDialog.Save();

            var expectedElectionType =
                electionStatus == ESPPElectionStatus.None ? "Payroll Change" :
                electionStatus == ESPPElectionStatus.SuspendPayrollContributions ? "Payroll Change, Suspend" :
                "Payroll Change, Withdraw";

            var row = enrollmentPage.Grid.GetData().AsEnumerable().Single(r => r.DateField("ELECTION DATE") == endDate);
            Assert.That(row.StringField("ELECTION TYPE"), Is.EqualTo(expectedElectionType));
            Assert.That(row.EnumField<ElectionSource>("ELECTION SOURCE"), Is.EqualTo(ElectionSource.UserInterface));
        }

        [Test]
        public void DeletingMultipleOfferingPeriodsSimultaneously()
        {
            var plan1 = EsppFactory.CreateEsppPlan(FixtureEntityBin.Security.Id);
            plan1.Id = EsppTestTemporaryEntities.CreateEsppPlan(plan1);

            var plan2 = EsppFactory.CreateEsppPlan(FixtureEntityBin.Security.Id);
            plan2.Id = EsppTestTemporaryEntities.CreateEsppPlan(plan2);

            var exceptions = new ConcurrentQueue<Exception>();
            Parallel.ForEach(new[] { plan1, plan2 },
                plan =>
                {
                    try
                    {
                        var offeringPeriod = EsppFactory.CreateOfferingPeriod(plan);
                        offeringPeriod.Id = EsppApiClient.CreateOfferingPeriod(offeringPeriod).CreatedId();

                        //var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
                        //equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

                        var enrollmentPeriod = EsppFactory.CreateEnrollmentPeriod(offeringPeriod, GetNextName());
                        enrollmentPeriod.Id = EsppApiClient.CreateEnrollmentPeriod(offeringPeriod.Id, enrollmentPeriod).CreatedId();

                        //var eligibility = EsppFactory.CreateEligibility(equityHolder, offeringPeriod.Id, enrollmentPeriod.Id, enrollmentPeriod.EnrollmentNumber);
                        //EsppTestTemporaryEntities.CreateEligibility(eligibility);

                        //var enrollment = EsppFactory.CreateEnrollment(offeringPeriod, enrollmentPeriod.Id, equityHolder);
                        //enrollment.Id = EsppTestTemporaryEntities.CreateEnrollment(offeringPeriod.Id, enrollment);

                        EsppApiClient.DeleteOfferingPeriod(offeringPeriod.Id);
                    }
                    catch (Exception exc)
                    {
                        exceptions.Enqueue(exc);
                    }
                });

            if (exceptions.Any())
                throw new InconclusiveException(new AggregateException(exceptions).ToString());
        }

        [Test]
        public void OfferingPeriodBeginDateCanBeOnPurchasePeriodEndDate_TC44770()
        {
            var plan = EsppFactory.CreateEsppPlan(FixtureEntityBin.Security.BusinessObject.Id);
            plan.Id = EsppTestTemporaryEntities.CreateEsppPlan(plan);

            // This participant will be manually enrolled into the first offering period, 
            // and then automatically enrolled into the second one upon processing the purchase
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an offering peroid with roll-forward enabled
            var offeringPeriod1 = EsppFactory.CreateOfferingPeriod(plan, GetNextName());
            offeringPeriod1.BeginDate = DateTime.Today.AddMonths(-10);
            offeringPeriod1.EndDate = offeringPeriod1.BeginDate.Value.AddMonths(5);
            offeringPeriod1.RollForwardEnrollments = "Y";
            offeringPeriod1.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod1);

            var enrollmentPeriod1 = EsppFactory.CreateEnrollmentPeriod(offeringPeriod1, GetNextName());
            enrollmentPeriod1.Id = EsppTestTemporaryEntities.CreateEnrollmentPeriod(offeringPeriod1.Id, enrollmentPeriod1);

            // Enroll the participant into the first offering period
            var enrollment1 = EsppFactory.CreateEnrollment(offeringPeriod1, enrollmentPeriod1.Id, equityHolder);
            enrollment1.Id = EsppTestTemporaryEntities.CreateEnrollment(offeringPeriod1.Id, enrollment1);

            var purchasePeriod = EsppTestTemporaryEntities.ApiClient.GetPurchasePeriodsByOfferingPeriod(offeringPeriod1.Id).First();

            // Create a second offering period
            var offeringPeriod2 = EsppFactory.CreateOfferingPeriod(plan, GetNextName());
            offeringPeriod2.BeginDate = purchasePeriod.EndDate.Value;
            offeringPeriod2.EndDate = offeringPeriod2.BeginDate.Value.AddMonths(5);
            offeringPeriod2.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod2);

            var enrollmentPeriod2 = EsppFactory.CreateEnrollmentPeriod(offeringPeriod2, GetNextName());
            enrollmentPeriod2.Id = EsppTestTemporaryEntities.CreateEnrollmentPeriod(offeringPeriod2.Id, enrollmentPeriod2);

            // Create a contribution in order to be able to complete a purchase
            var contribution = EsppFactory.CreateContribution(purchasePeriod.Id, equityHolder, purchasePeriod.BeginDate.Value);
            contribution.Id = EsppTestTemporaryEntities.CreateContribution(offeringPeriod1.Id, purchasePeriod.Id, contribution);

            // Complete a purchase
            var purchasePeriodPurchases = new OfferingPeriodsPurchasePeriodPurchases(Driver, offeringPeriod1.Id, purchasePeriod.Id, SecuredPage);
            purchasePeriodPurchases.Load();
            purchasePeriodPurchases.Actions.PreviewPurchase().Preview(purchasePeriod.EndDate.Value, purchasePeriod.EndDate.Value, 100);
            purchasePeriodPurchases.Actions.ApproveProcessPurchase();

            // The purchase must be deleted before the contributions used in it
            EsppTestTemporaryEntities.QueueDisposal(() => EsppTestTemporaryEntities.ApiClient.DeleteEntirePurchase(purchasePeriod.Id).CheckSuccess());

            // Now the enrollment must be rolled forward to the second offering period
            var enrollmentsPage = new OfferingPeriodsDetailsEnrollment(Driver, offeringPeriod2.Id, SecuredPage).Load();
            Assert.That(enrollmentsPage.Grid.GetColumn(OfferingPeriodsDetailsEnrollment.Column.ParticipantId),
                Is.EquivalentTo(new[] { equityHolder.EquityHolderCode }));
        }

        [Test]
        public void SaveResidualHandlingForTerminatedParticipant_TC45254()
        {
            var terminationDate = DateTime.Today.AddDays(1);

            var offeringPeriod = EsppFactory.CreateOfferingPeriod(FixtureEntityBin.EsppPlan.BusinessObject, GetNextName());
            offeringPeriod.BeginDate = DateTime.Today.AddMonths(-3);
            offeringPeriod.EndDate = DateTime.Today.AddMonths(1);
            offeringPeriod.PurchasePeriodDuration = 1;
            offeringPeriod.OfferingPeriodDuration = 4;
            offeringPeriod.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod);

            var enrollmentPeriod = EsppFactory.CreateEnrollmentPeriod(offeringPeriod, GetNextName());
            enrollmentPeriod.BeginDate = offeringPeriod.BeginDate.Value;
            enrollmentPeriod.EndDate = enrollmentPeriod.BeginDate.AddMonths(1);
            enrollmentPeriod.Id = EsppTestTemporaryEntities.CreateEnrollmentPeriod(offeringPeriod.Id, enrollmentPeriod);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var enrollment = EsppFactory.CreateEnrollment(offeringPeriod, enrollmentPeriod.Id, equityHolder);
            enrollment.AsOfDate = offeringPeriod.BeginDate.Value;
            enrollment.Id = EsppTestTemporaryEntities.CreateEnrollment(offeringPeriod.Id, enrollment);

            var participantDetailsPage = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage);
            participantDetailsPage.Reload().Terminate(terminationDate, TermReason.Involuntary);

            var enrollmentPage = new EnrollmentProfile(Driver, offeringPeriod.Id, enrollment.Id, SecuredPage).Load();
            Assert.That(enrollmentPage.Rows, Has.One.Matches<EnrollmentProfile.Row>(r =>
                r.ElectionDate == terminationDate && r.ElectionType == EnrollmentElectionType.Withdraw));

            enrollmentPage.SelectFractionalResidualHandling(ESPPPlanPostPurchaseResidualHandling.CarryForward);
            enrollmentPage.SelectLimitResidualHandling(ESPPPlanPostPurchaseResidualHandling.Refund);
            enrollmentPage.SaveResidualHandling();

            enrollmentPage.Reload();
            Assert.That(enrollmentPage.FractionalResidualHandling, Is.EqualTo(ESPPPlanPostPurchaseResidualHandling.CarryForward));
            Assert.That(enrollmentPage.LimitResidualHandling, Is.EqualTo(ESPPPlanPostPurchaseResidualHandling.Refund));

            enrollmentPage.SelectFractionalResidualHandling(ESPPPlanPostPurchaseResidualHandling.Refund);
            enrollmentPage.SelectLimitResidualHandling(ESPPPlanPostPurchaseResidualHandling.CarryForward);
            enrollmentPage.SaveResidualHandling();

            enrollmentPage.Reload();
            Assert.That(enrollmentPage.FractionalResidualHandling, Is.EqualTo(ESPPPlanPostPurchaseResidualHandling.Refund));
            Assert.That(enrollmentPage.LimitResidualHandling, Is.EqualTo(ESPPPlanPostPurchaseResidualHandling.CarryForward));
        }
    }
}
