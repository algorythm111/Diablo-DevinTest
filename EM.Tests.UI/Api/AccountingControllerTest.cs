using EM.BusinessLogic.Accounting.ValuationAssumptions;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Factory;

namespace EM.Tests.UI.Api
{
    [Category(TestCategory.Smoke)]
    [Category(TestCategory.BamlAndNonBaml)]
    public class AccountingControllerTest : BaseWebDriverTest
    {
        public AccountingControllerTest()
            : base(EnvironmentManager.Instance.CompanyId)
        {
        }

        [Test]
        public void Api_AccountingController_GetTaxEntities()
        {
            var taxEntities = ApiClient.GetTaxEntities();
            Assert.That(taxEntities.Select(x => x.Id), Is.All.GreaterThan(0));
        }

        [Test]
        public void Api_AccountingController_CreateAndGetVolatilityRates()
        {
            var volatilityRate = CreateTemporaryVolatilityRate();

            var volatilityRates = ApiClient.GetVolatilityRates();
            Assert.That(volatilityRates.Select(x => x.Id), Has.One.EqualTo(volatilityRate.Id));

            var receivedVolatilityRate = volatilityRates.Single(x => x.Id == volatilityRate.Id);
            Assert.That(receivedVolatilityRate.AllExpectedTerms, Is.EqualTo(volatilityRate.AllExpectedTerms));
            Assert.That(receivedVolatilityRate.EffectiveDate, Is.EqualTo(volatilityRate.EffectiveDate));
            Assert.That(receivedVolatilityRate.Rate, Is.EqualTo(volatilityRate.Rate));
            Assert.That(receivedVolatilityRate.SecurityId, Is.EqualTo(volatilityRate.SecurityId));
        }

        [Test]
        public void Api_AccountingController_UpdateVolatilityRate()
        {
            var volatilityRate = CreateTemporaryVolatilityRate();

            volatilityRate.EffectiveDate = volatilityRate.EffectiveDate.AddDays(-StaticRandom.GetInt(1, 3000));
            volatilityRate.Rate = volatilityRate.Rate + 0.1m;
            volatilityRate.AllExpectedTerms = false;
            volatilityRate.ExpectedTerm = 15;
            ApiClient.UpdateVolatilityRate(volatilityRate);

            var receivedVolatilityRate = ApiClient.GetVolatilityRate(CompanyId, volatilityRate.EffectiveDate);
            Assert.That(receivedVolatilityRate.AllExpectedTerms, Is.EqualTo(volatilityRate.AllExpectedTerms));
            Assert.That(receivedVolatilityRate.ExpectedTerm, Is.EqualTo(volatilityRate.ExpectedTerm));
            Assert.That(receivedVolatilityRate.EffectiveDate, Is.EqualTo(volatilityRate.EffectiveDate));
            Assert.That(receivedVolatilityRate.Rate, Is.EqualTo(volatilityRate.Rate));
            Assert.That(receivedVolatilityRate.SecurityId, Is.EqualTo(volatilityRate.SecurityId));
        }

        [Test]
        public void Api_AccountingController_DeleteVolatilityRate()
        {
            var volatilityRate = CreateTemporaryVolatilityRate();

            ApiClient.DeleteVolatilityRate(volatilityRate.Id);

            var volatilityRates = ApiClient.GetVolatilityRates();
            Assert.That(volatilityRates.Select(x => x.Id), Has.None.EqualTo(volatilityRate.Id));
        }

        private VolatilityRate CreateTemporaryVolatilityRate()
        {
            var effectiveDate = DateTime.SpecifyKind(DateTime.Today.AddYears(-1), DateTimeKind.Unspecified);
            var securityId = TestTemporaryEntities.CreateSecurity(SecurityFactory.CreateSecurity(CompanyId));

            var volatilityRate = new VolatilityRate
            {
                AllExpectedTerms = true,
                Rate = 1,
                SecurityId = securityId,
                EffectiveDate = effectiveDate
            };
            volatilityRate.Id = TestTemporaryEntities.CreateVolatilityRate(volatilityRate);

            return volatilityRate;
        }
    }
}
