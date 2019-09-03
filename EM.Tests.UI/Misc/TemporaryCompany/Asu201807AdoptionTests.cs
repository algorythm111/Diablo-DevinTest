using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Tests.UI.TestBase;
using NUnit.Framework;

namespace EM.Tests.UI.Misc.TemporaryCompany
{
    public class Asu201807AdoptionTests : BaseDiabloTempCompanyTest
    {
        [Test]
        public void AdoptionDateValidation_TC40962()
        {
            AccountingSetup.Load();
            AccountingSetup.EnterAsu201807Date(null);
            AccountingSetup.SaveChanges();
            AccountingSetup.Reload();
            Assert.That(AccountingSetup.Asu201807Date, Is.Null);

            var asuDate = new DateTime(2019, 1, 1);
            AccountingSetup.EnterAsu201807Date(asuDate);
            AccountingSetup.SaveChanges();
            AccountingSetup.Reload();
            Assert.That(AccountingSetup.Asu201807Date, Is.EqualTo(asuDate));

            asuDate = new DateTime(1900, 1, 1);
            AccountingSetup.EnterAsu201807Date(asuDate);
            AccountingSetup.SaveChanges();
            AccountingSetup.Reload();
            Assert.That(AccountingSetup.Asu201807Date, Is.EqualTo(asuDate));
        }
    }
}
