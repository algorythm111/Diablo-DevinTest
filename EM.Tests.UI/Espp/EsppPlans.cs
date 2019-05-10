using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.ESPP.Enums;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Securities.Enums;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Settings.Plans;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Espp
{
    [Category(TestCategory.BamlAndNonBaml)]
    public class EsppPlans : BaseDiabloTest
    {
        private Security security;
        private ESPPPlan plan;
        private EsppPlanDetailProfile esppPlanDetailProfile;

        public EsppPlans()
            : base(LoginRole.ESPPPlanAdmin, true)
        { }


        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            security = SecurityFactory.CreateSecurity(CompanyId, SecurityType.CommonStock);
            security.Id = FixtureTemporaryEntities.CreateSecurity(security);

            plan = EsppFactory.CreateEsppPlan(security.Id);
            plan.Id = EsppFixtureTemporaryEntities.CreateEsppPlan(plan);
            esppPlanDetailProfile = new EsppPlanDetailProfile(Driver, plan.Id, SecuredPage);
        }

        [Priority(2)]
        [Test]
        public void EsppPlanDetails_TC30675()
        {
            EsppPlansList.Load();
            EsppPlansList.Grid.FilterBy(EsppPlansList.Column.PlanName, plan.PlanName);
            var details = EsppPlansList.Open(plan.PlanName);
            Assert.That(details.PlanName, Is.EqualTo(plan.PlanName));
        }

        [Priority(2)]
        [Test]
        public void EsppMaxPlanDiscount423Plan_TC30676()
        {
            esppPlanDetailProfile.Load();
            esppPlanDetailProfile.SelectQualified423Plan("Yes");
            esppPlanDetailProfile.EnterDiscountRate("20");
            Assert.True(esppPlanDetailProfile.DiscountRateFlagged);

            var alert = esppPlanDetailProfile.Actions.SaveExpectingError();
            Assert.That(alert.MessageText,
                Is.EqualTo("There are missing fields or wrong values on some fields required for save. See the tabs and fields indicated below."));
        }

        [Priority(2)]
        [Test]
        public void EsppMaxPlanDiscountNon423Plan_TC30677()
        {
            var rate = "99";

            esppPlanDetailProfile.Load();
            esppPlanDetailProfile.SelectQualified423Plan("No");
            esppPlanDetailProfile.EnterDiscountRate(rate);
            esppPlanDetailProfile.Actions.Save();
            Assert.That(esppPlanDetailProfile.DiscountRate, Is.EqualTo(rate));
        }

        [Test]
        [Priority(1)]
        public void EsppMidCycleElectionShouldBeGreaterThanZero_TC33910()
        {
            var planName = GetNextName();
            var planNumber = StaticRandom.GetInt(1000, 100000);
            var planEffectiveOn = DateTime.Today;
            var planExpieresOn = DateTime.Today.AddDays(1);
            var offeringPeriodDuration = 1;
            var discountRate = 1;
            var purchasePeriodDuration = 1;

            NewEsppPlanProfile.Load();
            NewEsppPlanProfile.EnterPlanName(planName);
            NewEsppPlanProfile.EnterPlanNumber(planNumber);
            NewEsppPlanProfile.SelectSecurity(security.SecurityName);
            NewEsppPlanProfile.EnterEffectiveOn(planEffectiveOn);
            NewEsppPlanProfile.EnterExpiresOn(planExpieresOn);
            NewEsppPlanProfile.EnterOfferingDuration(offeringPeriodDuration);
            NewEsppPlanProfile.SelectOfferingPeriodUnitsDay();
            NewEsppPlanProfile.EnterDiscountRate(discountRate);
            NewEsppPlanProfile.EnterPurchasePeriodDuration(purchasePeriodDuration);
            NewEsppPlanProfile.SelectQualified423Plan("No");

            var electionSettings = EsppPlanDetailTabBar.OpenElectionSettings();
            electionSettings.PercentBasedContrib.Select();
            electionSettings.SelectIncreases(ESPPPlanMidCycleIncrease.LimitIncreasesTo);
            electionSettings.EnterPayrollIncreaseValue(0);

            var alert = esppPlanDetailProfile.Actions.SaveExpectingError();
            Assert.That(alert.MessageText, Does.Contain("Payroll Deduction limit increase in 'Election Settings' should be greater than 0"));
        }

        [Test]
        [Priority(2)]
        public void EsppPlanFmvSettingsLabels_TC36163()
        {
            esppPlanDetailProfile.Load();
            var esppPlanDetailFmv = EsppPlanDetailTabBar.OpenFmv();
            Assert.That(esppPlanDetailFmv.Label1, Is.EqualTo("CALCULATION/PRICE"));
            Assert.That(esppPlanDetailFmv.Label2, Is.EqualTo("BASIS"));
            Assert.That(esppPlanDetailFmv.Label3, Is.EqualTo("PRICE DAY"));
            Assert.That(esppPlanDetailFmv.Label4, Is.EqualTo("WEEKEND AND HOLIDAY PRICING"));
        }
    }
}
