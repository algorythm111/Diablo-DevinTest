using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Securities.Enums;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Settings.Accounting;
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
    public class EsppVolatilityRates : BaseDiabloTempCompanyTest
    {
        private Security security;

        public EsppVolatilityRates()
            : base(LoginRole.ESPPPlanAdmin, true)
        {
        }

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            security = SecurityFactory.CreateSecurity(CompanyId, SecurityType.CommonStock);
            security.Id = FixtureTemporaryEntities.CreateSecurity(security);
        }

        [Priority(2)]
        [Test]
        public void EsppVolatilityRateNewSelectOfferingPeriod_TC34833()
        {
            const decimal volatilityRate = 21m;
            DateTime volatilityDate = DateTime.Today;

            var plan = EsppFactory.CreateEsppPlan(security.Id, GetNextName());
            plan.Id = EsppTestTemporaryEntities.CreateEsppPlan(plan);

            var offeringPeriod = EsppFactory.CreateOfferingPeriod(plan);
            offeringPeriod.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod);

            Assert.That(ApiClient.GetSecuritiesList(), Has.Exactly(1).Items, "Company must have a single security");
            Assert.That(EsppApiClient.GetEsppPlanList(), Has.Exactly(1).Items, "Company must have a single plan");

            EsppValuationAssumptions.Reload().ExpandAll();
            EsppValuationAssumptions.VolatilityRateGrid.ScrollToCenter();
            EsppValuationAssumptions.SelectVolatilitySecurity(security.SecurityName);
            EsppValuationAssumptions.SelectVolatilityPlan(plan.PlanName);
            EsppValuationAssumptions.SelectVolatilityOfferingPeriodByNumber(offeringPeriod.OfferingPeriodNumber);

            Assert.That(EsppValuationAssumptions.VolatilityPlans, Does.Contain("ALL"));
            Assert.That(EsppValuationAssumptions.VolatilityOfferingPeriods, Does.Contain("ALL"));

            EsppValuationAssumptions.EnterVolatilityDate(volatilityDate);
            EsppValuationAssumptions.EnterVolatilityRate(volatilityRate);
            EsppValuationAssumptions.AddNewVolatilityRate();

            var id = EsppApiClient.GetEsppVolatilityRates().Single(vr => vr.EsppPlanId == plan.Id).Id;
            EsppTestTemporaryEntities.QueueDisposal(c => c.DeleteEsppVolatilityRate(id));

            EsppValuationAssumptions.VolatilityRateGrid.FilterBy(EsppValuationAssumptions.VolatilityRateGridColumn.Plan, plan.PlanName);
            Assert.That(EsppValuationAssumptions.VolatilityRateGrid.Count, Is.EqualTo(1));
            Assert.That(EsppValuationAssumptions.VolatilityRateRows.Single().Security, Is.EqualTo(security.SecurityName));
            Assert.That(EsppValuationAssumptions.VolatilityRateRows.Single().Plan, Is.EqualTo(plan.PlanName));
            Assert.That(EsppValuationAssumptions.VolatilityRateRows.Single().OfferingPeriod, Does.StartWith(offeringPeriod.OfferingPeriodNumber));
            Assert.That(EsppValuationAssumptions.VolatilityRateRows.Single().EffectiveDate, Is.EqualTo(volatilityDate));
            Assert.That(EsppValuationAssumptions.VolatilityRateRows.Single().VolatilityRate, Is.EqualTo(volatilityRate));
        }

        [Priority(100)]
        [Test]
        public void EsppVolatilityRateDelete()
        {
            var volatilityDate = DateTime.Today.AddDays(-StaticRandom.GetInt(100, 10000));
            var rate = StaticRandom.GetDecimal(1, 99);

            var volatilityRate = EsppFactory.CreateEsppVolatilityRate(security.Id, volatilityDate, rate);
            EsppApiClient.CreateEsppVolatilityRate(volatilityRate).CheckSuccess();

            var filter = new Dictionary<string, string[]>()
            {
                {EsppValuationAssumptions.VolatilityRateGridColumn.VolatilityRate, new [] { volatilityRate.VolatilityRate.ToString() } },
                {EsppValuationAssumptions.VolatilityRateGridColumn.Security, new [] { security.SecurityName } },
            };

            EsppValuationAssumptions.Load().ExpandAll();
            EsppValuationAssumptions.VolatilityRateGrid.ScrollToCenter();
            EsppValuationAssumptions.VolatilityRateGrid.FilterReset(filter);
            Assert.That(EsppValuationAssumptions.VolatilityRateGrid.Count, Is.EqualTo(1));
            EsppValuationAssumptions.VolatilityRateGrid.SelectAll();
            EsppValuationAssumptions.DeleteSelectedVolatilityRatesAndConfirm();
            EsppValuationAssumptions.VolatilityRateGrid.FilterReset(filter);
            Assert.That(EsppValuationAssumptions.VolatilityRateGrid.Count, Is.Zero);
        }
    }
}
