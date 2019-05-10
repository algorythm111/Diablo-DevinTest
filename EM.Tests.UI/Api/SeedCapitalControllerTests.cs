using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Securities.Enums;
using EM.Entities.Results;
using EM.Tests.Core;
using EM.Tests.Core.Db;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.TestBase;
using NUnit.Framework;

namespace EM.Tests.UI.Api
{
    [Category(TestCategory.Smoke)]
    [Category(TestCategory.BamlAndNonBaml)]
    public class SeedCapitalControllerTests : BaseDiabloTest
    {
        [Test]
        public void Api_SeedCapitalController_CreateAndGetSeedCapital()
        {
            var seedCapital = SeedCapitalFactory.CreateConvertibleDebt(CompanyId,
                FixtureEntityBin.Security.BusinessObject.Id, GetNextName());
            seedCapital.Id = ApiClient.CreateSeedCapital(seedCapital).CheckSuccess().CreatedId();

            var receivedSeedCapital = ApiClient.GetSeedCapital(seedCapital.Id);
            Assert.That(receivedSeedCapital.SecurityName, Is.EqualTo(seedCapital.SecurityName));
            Assert.That(receivedSeedCapital.ConversionPrice, Is.EqualTo(seedCapital.ConversionPrice));
            Assert.That(receivedSeedCapital.SeedCapitalStartingNumber, Is.EqualTo(seedCapital.SeedCapitalStartingNumber));

            Db.DeleteSeedCapitalSecurity(seedCapital.Id);
        }
    }
}
