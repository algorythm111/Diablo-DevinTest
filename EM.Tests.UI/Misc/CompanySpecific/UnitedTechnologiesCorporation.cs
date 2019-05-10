using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Settings.Accounting;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Tests.Core;
using EM.Tests.Core.Enums;

namespace EM.Tests.UI.Misc.CompanySpecific
{
    public class UnitedTechnologiesCorporation : BaseDiabloTest
    {
        public UnitedTechnologiesCorporation() : base(LoginRole.StockOptionAdmin, true, "United Technologies Corporation", 113271)
        {
        }

        [Test]
        [Priority(2)]
        public void RechargeDetails_TC35591()
        {
            new RechargeDetails(Driver, SecuredPage).Load();
        }
    }
}
