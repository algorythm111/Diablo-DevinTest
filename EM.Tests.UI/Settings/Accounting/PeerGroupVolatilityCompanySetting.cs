using EM.Tests.Core.WebApi;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.Model.Diablo.Settings.Accounting
{
    public class PeerGroupVolatilityCompanySetting : BaseDiabloTempCompanyTest
    {
        [TestCase(false)]
        [TestCase(true)]
        public void TestPeerGroupVolatilityCompanySetting_TC44685(bool enabled)
        {
            var companyEntity = Db.Database.BS__EMS_COMPANIES.Single(c => c.COMPANYID == CompanyId);
            companyEntity.PEERGROUPVOLATILITYENABLEDFLAG = enabled ? "Y" : "N";
            Db.Database.SaveChanges();

            LoginPage.Load();
            ValuationAssumptions.Load();
            ValuationAssumptions.ExpandAll();
            Assert.That(ValuationAssumptions.PeerGroupProfileFormDisplayed, Is.EqualTo(enabled));
            Assert.That(ValuationAssumptions.PeerGroupVolatilityFormDisplayed, Is.EqualTo(enabled));
        }
    }
}
