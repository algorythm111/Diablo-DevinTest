using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Securities.Enums;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Settings.Accounting;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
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

            NewEsppVolatilityRate.Reload();
            NewEsppVolatilityRate.SelectSecurity(security.SecurityName);
            NewEsppVolatilityRate.SelectPlan(plan.PlanName);
            NewEsppVolatilityRate.SelectOfferingPeriod(offeringPeriod.Id);

            Assert.That(NewEsppVolatilityRate.Plans, Does.Contain("ALL"));
            Assert.That(NewEsppVolatilityRate.OfferingPeriods, Does.Contain("ALL"));

            NewEsppVolatilityRate.EnterVolatilityDate(volatilityDate);
            NewEsppVolatilityRate.EnterVolatilityRate(volatilityRate);
            var details = NewEsppVolatilityRate.Actions.Save();
            var id = details.Id;

            EsppTestTemporaryEntities.QueueDisposal(c => c.DeleteEsppVolatilityRate(id));

            Assert.That(details.Security, Is.EqualTo(security.SecurityName));
            Assert.That(details.Plan, Is.EqualTo(plan.PlanName));
            Assert.That(details.OfferingPeriod, Does.StartWith(offeringPeriod.OfferingPeriodNumber));
            Assert.That(details.VolatilityDateAsDateTime, Is.EqualTo(volatilityDate));
            Assert.That(details.VolatilityRateAsDecimal, Is.EqualTo(volatilityRate));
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
            EsppValuationAssumptions.VolatilityRateGrid.FilterReset(filter);
            Assert.That(EsppValuationAssumptions.VolatilityRateGrid.Count, Is.EqualTo(1));
            EsppValuationAssumptions.VolatilityRateGrid.SelectAll();
            EsppValuationAssumptions.DeleteSelectedVolatilityRatesAndConfirm();
            EsppValuationAssumptions.VolatilityRateGrid.FilterReset(filter);
            Assert.That(EsppValuationAssumptions.VolatilityRateGrid.Count, Is.Zero);
        }
    }
}
