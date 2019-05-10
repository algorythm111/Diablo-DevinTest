using EM.BusinessLogic.ESPP.Enums;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Securities.Enums;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Settings.Plans;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Espp
{
    [Category(TestCategory.BamlAndNonBaml)]
    public class EsppPlanCreateDelete : BaseDiabloTest
    {
        private Security security;

        public EsppPlanCreateDelete()
            : base(LoginRole.ESPPPlanAdmin, true)
        { }

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            security = SecurityFactory.CreateSecurity(CompanyId, SecurityType.CommonStock);
            security.Id = FixtureTemporaryEntities.CreateSecurity(security);
        }

        [Test]
        [Priority(2)]
        public void EsppPlanDiscountPercentageWarning_TC35301([Range(0, 10)]int discountRate)
        {
            NewEsppPlanProfile.Load();
            NewEsppPlanProfile.EnterDiscountRate(discountRate);

            if (discountRate > 5)
            {
                var alert = new Alert(Driver).ExpectingWarning().Load();
                Assert.That(alert.MessageText,
                    Is.EqualTo("Entering a discount greater than 5% will cause the plan to be treated as Compensatory under ASC 718."));
            }
            else
            {
                Assert.That(Alert.GetAlerts(Driver), Is.Empty);
            }
        }

        [Test]
        [Priority(2)]
        public void EsppPlanEnrollmentChangesLimitation_TC35301()
        {
            string planName = GetNextName();
            int planNumber = StaticRandom.GetInt(1000, 100000);
            DateTime planEffectiveOn = DateTime.Today.AddYears(-10);
            DateTime planExpieresOn = DateTime.Today.AddYears(10);
            const int offeringPeriodDuration = 24;
            const decimal discountRate = 1;
            const int purchasePeriodDuration = 6;
            const int percentBaseMin = 1;
            const int percentBaseMax = 15;
            string offeringPeriodNumber = GetNextName();

            // Create plan
            NewEsppPlanProfile.Load();
            NewEsppPlanProfile.EnterPlanName(planName);
            NewEsppPlanProfile.EnterPlanNumber(planNumber);
            NewEsppPlanProfile.SelectSecurity(security.SecurityName);
            NewEsppPlanProfile.EnterEffectiveOn(planEffectiveOn);
            NewEsppPlanProfile.EnterExpiresOn(planExpieresOn);
            NewEsppPlanProfile.EnterOfferingDuration(offeringPeriodDuration);
            NewEsppPlanProfile.SelectOfferingPeriodUnitsMonth();
            NewEsppPlanProfile.EnterDiscountRate(discountRate);
            NewEsppPlanProfile.EnterPurchasePeriodDuration(purchasePeriodDuration);
            NewEsppPlanProfile.SelectQualified423Plan("No");

            var pElectionSettings = EsppPlanDetailTabBar.OpenElectionSettings();
            pElectionSettings.PercentBasedContrib.Select();
            pElectionSettings.EnterPercentBasedMinimum(percentBaseMin);
            pElectionSettings.EnterPercentBasedMaximum(percentBaseMax);

            pElectionSettings.SelectCombineInc();
            pElectionSettings.SelectMidCycleChange(ESPPMidCycleChange.LimitChangesTo);
            pElectionSettings.EnterPayrollChangeValue("");

            var pProfile = EsppPlanDetailTabBar.OpenProfile();
            var alert = pProfile.Actions.SaveExpectingError();
            Assert.That(alert.MessageText,
                Is.EqualTo("ERROR: Payroll Deduction limit change in 'Election Settings' should be greater than 0."));

            pElectionSettings = EsppPlanDetailTabBar.OpenElectionSettings();
            pElectionSettings.EnterPayrollChangeValue(5);
            var planId = pElectionSettings.Actions.Save().Id;
            EsppTestTemporaryEntities.QueueDisposal(c => c.DeleteEsppPlan(planId));

            // Create offering period
            NewOfferingPeriodProfile.Load();
            NewOfferingPeriodProfile.SelectPlan(planName);
            NewOfferingPeriodProfile.EnterBeginDate(DateTime.Today);
            NewOfferingPeriodProfile.SelectOfferingPeriodNumber(offeringPeriodNumber);
            var poElectionSettings = OfferingPeriodDetailsTabBar.OpenElectionSettings();
            poElectionSettings.EnterPayrollChangeValue("");
            var opProfile = OfferingPeriodDetailsTabBar.OpenProfile();
            opProfile.Actions.SaveExpectingError();
            Assert.That(new Alert(Driver).MessageText,
                Is.EqualTo("There are missing fields required for save. See the tabs and fields indicated below."));

            poElectionSettings = OfferingPeriodDetailsTabBar.OpenElectionSettings();
            poElectionSettings.EnterPayrollChangeValue(1);
            opProfile = poElectionSettings.Actions.SaveExpectingProfile();
            var offeringPeriodId = opProfile.Id;
            EsppTestTemporaryEntities.QueueDisposal(c => c.DeleteOfferingPeriod(offeringPeriodId));

            Assert.That(opProfile.Plan, Is.EqualTo(planName));
            Assert.That(opProfile.OfferingPeriodNumber, Is.EqualTo(offeringPeriodNumber));
            Assert.That(opProfile.OfferingPeriodDurationAsDecimal, Is.EqualTo(offeringPeriodDuration));
            Assert.That(opProfile.PurchasePeriodDurationAsDecimal, Is.EqualTo(purchasePeriodDuration));
        }

        [Priority(100)]
        [Test]
        public void EsppPlanCreate()
        {
            string planName = GetNextName();
            int planNumber = StaticRandom.GetInt(1000, 100000);
            DateTime planEffectiveOn = DateTime.Today.AddYears(-10);
            DateTime planExpieresOn = DateTime.Today.AddYears(10);
            const int offeringPeriodDuration = 24;
            const decimal discountRate = 1;
            const int purchasePeriodDuration = 6;
            const int percentBaseMin = 1;
            const int percentBaseMax = 15;

            NewEsppPlanProfile.Load();
            NewEsppPlanProfile.EnterPlanName(planName);
            NewEsppPlanProfile.EnterPlanNumber(planNumber);
            NewEsppPlanProfile.SelectSecurity(security.SecurityName);
            NewEsppPlanProfile.EnterEffectiveOn(planEffectiveOn);
            NewEsppPlanProfile.EnterExpiresOn(planExpieresOn);
            NewEsppPlanProfile.EnterOfferingDuration(offeringPeriodDuration);
            NewEsppPlanProfile.SelectOfferingPeriodUnitsMonth();
            NewEsppPlanProfile.EnterDiscountRate(discountRate);
            NewEsppPlanProfile.EnterPurchasePeriodDuration(purchasePeriodDuration);
            NewEsppPlanProfile.SelectQualified423Plan("No");

            var electionSettings = EsppPlanDetailTabBar.OpenElectionSettings();
            electionSettings.PercentBasedContrib.Select();
            electionSettings.EnterPercentBasedMinimum(percentBaseMin);
            electionSettings.EnterPercentBasedMaximum(percentBaseMax);

            var profile = electionSettings.Actions.Save();
            var id = profile.Id;
            EsppTestTemporaryEntities.QueueDisposal(c => c.DeleteEsppPlan(id));

            Assert.That(profile.PlanName, Is.EqualTo(planName));
            Assert.That(profile.PlanNumberAsInt, Is.EqualTo(planNumber));
            Assert.That(profile.EffectiveOnAsDateTime, Is.EqualTo(planEffectiveOn));
            Assert.That(profile.ExpiresOnAsDateTime, Is.EqualTo(planExpieresOn));
            Assert.That(profile.OfferingDurationAsInt, Is.EqualTo(offeringPeriodDuration));
            Assert.That(profile.DiscountRateAsDecimal, Is.EqualTo(discountRate));
            Assert.That(profile.PpDurationAsInt, Is.EqualTo(purchasePeriodDuration));
            var e = EsppPlanDetailTabBar.OpenElectionSettings();
            Assert.That(e.PercentBasedContrib.Selected);
            Assert.That(e.PercentBasedMinimumAsDecimal, Is.EqualTo(percentBaseMin));
            Assert.That(e.PercentBasedMaximumAsDecimal, Is.EqualTo(percentBaseMax));
        }

        [Priority(100)]
        [Test]
        public void EsppPlanDelete()
        {
            var plan = EsppFactory.CreateEsppPlan(security.Id, GetNextName());
            plan.Id = EsppApiClient.CreateEsppPlan(plan).CheckSuccess().CreatedIds.Single();

            var filter = new Dictionary<string, string[]>()
            {
                {EsppPlansList.Column.PlanName, new [] {plan.PlanName } },
                {EsppPlansList.Column.PlanNumber, new [] {plan.PlanNumber.ToString() } },
            };

            EsppPlansList.Load();
            EsppPlansList.Grid.FilterBy(filter);
            Assert.That(EsppPlansList.Grid.Count, Is.EqualTo(1));
            EsppPlansList.Grid.SelectAll();
            EsppPlansList.Actions.DeleteSelectedAndConfirm();

            EsppPlansList.Grid.FilterBy(filter);
            Assert.That(EsppPlansList.Grid.Count, Is.Zero);
        }
    }
}
