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

namespace EM.Tests.UI.Misc.CompanySpecific
{
    public class LciIndustries : BaseDiabloTest
    {
        public LciIndustries() : base(LoginRole.StockOptionAdmin, true, "LCI Industries", 154199)
        {
        }

        [Test]
        [Priority(2)]
        public void SaveCompanySettings_TC38326()
        {
            CompanyGeneral.Reload();
            CompanyGeneral.EnterFtpPassword("Password123");
            CompanyGeneral.Actions.Save();
        }
    }
}
