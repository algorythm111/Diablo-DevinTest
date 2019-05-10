using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Misc.CompanySpecific
{
    public class IngeniousMed : BaseDiabloTest
    {
        public IngeniousMed() : base(LoginRole.StockOptionAdmin, true, "Ingenious Med, Inc.", 153500)
        {
        }

        [Test]
        [Priority(1)]
        public void AddingNewVolatilityRate_TC31084()
        {
            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.SecurityName = GetNextName();
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            ValuationAssumptions.Reload().ExpandAll();
            ValuationAssumptions.EnterVolatilityRateEffectiveDate(new DateTime(2017, 1, 1));
            ValuationAssumptions.EnterVolatilityRateExpectedTerm("6.25");
            ValuationAssumptions.EnterVolatilityRatePercentage("35.014");
            ValuationAssumptions.EnterVolatilityRateSecurity(security.SecurityName);
            ValuationAssumptions.AddNewVolatilityRate();

            ValuationAssumptions.VolatilityRateGrid.FilterReset();
            ValuationAssumptions.VolatilityRateGrid.FilterBy("Security", security.SecurityName);
            Assert.That(ValuationAssumptions.VolatilityRateGrid.Count, Is.EqualTo(1));
        }
    }
}
